<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { Building2, ChevronLeft, ChevronRight, Send, Sparkles, WandSparkles } from 'lucide-vue-next'
import {
  WinBadge, WinButton, WinComboBox, WinDialog, WinEmptyState, WinInfoBar, WinModal, WinSkeleton, WinTextArea, WinTextBox,
} from '@/components/ui'
import BangGanCa from '@/components/ca-lich/luoi/BangGanCa.vue'
import HopThoaiCongBoLich from '@/components/ca-lich/luoi/HopThoaiCongBoLich.vue'
import HopThoaiPhanCaTuDong from '@/components/ca-lich/luoi/HopThoaiPhanCaTuDong.vue'
import HopThoaiSinhLich from '@/components/ca-lich/luoi/HopThoaiSinhLich.vue'
import LuoiLich, { type OCanGan } from '@/components/ca-lich/luoi/LuoiLich.vue'
import type { NhomLaoDong } from '@/graphql/generated/graphql'
import { useBoPhanCaLich, useDanhSachCa, useKip } from '@/composables/useCaLich'
import { useGiaTriTre } from '@/composables/useGiaTriTre'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useGhiLich, useLuoiLich } from '@/composables/useLichLamViec'
import { useQuyen } from '@/composables/useQuyen'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'
import { caChoNhom, danhSachNgay, ganBanNhap, khoangThang, khoaO, sangInput, thangKe, type BanNhap } from '@/utils/luoiLich'

