<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { CalendarPlus, FileUp, Search, SlidersHorizontal } from 'lucide-vue-next'
import {
  WinButton, WinCheckbox, WinComboBox, WinCursorPager, WinDataTable, WinDialog, WinDrawer, WinInfoBar, WinTextBox,
} from '@/components/ui'
import TheSoDu from '@/components/don-tu/so-du/TheSoDu.vue'
import { KICH_THUOC_TRANG_SO_DU, useDanhSachSoDu, useGhiSoDu } from '@/composables/useSoDuNghi'
import { useQuyen } from '@/composables/useQuyen'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { SoDuNghiFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangNgay, dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * "Số dư nghỉ" (F4B.2 – module-4/05 §3.6): bảng NV × số dư theo năm phép, drawer tóm tắt; HR (`PHEP.QUAN_LY`)
 * có điều chỉnh, nhập đầu kỳ, cấp phép năm. Phạm vi dữ liệu theo `DON.XEM` do backend lọc.
 */
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen } = useQuyen()
const laHr = computed(() => coQuyen('PHEP.QUAN_LY'))
const homNay = sangLocalDate(new Date())
const namHienTai = Number(homNay.slice(0, 4))
const ds = useDanhSachSoDu(namHienTai)
const ghi = useGhiSoDu()

const luaChonNam = computed<LuaChon<number>[]>(() =>
  [namHienTai + 1, namHienTai, namHienTai - 1, namHienTai - 2].map((n) => ({ value: n, label: String(n) })))
const namLoc = computed({ get: () => ds.nam.value, set: (v) => (ds.nam.value = v ?? namHienTai) })
const { danhSach: dsBoPhan } = useCayBoPhan()
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
const boPhanLoc = computed({ get: () => ds.boPhanId.value, set: (v) => (ds.boPhanId.value = v ?? null) })

const cot = computed<TableColumn<SoDuNghiFieldsFragment>[]>(() => [
  { key: 'nhanVien', label: t('soDu.danhSach.cot.nhanVien') },
  { key: 'dinhMuc', label: t('soDu.danhSach.cot.dinhMuc'), width: '100px', align: 'right', format: (v) => dinhDangSo(v as number) },
  { key: 'daDung', label: t('soDu.danhSach.cot.daDung'), width: '100px', align: 'right', format: (v) => dinhDangSo(v as number) },
  { key: 'choDuyet', label: t('soDu.danhSach.cot.choDuyet'), width: '100px', align: 'right', format: (v) => dinhDangSo(v as number) },
  { key: 'conLai', label: t('soDu.danhSach.cot.conLai'), width: '100px', align: 'right' },
  { key: 'tonNamTruoc', label: t('soDu.danhSach.cot.ton'), width: '170px', align: 'right' },
  { key: 'nghiBuConLai', label: t('soDu.danhSach.cot.nghiBu'), width: '150px', align: 'right' },
])

const chon = ref<SoDuNghiFieldsFragment | null>(null)
const moDrawer = computed({ get: () => chon.value !== null, set: (v) => { if (!v) chon.value = null } })

