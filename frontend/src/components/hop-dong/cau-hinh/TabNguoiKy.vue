<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Pencil, Plus, Power, Star } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDialog, WinInfoBar } from '@/components/ui'
import { useGhiCauHinhHopDong, useNguoiKyDaiDien } from '@/composables/useCauHinhHopDong'
import { useQuyen } from '@/composables/useQuyen'
import type { NguoiKyDaiDienFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { nguoiKyConHieuLuc } from '@/utils/hopDong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Người ký đại diện" (FR-KY-01/02): ★ người mặc định, đặt mặc định (Q6009), ngừng (Q6012) / kích hoạt lại.
 * Thêm / sửa mở trang riêng (D11). Ngừng người mặc định bị backend chặn (E6031) – nút cũng bị khóa.
 */
type NguoiKy = NguoiKyDaiDienFieldsFragment
type HanhDong = { loai: 'macDinh' | 'ngung'; nk: NguoiKy }

const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen } = useQuyen()
const duocSua = computed(() => coQuyen('MAU_VAN_BAN.QUAN_LY'))
const { danhSach, loading, error } = useNguoiKyDaiDien()
const ghi = useGhiCauHinhHopDong()
const homNay = sangLocalDate(new Date())

const COT = computed<TableColumn<NguoiKy>[]>(() => [
  { key: 'hoTen', label: t('hopDong.nguoiKy.cot.hoTen') },
  { key: 'chucVu', label: t('hopDong.nguoiKy.cot.chucVu') },
  { key: 'laDaiDienPhapLuat', label: t('hopDong.nguoiKy.cot.canCu') },
  { key: 'hieuLucTu', label: t('hopDong.nguoiKy.cot.hieuLuc'), width: '210px' },
  { key: 'dangHoatDong', label: t('hopDong.nguoiKy.cot.trangThai'), width: '150px' },
  ...(duocSua.value ? [{ key: 'id', label: t('hopDong.thaoTac'), align: 'right' as const, width: '150px' }] : []),
])

const hanhDong = ref<HanhDong | null>(null)
const moHop = computed({ get: () => hanhDong.value !== null, set: (v: boolean) => { if (!v) hanhDong.value = null } })

const suaNguoiKy = (nk: NguoiKy) => router.push({ name: 'nhan-su.hop-dong.cau-hinh.nguoi-ky.sua', params: { id: nk.id } })

async function doiTrangThai(nk: NguoiKy, dangHoatDong: boolean): Promise<void> {
  try {
    await ghi.doiTrangThaiNguoiKyAsync(nk.id, nk.rowVersion, dangHoatDong)
    thongBao.thanhCong(t('thongBao.N6020', { ten: nk.hoTen }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

async function xacNhan(): Promise<void> {
  const hd = hanhDong.value
  if (!hd) return
  try {
    if (hd.loai === 'macDinh') {
      await ghi.datNguoiKyMacDinhAsync(hd.nk.id, hd.nk.rowVersion)
      thongBao.thanhCong(t('thongBao.N6019', { ten: hd.nk.hoTen }))
    } else {
      await ghi.doiTrangThaiNguoiKyAsync(hd.nk.id, hd.nk.rowVersion, false)
      thongBao.thanhCong(t('thongBao.N6020', { ten: hd.nk.hoTen }))
    }
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    hanhDong.value = null
  }
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" :caption="t('hopDong.cauHinh.tab.nguoiKy')"
    :empty-title="t('hopDong.nguoiKy.rong')" :empty-description="t('hopDong.nguoiKy.rongMoTa')"
  >
    <template #toolbar>
      <span class="text-sm text-fg-muted">{{ t('hopDong.nguoiKy.goiY.tomTat') }}</span>
      <WinButton
        v-if="duocSua" variant="accent" :icon="Plus" class="ml-auto"
        @click="router.push({ name: 'nhan-su.hop-dong.cau-hinh.nguoi-ky.tao' })"
      >
        {{ t('hopDong.nguoiKy.them') }}
      </WinButton>
    </template>
    <template #cell-hoTen="{ row }">
      <span class="inline-flex items-center gap-1.5 font-medium">
        <Star v-if="row.laMacDinh" :size="14" class="fill-current text-warning" :aria-label="t('hopDong.nguoiKy.macDinh')" />
        {{ row.hoTen }}
      </span>
      <span v-if="row.nhanVien" class="block text-xs text-fg-muted">{{ row.nhanVien.maNhanVien }}</span>
    </template>
    <template #cell-laDaiDienPhapLuat="{ row }">
      {{ row.laDaiDienPhapLuat ? t('hopDong.nguoiKy.daiDienPhapLuat') : t('hopDong.nguoiKy.uyQuyen', { so: row.soGiayUyQuyen ?? '' }) }}
    </template>
    <template #cell-hieuLucTu="{ row }">
      <span class="tabular-nums">
        {{ dinhDangNgay(row.hieuLucTu) }} – {{ row.hieuLucDen ? dinhDangNgay(row.hieuLucDen) : t('hopDong.nguoiKy.khongThoiHan') }}
      </span>
    </template>
    <template #cell-dangHoatDong="{ row }">
      <WinBadge v-if="!row.dangHoatDong" variant="neutral" dot>{{ t('hopDong.daNgung') }}</WinBadge>
      <WinBadge v-else-if="!nguoiKyConHieuLuc(row, homNay)" variant="warning" dot>{{ t('hopDong.nguoiKy.hetHieuLuc') }}</WinBadge>
      <WinBadge v-else :variant="row.laMacDinh ? 'accent' : 'success'" dot>
        {{ row.laMacDinh ? t('hopDong.nguoiKy.macDinh') : t('hopDong.dangDung') }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <div class="flex justify-end gap-1">
        <WinButton
          v-if="!row.laMacDinh && nguoiKyConHieuLuc(row, homNay)" variant="subtle" size="sm" icon-only :icon="Star"
          :aria-label="t('hopDong.nguoiKy.datMacDinh')" :title="t('hopDong.nguoiKy.datMacDinh')"
          @click="hanhDong = { loai: 'macDinh', nk: row }"
        />
        <WinButton
          variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
          @click="suaNguoiKy(row)"
        />
        <WinButton
          v-if="row.dangHoatDong" variant="subtle" size="sm" icon-only :icon="Power" :disabled="row.laMacDinh"
          :aria-label="t('hopDong.ngung')" :title="row.laMacDinh ? t('thongBao.E6031') : t('hopDong.ngung')"
          @click="hanhDong = { loai: 'ngung', nk: row }"
        />
        <WinButton v-else variant="subtle" size="sm" :disabled="ghi.dangLuu.value" @click="doiTrangThai(row, true)">
          {{ t('hopDong.kichHoat') }}
        </WinButton>
      </div>
    </template>
  </WinDataTable>

  <WinDialog
    v-model:open="moHop"
    :title="hanhDong?.loai === 'macDinh' ? t('hopDong.nguoiKy.tieuDeMacDinh') : t('hopDong.nguoiKy.tieuDeNgung')"
    :message="hanhDong?.loai === 'macDinh' ? t('thongBao.Q6009', { ten: hanhDong.nk.hoTen }) : t('thongBao.Q6012', { ten: hanhDong?.nk.hoTen ?? '' })"
    :tone="hanhDong?.loai === 'ngung' ? 'danger' : 'default'"
    :confirm-text="hanhDong?.loai === 'macDinh' ? t('hopDong.nguoiKy.datMacDinh') : t('hopDong.ngung')"
    :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="xacNhan"
  />
</template>
