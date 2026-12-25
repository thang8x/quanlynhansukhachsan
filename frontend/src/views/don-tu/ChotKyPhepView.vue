<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { ArrowLeft, FileSpreadsheet, Lock, Search } from 'lucide-vue-next'
import {
  WinBadge, WinButton, WinCheckbox, WinComboBox, WinCursorPager, WinDataTable, WinDialog, WinInfoBar, WinTextBox,
} from '@/components/ui'
import { KICH_THUOC_TRANG_CHOT, useDanhSachKyPhepNam, useGhiKyPhep, useKyLuongMo, useXemTruocChot } from '@/composables/useKyPhepNam'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { XemTruocChotKyPhepQuery } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import { buocTuQuery } from '@/utils/formSoDu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang xem trước chốt năm / chốt tồn (v0.13 – module-4/05 §3.12): bảng NV × số liệu, lọc, xuất Excel; khung
 * "Trước khi chốt" có tổng và (chốt tồn) kỳ lương nhận quy đổi. Chốt ⇒ Q7010 / Q7011 ⇒ N7022 ⇒ về tab Kỳ phép năm.
 */
type Dong = NonNullable<NonNullable<XemTruocChotKyPhepQuery['xemTruocChotKyPhep']['dong']>['nodes']>[number]

const props = defineProps<{ nam: number }>()
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const buoc = computed(() => buocTuQuery(route.query.buoc))
const laTon = computed(() => buoc.value === 'CHOT_TON')
const veTruoc = { name: 'don-tu.cau-hinh', query: { tab: 'ky-phep' } }

const xt = useXemTruocChot(() => props.nam, buoc)
const { danhSach: dsKy } = useDanhSachKyPhepNam()
const ky = computed(() => dsKy.value.find((k) => k.nam === props.nam) ?? null)
const { danhSach: dsKyLuong, loading: dangTaiKyLuong } = useKyLuongMo(laTon)
const kyLuongId = ref<number | null>(null)
const luaChonKyLuong = computed<LuaChon<number>[]>(() => dsKyLuong.value.map((k) => ({
  value: k.id, label: t('soDu.kyPhep.kyLuong', { thang: k.thang, nam: k.nam }),
  moTa: `${dinhDangNgay(k.tuNgay)} – ${dinhDangNgay(k.denNgay)}`,
})))
const tenKyLuong = computed(() => luaChonKyLuong.value.find((k) => k.value === kyLuongId.value)?.label ?? '')
const { danhSach: dsBoPhan } = useCayBoPhan()
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
const boPhanLoc = computed({ get: () => xt.boPhanId.value, set: (v) => (xt.boPhanId.value = v ?? null) })

const so = (v: unknown) => dinhDangSo(v as number | null)
const cot = computed<TableColumn<Dong>[]>(() => [
  { key: 'nhanVien', label: t('soDu.chot.cot.nhanVien') },
  { key: 'dinhMuc', label: t('soDu.chot.cot.dinhMuc'), width: '90px', align: 'right', format: so },
  { key: 'daCap', label: t('soDu.chot.cot.daCap'), width: '90px', align: 'right', format: so },
  { key: 'daDung', label: t('soDu.chot.cot.daDung'), width: '90px', align: 'right', format: so },
  { key: 'tonChuyen', label: t('soDu.chot.cot.tonChuyen'), width: '100px', align: 'right', format: so },
  ...(laTon.value ? [
    { key: 'tonDaDung', label: t('soDu.chot.cot.tonDaDung'), width: '100px', align: 'right' as const, format: so },
    { key: 'tonQuyDoiTien', label: t('soDu.chot.cot.quyDoi'), width: '110px', align: 'right' as const },
  ] : []),
  { key: 'gioBu', label: t('soDu.chot.cot.gioBu'), width: '190px', align: 'right' },
])

const coTheChot = computed(() =>
  !!ky.value && (laTon.value ? ky.value.trangThai === 'DA_CHOT_NAM' && kyLuongId.value !== null : ky.value.trangThai === 'MO'))
const moXacNhan = ref(false)
const loiChung = ref('')
const ghi = useGhiKyPhep()
const cauHoi = computed(() => {
  const tc = xt.tongCong.value
  if (laTon.value)
    return t('thongBao.Q7011', { soNgay: dinhDangSo(tc?.tonQuyDoiTien ?? 0), nam: props.nam, soNv: tc?.soNhanVien ?? 0, ky: tenKyLuong.value })
  return t('thongBao.Q7010', { nam: props.nam, soNv: tc?.soNhanVien ?? 0 })
})

async function chot(): Promise<void> {
  const k = ky.value
  if (!k) return
  loiChung.value = ''
  try {
    if (laTon.value && kyLuongId.value !== null) await ghi.chotTonAsync(k.nam, k.rowVersion, kyLuongId.value)
    else await ghi.chotNamAsync(k.nam, k.rowVersion)
    moXacNhan.value = false
    thongBao.thanhCong(t('thongBao.N7022', { buoc: t(`soDu.kyPhep.buoc.${buoc.value}`), nam: k.nam }))
    void router.push(veTruoc)
  } catch (e) {
    moXacNhan.value = false
    loiChung.value = chuanHoaLoi(e).message
  }
}

