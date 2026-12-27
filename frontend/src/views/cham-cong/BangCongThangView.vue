<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { FileSpreadsheet, Lock, LockOpen, RefreshCw, Search } from 'lucide-vue-next'
import {
  WinButton, WinCheckbox, WinComboBox, WinCursorPager, WinDialog, WinInfoBar, WinTabs, WinTextArea, WinTextBox,
} from '@/components/ui'
import BangChiTietBangCong from '@/components/cham-cong/bang-cong/BangChiTietBangCong.vue'
import DrawerDongBangCong from '@/components/cham-cong/bang-cong/DrawerDongBangCong.vue'
import HopThoaiChotBangCong from '@/components/cham-cong/bang-cong/HopThoaiChotBangCong.vue'
import HopThoaiXacNhanBoPhan from '@/components/cham-cong/bang-cong/HopThoaiXacNhanBoPhan.vue'
import KhoiBoPhanBangCong from '@/components/cham-cong/bang-cong/KhoiBoPhanBangCong.vue'
import KhoiDieuKienChot from '@/components/cham-cong/bang-cong/KhoiDieuKienChot.vue'
import TabDoiSoatBangCong from '@/components/cham-cong/bang-cong/TabDoiSoatBangCong.vue'
import ThanhKyBangCong from '@/components/cham-cong/bang-cong/ThanhKyBangCong.vue'
import {
  KICH_THUOC_TRANG_BANG_CONG, useBangCongThang, useThaoTacBangCong, useTrangThaiBangCong, useXuatBangCong,
} from '@/composables/useBangCong'
import { useGiaTriTre } from '@/composables/useGiaTriTre'
import { useQuyen } from '@/composables/useQuyen'
import type { DongBangCongFieldsFragment, TrangThaiBangCongKyFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon, TheTab } from '@/types/ui'
import { canLyDoChot, dieuKienCanhBao } from '@/utils/bangCong'
import { sangLocalDate } from '@/utils/dinhDang'
import { kyKe, kyTuQuery, type Ky } from '@/utils/kyDonTu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Bảng công tháng (F5D.1 – module-5/05 §3.10): dải kỳ, xác nhận theo bộ phận (TBP), điều kiện chốt + chốt / mở khóa (HR),
 * tab bảng chi tiết và tab đối soát. Kỳ trong `?nam=&thang=` (mặc định tháng trước), tab trong `?tab=`.
 */
type BoPhan = TrangThaiBangCongKyFieldsFragment['boPhan'][number]
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen, phamVi } = useQuyen()
const homNay = sangLocalDate(new Date())

const ky = computed<Ky>(() => kyTuQuery(route.query.nam, route.query.thang, homNay))
function doiKy(delta: number): void {
  const k = kyKe(ky.value, delta)
  void router.replace({ query: { ...route.query, nam: String(k.nam), thang: String(k.thang) } })
}
const tabs = computed<TheTab[]>(() => [
  { key: 'chi-tiet', label: t('bangCong.tab.chiTiet') },
  { key: 'doi-soat', label: t('bangCong.tab.doiSoat') },
])
const tab = computed({
  get: () => (route.query.tab === 'doi-soat' ? 'doi-soat' : 'chi-tiet'),
  set: (v: string) => { void router.replace({ query: { ...route.query, tab: v } }) },
})

const toanKs = computed(() => phamVi('BANG_CONG.XEM') === 'TOAN_KHACH_SAN')
const choChot = computed(() => coQuyen('BANG_CONG.CHOT', 'TOAN_KHACH_SAN'))
const choMoKhoa = computed(() => coQuyen('BANG_CONG.MO_KHOA', 'TOAN_KHACH_SAN'))
const choXacNhan = computed(() => coQuyen('BANG_CONG.XAC_NHAN'))