const moCapPhep = ref(false)
const namCap = ref<number>(namHienTai)
async function capPhep(): Promise<void> {
  try {
    const kq = await ghi.capPhepAsync(namCap.value)
    moCapPhep.value = false
    thongBao.thanhCong(t('thongBao.N7016', { nam: kq.nam, n: kq.soNhanVienDuocCap }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('soDu.danhSach.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('soDu.danhSach.moTa') }}</p>
    </header>

    <WinDataTable
      :columns="cot" :rows="ds.danhSach.value" :row-key="(r) => r.nhanVien.id"
      :loading="ds.loading.value && ds.danhSach.value.length === 0" :caption="t('soDu.danhSach.tieuDe')"
      :empty-title="t('soDu.danhSach.rong')" :empty-description="t('soDu.danhSach.rongMoTa')" clickable
      @row-click="chon = $event"
    >
      <template #toolbar>
        <WinTextBox
          v-model="ds.tuKhoa.value" type="search" :placeholder="t('soDu.danhSach.timKiem')"
          :aria-label="t('chung.timKiem')" :icon="Search" clearable class="w-64"
        />
        <WinComboBox v-model="namLoc" :options="luaChonNam" :aria-label="t('soDu.danhSach.nam')" class="w-28" />
        <WinComboBox
          v-model="boPhanLoc" :options="luaChonBoPhan" :placeholder="t('soDu.danhSach.locBoPhan')"
          :aria-label="t('soDu.danhSach.locBoPhan')" clearable class="w-48"
        />
        <WinCheckbox v-model="ds.sapMatTon.value" :label="t('soDu.danhSach.sapMatTon')" />
        <WinCheckbox v-model="ds.nghiBuSapHetHan.value" :label="t('soDu.danhSach.nghiBuSapHetHan')" />
        <div v-if="laHr" class="ml-auto flex gap-2">
          <WinButton :icon="CalendarPlus" @click="moCapPhep = true">{{ t('soDu.danhSach.capPhep') }}</WinButton>
          <WinButton :icon="FileUp" @click="router.push({ name: 'don-tu.so-du.nhap' })">{{ t('soDu.danhSach.nhapDauKy') }}</WinButton>
          <WinButton variant="accent" :icon="SlidersHorizontal" @click="router.push({ name: 'don-tu.so-du.dieu-chinh' })">
            {{ t('soDu.danhSach.dieuChinh') }}
          </WinButton>
        </div>
      </template>
      <template #cell-nhanVien="{ row }">
        <span class="flex flex-col">
          <span>{{ row.nhanVien.hoTen }} <span class="font-mono text-xs text-fg-muted">({{ row.nhanVien.maNhanVien }})</span></span>
          <span class="text-xs text-fg-muted">{{ row.nhanVien.tenBoPhan }}</span>
        </span>
      </template>
      <template #cell-conLai="{ row }">
        <span class="font-semibold tabular-nums" :class="row.conLai < 0 ? 'text-danger-fg' : 'text-fg'">{{ dinhDangSo(row.conLai) }}</span>
      </template>
      <template #cell-tonNamTruoc="{ row }">
        <span v-if="row.tonNamTruoc > 0" class="flex flex-col items-end">
          <span class="tabular-nums">{{ dinhDangSo(row.tonNamTruoc) }}</span>
          <span v-if="row.hanTon" class="text-xs" :class="row.hanTon < homNay ? 'text-fg-subtle' : 'text-fg-muted'">
            {{ t('soDu.danhSach.hetHan') }} {{ dinhDangNgay(row.hanTon) }}
          </span>
        </span>
        <span v-else class="text-fg-subtle">–</span>
      </template>
      <template #cell-nghiBuConLai="{ row }">
        <span class="flex flex-col items-end">
          <span class="tabular-nums">{{ dinhDangSo(row.nghiBuConLai) }}</span>
          <span v-if="row.nghiBuSapHetHan > 0" class="text-xs font-semibold tabular-nums text-warning-fg">
            {{ t('soDu.dashboard.sapHetHan', { n: dinhDangSo(row.nghiBuSapHetHan) }) }}
          </span>
        </span>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="ds.error.value" severity="error" :message="chuanHoaLoi(ds.error.value).message" />
    <WinCursorPager
      :trang="ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_SO_DU" :so-dong="ds.danhSach.value.length"
      :tong-so="ds.tongSo.value" :co-trang-sau="ds.coTrangSau.value" :loading="ds.loading.value"
      :don-vi="t('soDu.danhSach.donVi')" @trang-sau="ds.trangSau" @trang-truoc="ds.trangTruoc"
    />

    <WinDrawer
      v-model:open="moDrawer" :title="chon?.nhanVien.hoTen" width="760px"
      :subtitle="chon ? `${chon.nhanVien.maNhanVien} · ${chon.nhanVien.tenBoPhan}` : undefined"
    >
      <TheSoDu v-if="chon" :so-du="chon" :hom-nay="homNay" />
      <template #footer>
        <div class="flex w-full gap-2">
          <WinButton
            v-if="laHr && chon" :icon="SlidersHorizontal"
            @click="router.push({ name: 'don-tu.so-du.dieu-chinh', query: { nv: chon.nhanVien.id } })"
          >
            {{ t('soDu.danhSach.dieuChinh') }}
          </WinButton>
          <WinButton
            v-if="chon" variant="accent" class="ml-auto"
            @click="router.push({ name: 'don-tu.so-du.chi-tiet', params: { id: chon.nhanVien.id }, query: { nam: ds.nam.value } })"
          >
            {{ t('soDu.danhSach.xemChiTiet') }}
          </WinButton>
        </div>
      </template>
    </WinDrawer>

    <WinDialog
      v-model:open="moCapPhep" :title="t('soDu.capPhep.tieuDe')"
      :confirm-text="t('soDu.capPhep.chay')" :loading="ghi.dangLuu.value" @confirm="capPhep"
    >
      <p class="text-fg-muted">{{ t('soDu.capPhep.moTa') }}</p>
      <WinComboBox v-model="namCap" :options="luaChonNam" :label="t('soDu.capPhep.nam')" class="mt-3 w-40" />
    </WinDialog>
  </div>
</template>
