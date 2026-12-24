<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Download, Plus, Power, Star, Trash2 } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDialog, WinInfoBar } from '@/components/ui'
import { useDanhSachMauVanBan, useGhiMauVanBan } from '@/composables/useInVanBan'
import { useQuyen } from '@/composables/useQuyen'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import type { MauVanBanFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { DS_LOAI_HOP_DONG } from '@/utils/hopDong'
import { mauApDungCho, VI_DU_TRUONG } from '@/utils/inVanBan'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Mẫu văn bản" (F3C – 05 §3.7, bản cơ bản): ★ mặc định theo loại, ngừng (Q6008) / dùng lại, xóa mẫu chưa in (Q6014).
 * Tải mẫu mới = trang riêng (D11); bấm dòng ⇒ chi tiết mẫu (phiên bản + trường trộn).
 */
type Mau = MauVanBanFieldsFragment
type HanhDong = { loai: 'macDinh' | 'ngung' | 'xoa'; mau: Mau }

const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen } = useQuyen()
const duocSua = computed(() => coQuyen('MAU_VAN_BAN.QUAN_LY'))
const { danhSach, loading, error } = useDanhSachMauVanBan(null) // 3D: gồm cả mẫu phụ lục
const ghi = useGhiMauVanBan()

const COT = computed<TableColumn<Mau>[]>(() => [
  { key: 'ten', label: t('vanBan.mau.cot.ten') },
  { key: 'loaiHopDong', label: t('vanBan.mau.cot.apDung'), width: '200px' },
  { key: 'phienBanHienTai', label: t('vanBan.mau.cot.phienBan'), align: 'right', width: '100px' },
  { key: 'soLanDaIn', label: t('vanBan.mau.cot.daIn'), align: 'right', width: '90px' },
  { key: 'dangHoatDong', label: t('vanBan.mau.cot.trangThai'), width: '140px' },
  ...(duocSua.value ? [{ key: 'id', label: t('hopDong.thaoTac'), align: 'right' as const, width: '140px' }] : []),
])

/** W6004: loại HĐ không có mẫu đang dùng (kể cả mẫu chung). */
const loaiThieuMau = computed(() => {
  const dangDung = danhSach.value.filter((m) => m.dangHoatDong && m.loaiVanBan === 'HOP_DONG')
  return DS_LOAI_HOP_DONG.filter((l) => !dangDung.some((m) => mauApDungCho(m, l)))
})

const hanhDong = ref<HanhDong | null>(null)
const moHop = computed({ get: () => hanhDong.value !== null, set: (v: boolean) => { if (!v) hanhDong.value = null } })
const cauHoi = computed(() => {
  const h = hanhDong.value
  if (!h) return ''
  return h.loai === 'xoa' ? t('thongBao.Q6014', { ten: h.mau.ten })
    : h.loai === 'ngung' ? t('thongBao.Q6008', { ten: h.mau.ten }) : t('vanBan.mau.datMacDinh')
})

async function xacNhan(): Promise<void> {
  const h = hanhDong.value
  if (!h) return
  try {
    if (h.loai === 'macDinh') {
      await ghi.datMacDinhAsync(h.mau.id, h.mau.rowVersion)
      thongBao.thanhCong(t('thongBao.N6013'))
    } else if (h.loai === 'ngung') {
      await ghi.doiTrangThaiAsync(h.mau.id, h.mau.rowVersion, false)
      thongBao.thanhCong(t('thongBao.N6020', { ten: h.mau.ten }))
    } else {
      await ghi.xoaAsync(h.mau.id, h.mau.rowVersion)
      thongBao.thanhCong(t('thongBao.N6023', { ten: h.mau.ten }))
    }
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    hanhDong.value = null
  }
}

