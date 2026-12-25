<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { CalendarRange, ChevronLeft, ChevronRight, List, Search } from 'lucide-vue-next'
import {
  WinButton, WinCheckbox, WinComboBox, WinCursorPager, WinEmptyState, WinInfoBar, WinSkeleton, WinTextBox,
} from '@/components/ui'
import DanhSachLichNghi from './DanhSachLichNghi.vue'
import GanttLichNghi from './GanttLichNghi.vue'
import DrawerDon from '@/components/don-tu/don/DrawerDon.vue'
import HopThoaiDoiThoiGian from '@/components/don-tu/don/HopThoaiDoiThoiGian.vue'
import { useLoaiNghi } from '@/composables/useCauHinhNghiPhep'
import type { DonDoiThoiGian, XuLyLoi } from '@/composables/useDonNghi'
import { KICH_THUOC_TRANG_LICH, useLichNghiPhep, type DonTrenLich } from '@/composables/useLichNghiPhep'
import { useQuyen } from '@/composables/useQuyen'
import { useTuKhoaTre } from '@/composables/useTrangCursor'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { TrangThaiDon } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { useXacThucStore } from '@/stores/useXacThucStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { cacNgay, doiKhoang, khoangTheoKieu, type KieuKhoang } from '@/utils/donNghi'
import type { KhoangDon } from '@/utils/keoThaDon'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Lịch nghỉ phép (F4C.3 – module-4/05 §3.11): thanh công cụ chung, chế độ Gantt / Danh sách, bộ lọc lưu trên URL
 * (`dongBoUrl`). Dùng cho trang `don-tu.lich-nghi` và tab *Lịch* của Đơn của tôi (`chiCuaToi`).
 * Kéo thả / nút "Đổi thời gian" ⇒ `HopThoaiDoiThoiGian` (xem trước, Q7009). Bấm ô trống ⇒ form gửi đơn điền sẵn ngày.
 */
const props = defineProps<{ chiCuaToi?: boolean; dongBoUrl?: boolean }>()
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const xacThuc = useXacThucStore()
const { coQuyen } = useQuyen()
const homNay = sangLocalDate(new Date())
const TAT_CA_TRANG_THAI: TrangThaiDon[] = ['CHO_DUYET', 'TBP_DA_DUYET', 'CHO_GM_DUYET', 'DA_DUYET', 'TU_CHOI', 'DA_HUY']

const q = props.dongBoUrl ? route.query : {}
const docChuoi = (k: string) => (typeof q[k] === 'string' ? (q[k] as string) : '')
const neo = ref(/^\d{4}-\d{2}-\d{2}$/.test(docChuoi('tu')) ? docChuoi('tu') : homNay)
const kieu = ref<KieuKhoang>((['tuan', 'thang', 'quy'] as const).find((k) => k === docChuoi('kieu')) ?? 'thang')
const cheDo = ref<'gantt' | 'danh-sach'>(
  docChuoi('cheDo') === 'gantt' || docChuoi('cheDo') === 'danh-sach'
    ? (docChuoi('cheDo') as 'gantt' | 'danh-sach')
    : typeof window !== 'undefined' && window.innerWidth < 1024 ? 'danh-sach' : 'gantt',
)
const boPhanId = ref<number | null>(Number(docChuoi('boPhanId')) || null)
const loaiId = ref<number | null>(Number(docChuoi('loai')) || null)
const gomDaDong = ref(docChuoi('dong') === '1')
const { tuKhoa, daAp } = useTuKhoaTre()
tuKhoa.value = docChuoi('tk')

const khoang = computed(() => khoangTheoKieu(neo.value, kieu.value))
const ngay = computed(() => cacNgay(khoang.value.tu, khoang.value.den))
const lich = useLichNghiPhep(() => ({
  tuNgay: khoang.value.tu, denNgay: khoang.value.den, boPhanId: boPhanId.value, loaiNghiPhepIds: loaiId.value ? [loaiId.value] : [],
  trangThai: gomDaDong.value ? TAT_CA_TRANG_THAI : null, timKiem: daAp.value, chiCuaToi: !!props.chiCuaToi,
}))

