<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { CheckCheck, Paperclip } from 'lucide-vue-next'
import { WinButton, WinCheckbox, WinComboBox, WinCursorPager, WinDataTable, WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import DrawerDon from './DrawerDon.vue'
import { KICH_THUOC_TRANG_DON, useDonChoDuyet, useThaoTacDon, type DonTomTat } from '@/composables/useDonNghi'
import { useMoTaDon } from '@/composables/useMoTaDon'
import { useChonNhieu } from '@/composables/useChonNhieu'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon, TableColumn } from '@/types/ui'
import { chuanHoaLoi, thongDiepTheoMa } from '@/utils/loi'

/**
 * Tab *Nghỉ phép* của hộp duyệt (F4C.2 – module-4/05 §3.3): đơn đang chờ chính tôi duyệt (BE lọc). Chọn nhiều ⇒
 * `duyetNhieuDon`, mỗi đơn một giao dịch; dòng lỗi giữ lại kèm thông điệp theo mã (N7003). Bấm dòng ⇒ drawer.
 */
const props = defineProps<{ ds: ReturnType<typeof useDonChoDuyet>; luaChonBoPhan: LuaChon<number>[] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { khoang, soLuong } = useMoTaDon()
const thaoTac = useThaoTacDon()
const danhSach = computed(() => props.ds.danhSach.value)
const { chon, tatCa, datChon } = useChonNhieu(danhSach)
const loiDong = ref<Record<number, string>>({})
const donChon = ref<number | null>(null)
const moXacNhan = ref(false)
const yKien = ref('')

const cot = computed<TableColumn<DonTomTat>[]>(() => [
  { key: 'chon', label: '', width: '48px' },
  { key: 'nhanVien', label: t('donTu.danhSach.cot.nhanVien') },
  { key: 'thoiGian', label: t('donTu.danhSach.cot.thoiGian') },
  { key: 'soLuong', label: t('donTu.danhSach.cot.soLuong'), width: '110px', align: 'right' },
  { key: 'cap', label: t('donTu.chiTiet.capDuyet'), width: '90px' },
  { key: 'ghiChu', label: t('donTu.chiTiet.lyDo') },
])

async function duyetDaChon(): Promise<void> {
  const dsDuyet = danhSach.value.filter((d) => chon.value.has(d.id)).map((d) => ({ id: d.id, rowVersion: d.rowVersion }))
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
      :caption="t('donTu.duyet.tab.nghiPhep')" :empty-title="t('donTu.duyet.rong')" clickable @row-click="donChon = $event.id"
    >
      <template #toolbar>
        <WinCheckbox v-model="tatCa" :label="t('donTu.duyet.chonTatCa')" :disabled="!danhSach.length" />
        <WinComboBox
          v-model="props.ds.boPhanId.value" :options="props.luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
          :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-48"
        />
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
          <span class="text-xs text-fg-muted">{{ row.loaiNghiPhep.ten }}</span>
        </span>
      </template>
      <template #cell-thoiGian="{ row }">{{ khoang(row) }}</template>
      <template #cell-soLuong="{ row }"><span class="tabular-nums">{{ soLuong(row) }}</span></template>
      <template #cell-cap="{ row }">{{ t('donTu.duyet.cap', { n: row.trangThai === 'CHO_GM_DUYET' ? 2 : 1 }) }}</template>
      <template #cell-ghiChu="{ row }">
        <span class="flex flex-col gap-0.5 text-sm">
          <span v-if="loiDong[row.id]" class="font-semibold text-danger-fg">{{ loiDong[row.id] }}</span>
          <span v-if="row.giayTo" class="flex items-center gap-1 text-fg-muted"><Paperclip :size="14" :stroke-width="1.75" />{{ row.giayTo.tenFile }}</span>
          <span v-if="row.lyDo" class="line-clamp-2 text-fg-muted">{{ row.lyDo }}</span>
        </span>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="props.ds.error.value" severity="error" :message="chuanHoaLoi(props.ds.error.value).message" />
    <WinCursorPager
      :trang="props.ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_DON" :so-dong="danhSach.length" :tong-so="props.ds.tongSo.value"
      :co-trang-sau="props.ds.coTrangSau.value" :loading="props.ds.loading.value" :don-vi="t('donTu.danhSach.donVi')"
      @trang-sau="props.ds.trangSau" @trang-truoc="props.ds.trangTruoc"
    />

    <DrawerDon :don-id="donChon" @dong="donChon = null" />
    <WinDialog
      v-model:open="moXacNhan" :title="t('donTu.duyet.duyetDaChon', { n: chon.size })" :confirm-text="t('donTu.thaoTac.duyet')"
      :cancel-text="t('chung.dong')" :loading="thaoTac.dangLuu.value" @confirm="duyetDaChon"
    >
      <WinTextArea v-model="yKien" :label="t('donTu.thaoTac.yKien')" :maxlength="500" :rows="3" />
    </WinDialog>
  </div>
</template>