const tt = useTrangThaiBangCong(ky)
const kyMo = computed(() => tt.trangThai.value?.trangThaiKy === 'MO')
const dsBoPhan = computed(() => tt.trangThai.value?.boPhan ?? [])
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.boPhan.id, label: b.boPhan.ten, moTa: b.boPhan.ma })))
const boPhanId = ref<number | null>(null)
watch(dsBoPhan, (ds) => { if (!toanKs.value && boPhanId.value === null && ds.length === 1) boPhanId.value = ds[0]!.boPhan.id })
const timKiem = ref('')
const timKiemTre = useGiaTriTre(timKiem)
const chiCoCanhBao = ref(false)
const bang = useBangCongThang(ky, () => ({ boPhanId: boPhanId.value, timKiem: timKiemTre.value, chiCoCanhBao: chiCoCanhBao.value }))

const thaoTac = useThaoTacBangCong()
const xuat = useXuatBangCong()
const dongChon = ref<DongBangCongFieldsFragment | null>(null)
const moDrawer = computed({ get: () => dongChon.value !== null, set: (v: boolean) => { if (!v) dongChon.value = null } })
const ngayCuoiKy = computed(() => sangLocalDate(new Date(ky.value.nam, ky.value.thang, 0)))
const bpXacNhan = ref<BoPhan | null>(null)
const moXacNhan = computed({ get: () => bpXacNhan.value !== null, set: (v: boolean) => { if (!v) bpXacNhan.value = null } })
const moChot = ref(false)
const moMoKhoa = ref(false)
const lyDoMoKhoa = ref('')
const loiMoKhoa = ref('')