watch([neo, kieu, cheDo, boPhanId, loaiId, gomDaDong, daAp], () => {
  if (!props.dongBoUrl) return
  const query: Record<string, string> = { ...(route.query as Record<string, string>), cheDo: cheDo.value, kieu: kieu.value, tu: khoang.value.tu }
  for (const [k, v] of [['boPhanId', boPhanId.value], ['loai', loaiId.value], ['tk', daAp.value], ['dong', gomDaDong.value ? '1' : '']] as const) {
    if (v) query[k] = String(v)
    else delete query[k]
  }
  void router.replace({ query })
})

const { danhSach: dsBoPhan } = useCayBoPhan()
const { danhSach: dsLoai } = useLoaiNghi(true)
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
const luaChonLoai = computed<LuaChon<number>[]>(() => dsLoai.value.map((l) => ({ value: l.id, label: l.ten })))
const luaChonKieu = computed<LuaChon<KieuKhoang>[]>(() =>
  (['tuan', 'thang', 'quy'] as const).map((k) => ({ value: k, label: t(`donTu.lich.kieu.${k}`) })))
const kieuChon = computed({ get: () => kieu.value, set: (v) => (kieu.value = v ?? 'thang') })
const nhanKhoang = computed(() => `${dinhDangNgay(khoang.value.tu)} – ${dinhDangNgay(khoang.value.den)}`)

const donChon = ref<number | null>(null)
const doi = ref<{ don: DonDoiThoiGian; khoang: KhoangDon | null; nhanVienId: number } | null>(null)
const moDoi = computed({ get: () => doi.value !== null, set: (v) => { if (!v) doi.value = null } })
const dangCho = computed<ReadonlySet<number>>(() => new Set(doi.value ? [doi.value.don.id] : []))
const sangDonDoi = (d: DonTrenLich): DonDoiThoiGian => ({ ...d })

function moDoiThoiGian(d: DonTrenLich, nhanVienId: number, k: KhoangDon | null = null): void {
  doi.value = { don: sangDonDoi(d), khoang: k, nhanVienId }
}
const xuLyLoi: XuLyLoi = (e, datLoi) => {
  const l = chuanHoaLoi(e)
  if (l.ma === 'DU_LIEU_DA_THAY_DOI') {
    thongBao.canhBao(t('donTu.thaoTac.doiDuoc'))
    doi.value = null
    void lich.refetch()
  } else if (datLoi) datLoi(l.message)
  else thongBao.loi(l.message)
}