/**
 * Lưới lịch phân ca (F5B.1 – module-5/05 §3.5): bộ phận × tháng, sửa tại chỗ qua bản nháp phía FE rồi lưu theo lô
 * (`phanCaNhanVien`, kết quả từng ô), sinh theo mẫu, công bố, lịch hành chính (HR). Tháng giữ trong `?thang=`.
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const { phamVi } = useQuyen()
const laHr = computed(() => phamVi('LICH.QUAN_LY') === 'TOAN_KHACH_SAN')

const homNay = new Date()
const thangMacDinh = `${homNay.getFullYear()}-${String(homNay.getMonth() + 1).padStart(2, '0')}`
const thang = computed({
  get: () => (typeof route.query.thang === 'string' && /^\d{4}-\d{2}$/.test(route.query.thang) ? route.query.thang : thangMacDinh),
  set: (v: string) => { void router.replace({ query: { ...route.query, thang: v } }) },
})
const khoang = computed(() => khoangThang(thang.value))
const ngay = computed(() => danhSachNgay(khoang.value.tu, khoang.value.den))

const { luaChon: dsBoPhan, macDinh } = useBoPhanCaLich('LICH.XEM')
const boPhanId = ref<number | null>(null)
watch([macDinh, dsBoPhan], () => { if (boPhanId.value === null) boPhanId.value = macDinh.value ?? dsBoPhan.value[0]?.value ?? null }, { immediate: true })
const kipId = ref<number | null>(null)
const timKiem = ref('')
const timKiemTre = useGiaTriTre(timKiem)
const { danhSach: dsKip } = useKip(boPhanId, true)
const luaChonKip = computed(() => dsKip.value.map((k) => ({ value: k.id, label: `${k.ma} – ${k.ten}` })))
const { danhSach: dsCaTat } = useDanhSachCa(boPhanId, false, true)
const dsCa = computed(() => dsCaTat.value.filter((c) => c.boPhanId == null || c.boPhanId === boPhanId.value))

const { luoi, loading, error } = useLuoiLich(() => ({
  boPhanId: boPhanId.value, tuNgay: khoang.value.tu, denNgay: khoang.value.den, kipId: kipId.value, timKiem: timKiemTre.value,
}))
const coTheSua = computed(() => !!luoi.value?.coTheSua)
const ghi = useGhiLich()

const banNhap = ref<BanNhap>({})
const soDoi = computed(() => Object.keys(banNhap.value).length)
watch([boPhanId, thang], () => { banNhap.value = {} })
const { moRoiTrang, roiTrang } = useHoiKhiRoiTrang(() => soDoi.value > 0)
const luoiRef = ref<InstanceType<typeof LuoiLich> | null>(null)
const soOChon = ref(1)
const nhomChon = ref<NhomLaoDong[]>([])
const caGan = computed(() => caChoNhom(dsCa.value, nhomChon.value))
function khiChon(so: number, nhom: NhomLaoDong[]): void {
  soOChon.value = so
  nhomChon.value = nhom
}

function ganO(o: OCanGan[], caId: number | null): void {
  banNhap.value = ganBanNhap(banNhap.value, o, caId)
}

const moLyDo = ref(false)
const lyDo = ref('')
async function luu(lyDoGui: string | null = null): Promise<void> {
  try {
    const kq = await ghi.phanCaAsync(sangInput(banNhap.value), lyDoGui)
    const conLai: Record<string, number | null> = {}
    for (const k of kq.filter((x) => !x.thanhCong)) conLai[khoaO(k.nhanVienId, k.ngay)] = banNhap.value[khoaO(k.nhanVienId, k.ngay)] ?? null
    banNhap.value = conLai
    const loi = kq.filter((x) => !x.thanhCong)
    if (loi.some((x) => x.loi === 'E7026') && lyDoGui === null) { moLyDo.value = true; return }
    if (loi.length) thongBao.canhBao(t('thongBao.N8009', { n: kq.length - loi.length, m: loi.length }), t(`thongBao.${loi[0]!.loi}` as never))
    else thongBao.thanhCong(t('thongBao.N8009', { n: kq.length, m: 0 }))
    moLyDo.value = false
    lyDo.value = ''
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

const moSinh = ref(false)
const moTuDong = ref(false)
const moCongBo = ref(false)
const moSinhHc = ref(false)
async function sinhHc(): Promise<void> {
  try {
    const n = await ghi.sinhHanhChinhAsync(khoang.value.tu, khoang.value.den, boPhanId.value)
    thongBao.thanhCong(t('thongBao.N8008', { n }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    moSinhHc.value = false
  }
}
const nhanThang = computed(() => {
  const [y, m] = thang.value.split('-')
  return `${m}/${y}`
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex flex-wrap items-end gap-3">
      <div class="mr-auto flex max-w-3xl flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">{{ t('lich.tieuDe') }}</h1>
        <p class="text-sm text-fg-muted">{{ t('lich.moTa') }}</p>
      </div>
      <WinButton v-if="laHr" :icon="Building2" @click="moSinhHc = true">{{ t('lich.nut.sinhHc') }}</WinButton>
      <WinButton v-if="coTheSua" :icon="Sparkles" :disabled="!dsKip.length" @click="moSinh = true">{{ t('lich.nut.sinh') }}</WinButton>
      <WinButton v-if="coTheSua" :icon="WandSparkles" @click="moTuDong = true">{{ t('lich.tuDong.nut') }}</WinButton>
      <WinButton v-if="coTheSua" variant="accent" :icon="Send" :disabled="!luoi?.soNhap || soDoi > 0" @click="moCongBo = true">
        {{ t('lich.nut.congBo') }}
      </WinButton>
    </header>

    <div class="flex flex-wrap items-end gap-3">
      <WinComboBox v-model="boPhanId" :options="dsBoPhan" :label="t('lich.boLoc.boPhan')" class="w-64" />
      <div class="flex items-center gap-1">
        <WinButton variant="subtle" icon-only :icon="ChevronLeft" :aria-label="t('lich.boLoc.thangTruoc')" @click="thang = thangKe(thang, -1)" />
        <span class="w-20 text-center font-semibold tabular-nums text-fg">{{ nhanThang }}</span>
        <WinButton variant="subtle" icon-only :icon="ChevronRight" :aria-label="t('lich.boLoc.thangSau')" @click="thang = thangKe(thang, 1)" />
      </div>
      <WinComboBox v-model="kipId" :options="luaChonKip" :placeholder="t('lich.boLoc.tatCaKip')" :aria-label="t('lich.boLoc.kip')" clearable class="w-48" />
      <WinTextBox v-model="timKiem" :placeholder="t('lich.boLoc.timKiem')" :aria-label="t('lich.boLoc.timKiem')" class="w-56" />
      <div v-if="luoi" class="ml-auto flex flex-wrap gap-2">
        <WinBadge :variant="luoi.soChan ? 'danger' : 'neutral'">{{ t('lich.tomTat.chan', { n: luoi.soChan }) }}</WinBadge>
        <WinBadge :variant="luoi.soCanhBao ? 'warning' : 'neutral'">{{ t('lich.tomTat.canhBao', { n: luoi.soCanhBao }) }}</WinBadge>
        <WinBadge variant="info">{{ t('lich.tomTat.nhap', { n: luoi.soNhap }) }}</WinBadge>
      </div>
    </div>

    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinEmptyState v-if="boPhanId === null" :title="t('lich.chonBoPhan')" />
    <WinSkeleton v-else-if="loading && !luoi" :lines="8" />
    <template v-else-if="luoi">
      <WinInfoBar v-if="!coTheSua" severity="info" :message="t('lich.chiDoc')" />
      <BangGanCa v-else :ca="caGan" :so-o="soOChon" :tat="ghi.dangLuu.value" @gan="luoiRef?.gan($event)" />
      <WinEmptyState v-if="!luoi.hang.length" :title="t('lich.rong')" />
      <LuoiLich
        v-else ref="luoiRef" :luoi="luoi" :ngay="ngay" :ca="dsCaTat" :ban-nhap="banNhap" :co-the-sua="coTheSua"
        @gan="ganO" @chon="khiChon"
      />
    </template>

    <div
      v-if="soDoi > 0" class="sticky bottom-3 z-40 ml-auto flex items-center gap-3 rounded-lg border border-stroke bg-acrylic px-4 py-2
        shadow-[0_8px_32px_rgba(0,0,0,0.14)] backdrop-blur-xl" role="status"
    >
      <span class="text-sm font-semibold text-fg">{{ t('lich.banNhap', { n: soDoi }) }}</span>
      <WinButton :disabled="ghi.dangLuu.value" @click="banNhap = {}">{{ t('lich.nut.bo') }}</WinButton>
      <WinButton variant="accent" :loading="ghi.dangLuu.value" @click="luu()">{{ t('lich.nut.luu') }}</WinButton>
    </div>

    <HopThoaiSinhLich v-if="boPhanId" v-model:open="moSinh" :bo-phan-id="boPhanId" :tu-ngay="khoang.tu" :den-ngay="khoang.den" :kip="dsKip" />
    <HopThoaiPhanCaTuDong
      v-if="boPhanId" v-model:open="moTuDong" :bo-phan-id="boPhanId" :tu-ngay="khoang.tu" :den-ngay="khoang.den"
      :nhan-vien="luoi?.hang ?? []" :ca="dsCa"
    />
    <HopThoaiCongBoLich v-if="boPhanId" v-model:open="moCongBo" :bo-phan-id="boPhanId" :tu-ngay="khoang.tu" :den-ngay="khoang.den" />
    <WinDialog
      v-model:open="moSinhHc" :title="t('lich.sinhHc.tieuDe')" :message="t('lich.sinhHc.moTa')" :confirm-text="t('lich.sinhHc.xacNhan')"
      :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="sinhHc"
    />
    <WinModal v-model:open="moLyDo" :title="t('lich.lyDo.tieuDe')" size="sm">
      <p class="mb-3 text-sm text-fg-muted">{{ t('lich.lyDo.moTa') }}</p>
      <WinTextArea v-model="lyDo" :label="t('lich.lyDo.nhan')" :maxlength="500" required />
      <template #footer>
        <WinButton @click="moLyDo = false">{{ t('chung.huy') }}</WinButton>
        <WinButton variant="accent" :disabled="!lyDo.trim()" :loading="ghi.dangLuu.value" @click="luu(lyDo.trim())">{{ t('lich.nut.luu') }}</WinButton>
      </template>
    </WinModal>
    <WinDialog
      v-model:open="moRoiTrang" :title="t('lich.tieuDe')" :message="t('thongBao.Q8004', { n: soDoi })" tone="danger"
      :confirm-text="t('lich.nut.bo')" :cancel-text="t('chung.huy')" @confirm="roiTrang"
    />
  </div>
</template>