async function chay(fn: () => Promise<unknown>): Promise<void> {
  try {
    await fn()
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
const tongHop = () => chay(() => thaoTac.tongHopAsync(ky.value, boPhanId.value))
const xuatExcel = () => chay(() => xuat.xuat('bang-cong', ky.value, boPhanId.value))

function batDauMoKhoa(): void {
  lyDoMoKhoa.value = ''
  loiMoKhoa.value = ''
  moMoKhoa.value = true
}
async function moKhoa(): Promise<void> {
  if (!lyDoMoKhoa.value.trim()) {
    loiMoKhoa.value = t('thongBao.E7026')
    return
  }
  try {
    await thaoTac.moKhoaAsync(ky.value, lyDoMoKhoa.value)
    moMoKhoa.value = false
    thongBao.thanhCong(t('thongBao.N7013', ky.value))
  } catch (e) {
    loiMoKhoa.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('bangCong.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('bangCong.moTa') }}</p>
    </header>

    <ThanhKyBangCong :ky="ky" :trang-thai="tt.trangThai.value" :hom-nay="homNay" @doi-ky="doiKy">
      <template #hanh-dong>
        <WinButton v-if="kyMo" :icon="RefreshCw" :loading="thaoTac.dangLuu.value" @click="tongHop">{{ t('bangCong.nut.tongHop') }}</WinButton>
        <WinButton :icon="FileSpreadsheet" :loading="xuat.dangXuat.value" @click="xuatExcel">{{ t('bangCong.nut.xuatExcel') }}</WinButton>
        <WinButton v-if="kyMo && choChot" variant="accent" :icon="Lock" @click="moChot = true">{{ t('bangCong.nut.chot') }}</WinButton>
        <WinButton v-if="tt.trangThai.value?.trangThaiKy === 'DA_CHOT_CONG' && choMoKhoa" :icon="LockOpen" @click="batDauMoKhoa">
          {{ t('bangCong.nut.moKhoa') }}
        </WinButton>
      </template>
    </ThanhKyBangCong>

    <WinInfoBar v-if="tt.error.value" severity="error" :message="chuanHoaLoi(tt.error.value).message" />
    <WinInfoBar v-if="kyMo" severity="info" :message="t('bangCong.tamTinh')" />

    <div class="grid gap-4" :class="{ 'xl:grid-cols-[minmax(0,2fr)_minmax(0,1fr)]': choChot && kyMo }">
      <KhoiBoPhanBangCong
        :bo-phan="dsBoPhan" :loading="tt.loading.value" :cho-xac-nhan="choXacNhan && kyMo" :bo-phan-chon="boPhanId"
        @xac-nhan="bpXacNhan = $event" @chon="boPhanId = boPhanId === $event && toanKs ? null : $event"
      />
      <KhoiDieuKienChot
        v-if="choChot && kyMo" :dieu-kien="tt.trangThai.value?.dieuKienChot ?? []" :loading="tt.loading.value" @doi-soat="tab = 'doi-soat'"
      />
    </div>

    <WinTabs v-model="tab" :tabs="tabs" :aria-label="t('bangCong.tieuDe')">
      <template #panel-chi-tiet>
        <div class="flex flex-col gap-3">
          <WinInfoBar v-if="bang.error.value" severity="error" :message="chuanHoaLoi(bang.error.value).message" />
          <BangChiTietBangCong :ky="ky" :danh-sach="bang.danhSach.value" :loading="bang.loading.value" @chon="dongChon = $event">
            <template #toolbar>
              <WinComboBox
                v-model="boPhanId" :options="luaChonBoPhan" :placeholder="t('bangCong.boLoc.tatCaBoPhan')"
                :aria-label="t('bangCong.boLoc.boPhan')" :clearable="toanKs" class="w-56"
              />
              <WinTextBox v-model="timKiem" :placeholder="t('bangCong.boLoc.timKiem')" :aria-label="t('bangCong.boLoc.timKiem')" :icon="Search" class="w-64" />
              <WinCheckbox v-model="chiCoCanhBao" :label="t('bangCong.boLoc.chiCoCanhBao')" />
            </template>
          </BangChiTietBangCong>
          <WinCursorPager
            :trang="bang.trang.value" :kich-thuoc="KICH_THUOC_TRANG_BANG_CONG" :so-dong="bang.danhSach.value.length" :tong-so="bang.tongSo.value"
            :co-trang-sau="bang.coTrangSau.value" :loading="bang.loading.value" :don-vi="t('bangCong.donVi')"
            @trang-sau="bang.trangSau" @trang-truoc="bang.trangTruoc"
          />
        </div>
      </template>
      <template #panel-doi-soat>
        <TabDoiSoatBangCong :ky="ky" :bo-phan-id="boPhanId" :bat="tab === 'doi-soat'" :cho-xuat="toanKs" />
      </template>
    </WinTabs>

    <DrawerDongBangCong v-if="dongChon" v-model:open="moDrawer" :dong="dongChon" :ngay-cuoi="ngayCuoiKy" />
    <HopThoaiXacNhanBoPhan v-if="bpXacNhan" v-model:open="moXacNhan" :ky="ky" :bo-phan-id="bpXacNhan.boPhan.id" :ten-bo-phan="bpXacNhan.boPhan.ten" />
    <HopThoaiChotBangCong
      v-model:open="moChot" :ky="ky" :can-ly-do="canLyDoChot(tt.trangThai.value, homNay)"
      :canh-bao="dieuKienCanhBao(tt.trangThai.value?.dieuKienChot ?? [])"
    />
    <WinDialog
      v-model:open="moMoKhoa" :title="t('bangCong.nut.moKhoa')" :confirm-text="t('bangCong.nut.moKhoa')" :cancel-text="t('chung.huy')"
      :loading="thaoTac.dangLuu.value" @confirm="moKhoa"
    >
      <div class="flex flex-col gap-3">
        <p class="text-fg-muted">{{ t('thongBao.Q7005', ky) }}</p>
        <WinTextArea v-model="lyDoMoKhoa" :label="t('kyDonTu.lyDoMoKhoa')" required :maxlength="500" :rows="3" :error="loiMoKhoa" />
      </div>
    </WinDialog>
  </div>
</template>