async function xuat(): Promise<void> {
  try {
    await xt.xuatExcel()
    thongBao.thanhCong(t('soDu.chot.daXuat'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="router.push(veTruoc)">{{ t('soDu.kyPhep.tab') }}</WinButton>
    </div>
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">
        {{ laTon ? t('soDu.chot.tieuDeTon', { nam: props.nam }) : t('soDu.chot.tieuDeNam', { nam: props.nam }) }}
      </h1>
      <p class="text-sm text-fg-muted">{{ laTon ? t('soDu.chot.moTaTon') : t('soDu.chot.moTaNam') }}</p>
    </header>

    <div class="grid items-start gap-4 lg:grid-cols-[minmax(0,1fr)_20rem]">
      <div class="flex min-w-0 flex-col gap-3">
        <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
        <WinDataTable
          :columns="cot" :rows="xt.danhSach.value" :row-key="(r) => r.nhanVien.id"
          :loading="xt.loading.value && xt.danhSach.value.length === 0" :caption="t('soDu.chot.truocKhiLuu')"
          :empty-title="t('soDu.chot.rong')"
        >
          <template #toolbar>
            <WinTextBox
              v-model="xt.tuKhoa.value" type="search" :placeholder="t('soDu.chot.timKiem')" :aria-label="t('chung.timKiem')"
              :icon="Search" clearable class="w-60"
            />
            <WinComboBox
              v-model="boPhanLoc" :options="luaChonBoPhan" :placeholder="t('soDu.danhSach.locBoPhan')"
              :aria-label="t('soDu.danhSach.locBoPhan')" clearable class="w-48"
            />
            <WinCheckbox v-model="xt.chiGiaHanRieng.value" :label="t('soDu.chot.chiGiaHan')" />
            <WinButton :icon="FileSpreadsheet" :loading="xt.dangXuat.value" class="ml-auto" @click="xuat">
              {{ t('soDu.chot.xuatExcel') }}
            </WinButton>
          </template>
          <template #cell-nhanVien="{ row }">
            <span class="flex flex-col">
              <span class="flex items-center gap-2">
                {{ row.nhanVien.hoTen }} <span class="font-mono text-xs text-fg-muted">({{ row.nhanVien.maNhanVien }})</span>
                <WinBadge v-if="row.giaHanRieng && row.hanRieng" variant="brass" size="sm">
                  {{ t('soDu.chot.giaHanDen', { ngay: dinhDangNgay(row.hanRieng) }) }}
                </WinBadge>
              </span>
              <span class="text-xs text-fg-muted">{{ row.nhanVien.tenBoPhan }}</span>
            </span>
          </template>
          <template #cell-tonQuyDoiTien="{ row }">
            <span class="font-semibold tabular-nums" :class="row.giaHanRieng ? 'text-fg-subtle line-through' : 'text-fg'">
              {{ dinhDangSo(row.tonQuyDoiTien) }}
            </span>
          </template>
          <template #cell-gioBu="{ row }">
            <span class="text-xs tabular-nums text-fg-muted">
              {{ t('soDu.chot.gioBu', { quyDoi: dinhDangSo(row.gioBuQuyDoi), daDung: dinhDangSo(row.gioBuDaDung), chuyen: dinhDangSo(row.gioBuChuyenTien) }) }}
            </span>
          </template>
        </WinDataTable>
        <WinInfoBar v-if="xt.error.value" severity="error" :message="chuanHoaLoi(xt.error.value).message" />
        <WinCursorPager
          :trang="xt.trang.value" :kich-thuoc="KICH_THUOC_TRANG_CHOT" :so-dong="xt.danhSach.value.length"
          :tong-so="xt.tongSo.value" :co-trang-sau="xt.coTrangSau.value" :loading="xt.loading.value"
          :don-vi="t('soDu.chot.donVi')" @trang-sau="xt.trangSau" @trang-truoc="xt.trangTruoc"
        />
      </div>

      <aside class="flex flex-col gap-4 lg:sticky lg:top-4">
        <section class="win-layer flex flex-col gap-2 p-4" :aria-label="t('soDu.chot.truocKhiLuu')">
          <h2 class="text-sm font-semibold text-fg-muted">{{ t('soDu.chot.truocKhiLuu') }}</h2>
          <ul v-if="xt.tongCong.value" class="flex flex-col gap-1 text-sm tabular-nums text-fg">
            <li>{{ t('soDu.chot.tongNv', { n: xt.tongCong.value.soNhanVien }) }}</li>
            <li>{{ t('soDu.chot.tongTon', { n: dinhDangSo(xt.tongCong.value.tonChuyen) }) }}</li>
            <li v-if="laTon" class="font-semibold">{{ t('soDu.chot.tongQuyDoi', { n: dinhDangSo(xt.tongCong.value.tonQuyDoiTien) }) }}</li>
            <li v-if="xt.tongCong.value.soGiaHanRieng > 0" class="text-brass-fg">
              {{ t('soDu.chot.soGiaHan', { n: xt.tongCong.value.soGiaHanRieng }) }}
            </li>
          </ul>
          <template v-if="laTon">
            <WinInfoBar
              v-if="!dangTaiKyLuong && dsKyLuong.length === 0" severity="warning" :message="t('soDu.chot.khongCoKyLuong')"
            />
            <WinComboBox
              v-else v-model="kyLuongId" :options="luaChonKyLuong" :label="t('soDu.chot.kyLuong')"
              :hint="t('soDu.chot.kyLuongGoiY')" required
            />
          </template>
        </section>
        <section class="win-layer flex gap-2 p-4">
          <WinButton variant="accent" :icon="Lock" :disabled="!coTheChot" class="flex-1" @click="moXacNhan = true">
            {{ t('soDu.chot.nut') }}
          </WinButton>
          <WinButton @click="router.push(veTruoc)">{{ t('chung.huy') }}</WinButton>
        </section>
      </aside>
    </div>

    <WinDialog
      v-model:open="moXacNhan" :title="laTon ? t('soDu.chot.tieuDeTon', { nam: props.nam }) : t('soDu.chot.tieuDeNam', { nam: props.nam })"
      :message="cauHoi" :confirm-text="t('soDu.chot.nut')" :loading="ghi.dangLuu.value" @confirm="chot"
    />
  </div>
</template>