function chonO(nhanVienId: number, d: string): void {
  if (nhanVienId === xacThuc.nguoiDung?.nhanVienId && coQuyen('DON.TAO'))
    void router.push({ name: 'ca-nhan.don.nghi-phep.tao', query: { tu: d } })
  else if (coQuyen('DON.TAO', 'TOAN_KHACH_SAN'))
    void router.push({ name: 'don-tu.nghi-phep.tao', query: { tu: d, nv: nhanVienId } })
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <div class="win-layer flex flex-wrap items-center gap-2 p-3">
      <WinButton size="sm" variant="subtle" icon-only :icon="ChevronLeft" :aria-label="t('donTu.lich.truoc')" @click="neo = doiKhoang(khoang.tu, kieu, -1)" />
      <WinButton size="sm" @click="neo = homNay">{{ t('donTu.lich.homNay') }}</WinButton>
      <WinButton size="sm" variant="subtle" icon-only :icon="ChevronRight" :aria-label="t('donTu.lich.sau')" @click="neo = doiKhoang(khoang.tu, kieu, 1)" />
      <span class="min-w-48 text-sm font-semibold tabular-nums text-fg">{{ nhanKhoang }}</span>
      <WinComboBox v-model="kieuChon" :options="luaChonKieu" :aria-label="t('donTu.lich.kieu.thang')" class="w-28" />
      <WinComboBox
        v-if="!props.chiCuaToi" v-model="boPhanId" :options="luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
        :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-44"
      />
      <WinComboBox
        v-model="loaiId" :options="luaChonLoai" :placeholder="t('donTu.danhSach.locLoai')" :aria-label="t('donTu.danhSach.locLoai')"
        clearable class="w-40"
      />
      <WinTextBox
        v-if="!props.chiCuaToi" v-model="tuKhoa" type="search" :placeholder="t('donTu.danhSach.timKiem')" :aria-label="t('chung.timKiem')"
        :icon="Search" clearable class="w-52"
      />
      <WinCheckbox v-model="gomDaDong" :label="t('donTu.lich.gomDaDong')" />
      <div class="ml-auto flex gap-1" role="group">
        <WinButton size="sm" :variant="cheDo === 'danh-sach' ? 'accent' : 'standard'" :icon="List" @click="cheDo = 'danh-sach'">
          {{ t('donTu.lich.cheDo.danhSach') }}
        </WinButton>
        <WinButton size="sm" :variant="cheDo === 'gantt' ? 'accent' : 'standard'" :icon="CalendarRange" @click="cheDo = 'gantt'">
          {{ t('donTu.lich.cheDo.gantt') }}
        </WinButton>
      </div>
    </div>

    <WinInfoBar v-if="lich.error.value" severity="error" :message="chuanHoaLoi(lich.error.value).message" />
    <WinSkeleton v-else-if="lich.loading.value && !lich.hang.value.length" class="h-72 w-full" />
    <template v-else-if="cheDo === 'gantt'">
      <p class="text-xs text-fg-muted">{{ t('donTu.lich.huongDanKeo') }}</p>
      <GanttLichNghi
        :hang="lich.hang.value" :ngay="ngay" :ngay-le="lich.ngayLe.value" :tong-theo-ngay="lich.tongTheoNgay.value" :hom-nay="homNay"
        :dang-cho="dangCho" @chon-don="donChon = $event" @doi-don="(d, nv, k) => moDoiThoiGian(d, nv, k)" @chon-o="chonO"
      />
      <p v-if="!lich.hang.value.some((h) => h.don.length)" class="text-sm text-fg-muted">{{ t('donTu.lich.rong') }}</p>
    </template>
    <WinEmptyState v-else-if="!lich.hang.value.some((h) => h.don.length)" :icon="CalendarRange" :title="t('donTu.lich.rong')" />
    <DanhSachLichNghi v-else :hang="lich.hang.value" @chon-don="donChon = $event" @doi-thoi-gian="(d, nv) => moDoiThoiGian(d, nv)" />

    <WinCursorPager
      v-if="lich.tongSo.value > KICH_THUOC_TRANG_LICH" :trang="lich.trang.value" :kich-thuoc="KICH_THUOC_TRANG_LICH"
      :so-dong="lich.hang.value.length" :tong-so="lich.tongSo.value" :co-trang-sau="lich.coTrangSau.value" :loading="lich.loading.value"
      :don-vi="t('donTu.lich.donVi')" @trang-sau="lich.trangSau" @trang-truoc="lich.trangTruoc"
    />

    <DrawerDon :don-id="donChon" @dong="donChon = null" />
    <HopThoaiDoiThoiGian
      v-if="doi" :key="`${doi.don.id}-${doi.khoang?.tuNgay}-${doi.khoang?.denNgay}`" v-model:open="moDoi" :don="doi.don"
      :khoang-de-xuat="doi.khoang" :nhan-vien-id="doi.nhanVienId" :xu-ly-loi="xuLyLoi" @da-xu-ly="lich.refetch()"
    />
  </div>
</template>
