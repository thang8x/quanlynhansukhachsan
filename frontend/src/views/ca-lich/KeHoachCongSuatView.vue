<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
import { WinButton, WinCard, WinInfoBar, WinSkeleton } from '@/components/ui'
import BangKeHoachThang from '@/components/ca-lich/dinh-bien-mua/BangKeHoachThang.vue'
import BieuDoCongSuat from '@/components/ca-lich/dinh-bien-mua/BieuDoCongSuat.vue'
import KhoiImportKeHoach from '@/components/ca-lich/dinh-bien-mua/KhoiImportKeHoach.vue'
import { useGhiDinhBienMua, useKeHoachCongSuat, useMuaKinhDoanh } from '@/composables/useDinhBienMua'
import { useQuyen } from '@/composables/useQuyen'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { bangTuKeHoach, chuoiBieuDo, dongThayDoi, ngayTrongThang, oKeHoachSai, type BangNhapKeHoach } from '@/utils/dinhBienMua'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang "Kế hoạch công suất" (API-DB-03/04, BR-MUA-03): biểu đồ phòng bán KH ↔ TT, lưới tháng nhập trực tiếp (một loại mỗi lần),
 * import Excel. Xem `CA.XEM`; ghi chỉ `CA.QUAN_LY` toàn KS (Q-M5-42 – BE kiểm).
 */
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { phamVi } = useQuyen()
const suaDuoc = computed(() => phamVi('CA.QUAN_LY') === 'TOAN_KHACH_SAN')
const homNay = new Date()
const nam = ref(homNay.getFullYear())
const thang = ref(homNay.getMonth() + 1)
const ngays = computed(() => ngayTrongThang(nam.value, thang.value))
const { danhSach, loading, error } = useKeHoachCongSuat(() => ngays.value[0]!, () => ngays.value[ngays.value.length - 1]!)
const { danhSach: dsMua } = useMuaKinhDoanh()
const ghi = useGhiDinhBienMua()
const laThucTe = ref(false)

const goc = computed(() => bangTuKeHoach(danhSach.value))
const nhap = ref<BangNhapKeHoach>({})
watch(goc, (g) => { nhap.value = JSON.parse(JSON.stringify(g)) as BangNhapKeHoach }, { immediate: true })
const thayDoi = computed(() => dongThayDoi(nhap.value, goc.value))
const coSai = computed(() => Object.values(nhap.value).some(oKeHoachSai))
const diem = computed(() => chuoiBieuDo(ngays.value, danhSach.value))

function doiThang(buoc: number): void {
  const m = thang.value + buoc
  nam.value += Math.floor((m - 1) / 12)
  thang.value = ((m - 1) % 12 + 12) % 12 + 1
}
async function luu(): Promise<void> {
  if (!thayDoi.value.length || coSai.value) return
  try {
    const n = await ghi.luuKeHoachAsync(thayDoi.value)
    thongBao.thanhCong(t('dinhBienMua.keHoach.daLuu', { n }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('dinhBienMua.keHoach.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('dinhBienMua.keHoach.moTa') }}</p>
    </header>
    <div class="flex flex-wrap items-center gap-2">
      <WinButton variant="subtle" icon-only :icon="ChevronLeft" :aria-label="t('lich.boLoc.thangTruoc')" @click="doiThang(-1)" />
      <span class="min-w-32 text-center text-base font-semibold tabular-nums text-fg">
        {{ t('dinhBienMua.keHoach.thang') }} {{ thang }}/{{ nam }}
      </span>
      <WinButton variant="subtle" icon-only :icon="ChevronRight" :aria-label="t('lich.boLoc.thangSau')" @click="doiThang(1)" />
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinCard>
      <WinSkeleton v-if="loading && !danhSach.length" :lines="5" />
      <p v-else-if="!danhSach.length" class="py-6 text-center text-sm text-fg-muted">{{ t('dinhBienMua.keHoach.chuaCo') }}</p>
      <BieuDoCongSuat v-else :diem="diem" />
    </WinCard>
    <div class="flex flex-wrap items-center gap-2">
      <div class="inline-flex rounded-md border border-stroke p-0.5" role="group">
        <WinButton :variant="laThucTe ? 'subtle' : 'accent'" size="sm" :aria-pressed="!laThucTe" @click="laThucTe = false">
          {{ t('dinhBienMua.keHoach.keHoach') }}
        </WinButton>
        <WinButton :variant="laThucTe ? 'accent' : 'subtle'" size="sm" :aria-pressed="laThucTe" @click="laThucTe = true">
          {{ t('dinhBienMua.keHoach.thucTe') }}
        </WinButton>
      </div>
      <div v-if="suaDuoc" class="ml-auto flex gap-2">
        <WinButton :disabled="!thayDoi.length || ghi.dangLuu.value" @click="nhap = JSON.parse(JSON.stringify(goc))">
          {{ t('dinhBienMua.keHoach.boQua') }}
        </WinButton>
        <WinButton variant="accent" :disabled="!thayDoi.length || coSai" :loading="ghi.dangLuu.value" @click="luu">
          {{ t('dinhBienMua.keHoach.luu') }}
        </WinButton>
      </div>
    </div>
    <BangKeHoachThang v-model="nhap" :ngays="ngays" :la-thuc-te="laThucTe" :mua="dsMua" :sua-duoc="suaDuoc" />
    <KhoiImportKeHoach v-if="suaDuoc" />
  </div>
</template>