async function dungLai(m: Mau): Promise<void> {
  try {
    await ghi.doiTrangThaiAsync(m.id, m.rowVersion, true)
    thongBao.thanhCong(t('thongBao.N6020', { ten: m.ten }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

/** 1 = hợp đồng, 2 = phụ lục (enum LoaiVanBan backend). */
async function taiMauKhoiDau(phuLuc = false): Promise<void> {
  try {
    await taiXuongTep(`/tep/mau-khoi-dau/${phuLuc ? 2 : 1}`, phuLuc ? 'Mau_khoi_dau_PLHD.docx' : 'Mau_khoi_dau_HDLD.docx')
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
const moChiTiet = (m: Mau) => router.push({ name: 'nhan-su.hop-dong.mau-van-ban.chi-tiet', params: { id: m.id } })
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinInfoBar
    v-if="!loading && danhSach.length > 0 && loaiThieuMau.length > 0" severity="warning" class="mb-4"
    :message="t('vanBan.mau.thieuMau', { ds: loaiThieuMau.map((l) => t(`hopDong.loai.${l}`)).join(', ') })"
  />
  <WinDataTable
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" clickable :caption="t('vanBan.mau.tab')"
    :empty-title="t('vanBan.mau.rong')" :empty-description="t('vanBan.mau.rongMoTa')" @row-click="moChiTiet"
  >
    <template #toolbar>
      <span class="max-w-xl text-sm text-fg-muted">{{ t('vanBan.mau.goiY', VI_DU_TRUONG) }}</span>
      <div v-if="duocSua" class="ml-auto flex gap-2">
        <WinButton :icon="Download" @click="taiMauKhoiDau()">{{ t('vanBan.mau.taiMauKhoiDau') }}</WinButton>
        <WinButton :icon="Download" @click="taiMauKhoiDau(true)">{{ t('vanBan.mau.taiMauKhoiDauPhuLuc') }}</WinButton>
        <WinButton variant="accent" :icon="Plus" @click="router.push({ name: 'nhan-su.hop-dong.mau-van-ban.tao' })">
          {{ t('vanBan.mau.taiMauMoi') }}
        </WinButton>
      </div>
    </template>
    <template #cell-ten="{ row }">
      <span class="inline-flex items-center gap-1.5 font-medium">
        <Star v-if="row.laMacDinh" :size="14" class="fill-current text-warning" :aria-label="t('vanBan.mau.macDinh')" />
        {{ row.ten }}
      </span>
      <span v-if="row.ghiChu" class="block truncate text-xs text-fg-muted">{{ row.ghiChu }}</span>
    </template>
    <template #cell-loaiHopDong="{ row }">
      {{ row.loaiVanBan === 'PHU_LUC' ? t('vanBan.mau.loaiVanBan.PHU_LUC')
        : row.loaiHopDong ? t(`hopDong.loai.${row.loaiHopDong}`) : t('vanBan.mau.moiLoai') }}
    </template>
    <template #cell-phienBanHienTai="{ row }">
      <span class="tabular-nums">{{ t('vanBan.mau.phienBanSo', { so: row.phienBanHienTai }) }}</span>
    </template>
    <template #cell-soLanDaIn="{ row }"><span class="tabular-nums">{{ row.soLanDaIn }}</span></template>
    <template #cell-dangHoatDong="{ row }">
      <WinBadge v-if="!row.dangHoatDong" variant="neutral" dot>{{ t('hopDong.daNgung') }}</WinBadge>
      <WinBadge v-else :variant="row.laMacDinh ? 'accent' : 'success'" dot>
        {{ row.laMacDinh ? t('vanBan.mau.macDinh') : t('hopDong.dangDung') }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <div class="flex justify-end gap-1" @click.stop>
        <WinButton
          v-if="row.dangHoatDong && !row.laMacDinh" variant="subtle" size="sm" icon-only :icon="Star"
          :aria-label="t('vanBan.mau.datMacDinh')" :title="t('vanBan.mau.datMacDinh')" @click="hanhDong = { loai: 'macDinh', mau: row }"
        />
        <WinButton
          variant="subtle" size="sm" icon-only :icon="Power"
          :aria-label="row.dangHoatDong ? t('vanBan.mau.ngung') : t('vanBan.mau.kichHoat')"
          :title="row.dangHoatDong ? t('vanBan.mau.ngung') : t('vanBan.mau.kichHoat')"
          @click="row.dangHoatDong ? (hanhDong = { loai: 'ngung', mau: row }) : dungLai(row)"
        />
        <WinButton
          variant="subtle" size="sm" icon-only :icon="Trash2" :disabled="row.soLanDaIn > 0"
          :aria-label="t('vanBan.mau.xoa')" :title="row.soLanDaIn > 0 ? t('vanBan.mau.khongXoaDuoc') : t('vanBan.mau.xoa')"
          @click="hanhDong = { loai: 'xoa', mau: row }"
        />
      </div>
    </template>
  </WinDataTable>

  <WinDialog
    v-model:open="moHop" :title="hanhDong?.loai === 'xoa' ? t('vanBan.mau.xoa') : hanhDong?.loai === 'ngung' ? t('vanBan.mau.ngung') : t('vanBan.mau.datMacDinh')"
    :message="cauHoi" :tone="hanhDong?.loai === 'xoa' ? 'danger' : 'default'" :confirm-text="t('chung.xacNhan')"
    :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="xacNhan"
  />
</template>
