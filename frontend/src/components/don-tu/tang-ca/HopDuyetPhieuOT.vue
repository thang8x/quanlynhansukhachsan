<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { CheckCheck, Moon } from 'lucide-vue-next'
import { WinButton, WinCheckbox, WinCursorPager, WinDataTable, WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import DrawerPhieuOT from './DrawerPhieuOT.vue'
import { useChonNhieu } from '@/composables/useChonNhieu'
import { useMoTaDon } from '@/composables/useMoTaDon'
import { KICH_THUOC_TRANG_OT, useThaoTacPhieuOT, type PhieuTomTat, type usePhieuOTChoDuyet } from '@/composables/usePhieuOT'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi, thongDiepTheoMa } from '@/utils/loi'
import { khoangGio } from '@/utils/phieuOT'

/**
 * Tab *Tăng ca* của hộp duyệt (F4D.2 – module-4/05 §3.3): phiếu OT chờ chính tôi duyệt. Duyệt nhiều qua `duyetNhieuDon`
 * (backend rẽ nhánh theo loại; trần được kiểm lại khi duyệt – dòng lỗi giữ lại với thông điệp theo mã).
 * Bấm dòng ⇒ drawer phiếu (từ chối / duyệt từng phiếu bằng mutation riêng của OT).
 */
const props = defineProps<{ ds: ReturnType<typeof usePhieuOTChoDuyet> }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { ngayCoThu } = useMoTaDon()
const thaoTac = useThaoTacPhieuOT()
const danhSach = computed(() => props.ds.danhSach.value)
const { chon, tatCa, datChon } = useChonNhieu(danhSach)
const loiDong = ref<Record<number, string>>({})
const phieuChon = ref<number | null>(null)
const moXacNhan = ref(false)
const yKien = ref('')

const cot = computed<TableColumn<PhieuTomTat>[]>(() => [
  { key: 'chon', label: '', width: '48px' },
  { key: 'nhanVien', label: t('tangCa.danhSach.cot.nhanVien') },
  { key: 'thoiGian', label: t('tangCa.danhSach.cot.khoang') },
  { key: 'soGio', label: t('tangCa.danhSach.cot.soGio'), width: '90px', align: 'right' },
  { key: 'cap', label: t('donTu.chiTiet.capDuyet'), width: '90px' },
  { key: 'ghiChu', label: t('donTu.chiTiet.lyDo') },
])

async function duyetDaChon(): Promise<void> {
  const dsDuyet = danhSach.value.filter((p) => chon.value.has(p.id)).map((p) => ({ id: p.id, rowVersion: p.rowVersion }))
  try {
    const kq = await thaoTac.duyetNhieuAsync(dsDuyet, yKien.value)
    const loi: Record<number, string> = {}
    for (const k of kq) if (!k.thanhCong && k.loi) loi[k.id] = thongDiepTheoMa(k.loi.ma, k.loi.message, k.loi.chiTiet).noiDung
    loiDong.value = loi
    const n = kq.filter((k) => k.thanhCong).length
    const m = kq.length - n
    moXacNhan.value = false
    yKien.value = ''
    if (m) thongBao.canhBao(t('thongBao.N7003', { n, m }))
    else thongBao.thanhCong(t('thongBao.N7003', { n, m }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-3 pt-3">
    <WinDataTable
      :columns="cot" :rows="danhSach" :row-key="(r) => r.id" :loading="props.ds.loading.value && danhSach.length === 0"
      :caption="t('donTu.duyet.tab.tangCa')" :empty-title="t('donTu.duyet.rong')" clickable @row-click="phieuChon = $event.id"
    >
      <template #toolbar>
        <WinCheckbox v-model="tatCa" :label="t('donTu.duyet.chonTatCa')" :disabled="!danhSach.length" />
        <slot name="loc" />
        <WinButton
          variant="accent" :icon="CheckCheck" class="ml-auto" :disabled="chon.size === 0" :loading="thaoTac.dangLuu.value"
          @click="moXacNhan = true"
        >
          {{ t('donTu.duyet.duyetDaChon', { n: chon.size }) }}
        </WinButton>
      </template>
      <template #cell-chon="{ row }">
        <span @click.stop>
          <WinCheckbox
            :model-value="chon.has(row.id)" :aria-label="t('donTu.duyet.chonDong', { nv: row.nhanVien.hoTen })"
            @update:model-value="datChon(row.id, $event)"
          />
        </span>
      </template>
      <template #cell-nhanVien="{ row }">
        <span class="flex flex-col">
          <span>{{ row.nhanVien.hoTen }} <span class="text-xs text-fg-muted">({{ row.nhanVien.tenBoPhan }})</span></span>
          <span class="text-xs text-fg-muted">{{ t(`tangCa.hinhThucBu.${row.hinhThucBu}`) }}</span>
        </span>
      </template>
      <template #cell-thoiGian="{ row }">
        <span class="inline-flex items-center gap-1 tabular-nums">
          {{ ngayCoThu(row.ngayOT) }} {{ khoangGio(row.thoiDiemBatDau, row.thoiDiemKetThuc) }}
          <Moon v-if="row.soGioDem > 0" :size="14" :stroke-width="1.75" class="text-fg-muted" :aria-label="t('tangCa.phanDoan.dem')" />
        </span>
      </template>
      <template #cell-soGio="{ row }"><span class="tabular-nums">{{ dinhDangSo(row.soGio) }}</span></template>
      <template #cell-cap="{ row }">{{ t('donTu.duyet.cap', { n: row.trangThai === 'CHO_GM_DUYET' ? 2 : 1 }) }}</template>
      <template #cell-ghiChu="{ row }">
        <span class="flex flex-col gap-0.5 text-sm">
          <span v-if="loiDong[row.id]" class="font-semibold text-danger-fg">{{ loiDong[row.id] }}</span>
          <span v-if="row.canDuyetCap2 && row.trangThai === 'CHO_DUYET'" class="text-warning-fg">{{ t('tangCa.xemTruoc.cap2') }}</span>
          <span v-if="row.lyDo" class="line-clamp-2 text-fg-muted">{{ row.lyDo }}</span>
        </span>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="props.ds.error.value" severity="error" :message="chuanHoaLoi(props.ds.error.value).message" />
    <WinCursorPager
      :trang="props.ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_OT" :so-dong="danhSach.length" :tong-so="props.ds.tongSo.value"
      :co-trang-sau="props.ds.coTrangSau.value" :loading="props.ds.loading.value" :don-vi="t('tangCa.danhSach.donVi')"
      @trang-sau="props.ds.trangSau" @trang-truoc="props.ds.trangTruoc"
    />

    <DrawerPhieuOT :phieu-id="phieuChon" @dong="phieuChon = null" />
    <WinDialog
      v-model:open="moXacNhan" :title="t('donTu.duyet.duyetDaChon', { n: chon.size })" :confirm-text="t('donTu.thaoTac.duyet')"
      :cancel-text="t('chung.dong')" :loading="thaoTac.dangLuu.value" @confirm="duyetDaChon"
    >
      <WinTextArea v-model="yKien" :label="t('donTu.thaoTac.yKien')" :maxlength="500" :rows="3" />
    </WinDialog>
  </div>
</template>
