<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { Lock } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinNumberBox } from '@/components/ui'
import { useGhiCauHinhLuong } from '@/composables/useCauHinhLuong'
import { useHienThiLuong } from '@/composables/useHienThiLuong'
import type { ThamSoLuongFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { kiemTraGiaTriThamSo, laNgayDauThang, sangGiaTriThamSo } from '@/utils/formLuong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Drawer "Thêm giá trị mới" của một tham số lương (FR-CH-03): control theo `kieu`, ngày hiệu lực là ngày 01
 * (sau kỳ khóa gần nhất – E9006 do backend kiểm). `coTheSua` = false ⇒ chỉ xem lịch sử.
 */
const props = defineProps<{ thamSo: ThamSoLuongFieldsFragment | null; coTheSua: boolean }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiCauHinhLuong()
const { tenThamSo, giaTriThamSo } = useHienThiLuong()

const giaTri = ref('')
const chonGiaTri = ref<string | null>(null)
const ngay = ref('')
const loiGiaTri = ref<string>()
const loiNgay = ref<string>()
const loiChung = ref('')
watch(open, (v) => {
  if (!v || !props.thamSo) return
  const ht = props.thamSo.giaTriHienHanh ?? ''
  giaTri.value = ht
  chonGiaTri.value = ht || null
  ngay.value = ''
  loiGiaTri.value = loiNgay.value = undefined
  loiChung.value = ''
}, { immediate: true })

const kieu = computed(() => props.thamSo?.kieu ?? '')
const laChon = computed(() => kieu.value === 'BOOL' || kieu.value === 'LUA_CHON')
const options = computed<LuaChon<string>[]>(() => (kieu.value === 'BOOL' ? ['true', 'false'] : (props.thamSo?.luaChon ?? []))
  .map((v) => ({ value: v, label: giaTriThamSo(kieu.value, v) })))
const hauTo = computed(() => (kieu.value === 'TIEN' ? t('chung.donVi.tien') : kieu.value === 'PHAN_TRAM' ? '%' : undefined))
const soLe = computed(() => (kieu.value === 'SO' || kieu.value === 'PHAN_TRAM' ? 2 : 0))
const khoang = computed(() => {
  const x = props.thamSo
  if (!x || x.giaTriToiThieu == null || x.giaTriToiDa == null) return undefined
  return t('luong.cauHinh.thamSo.khoang', { min: giaTriThamSo(kieu.value, String(x.giaTriToiThieu)), max: giaTriThamSo(kieu.value, String(x.giaTriToiDa)) })
})
const lichSu = computed(() => [...(props.thamSo?.lichSu ?? [])].sort((a, b) => b.ngayHieuLuc.localeCompare(a.ngayHieuLuc)))

async function luu(): Promise<void> {
  const x = props.thamSo
  if (!x) return
  const gt = laChon.value ? (chonGiaTri.value ?? '') : giaTri.value
  loiChung.value = ''
  loiGiaTri.value = kiemTraGiaTriThamSo(x.kieu, gt, x.giaTriToiThieu ?? null, x.giaTriToiDa ?? null) ? undefined : t('thongBao.E9008')
  loiNgay.value = !ngay.value ? t('thongBao.E0010', { truong: t('luong.cauHinh.thamSo.ngayHieuLuc') })
    : laNgayDauThang(ngay.value) ? undefined : t('thongBao.E9005')
  if (loiGiaTri.value || loiNgay.value) return
  try {
    await ghi.luuThamSoAsync(x.ma, sangGiaTriThamSo(x.kieu, gt), ngay.value)
    thongBao.thanhCong(t('thongBao.N9012', { ten: tenThamSo(x.ma, x.ten) }))
    open.value = false
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.maThongBao === 'E9006' || l.maThongBao === 'E9005') loiNgay.value = l.message
    else if (l.maThongBao === 'E9008') loiGiaTri.value = l.message
    else loiChung.value = l.message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" :title="thamSo ? tenThamSo(thamSo.ma, thamSo.ten) : ''" :subtitle="thamSo?.ma" :persistent="ghi.dangLuu.value">
    <div v-if="thamSo" class="flex flex-col gap-6">
      <form v-if="coTheSua" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
        <h3 class="text-sm font-semibold text-fg">{{ t('luong.cauHinh.thamSo.themGiaTri') }}</h3>
        <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
        <WinComboBox
          v-if="laChon" v-model="chonGiaTri" :options="options" :label="t('luong.cauHinh.thamSo.giaTriMoi')" :error="loiGiaTri" required
        />
        <WinNumberBox
          v-else v-model="giaTri" :label="t('luong.cauHinh.thamSo.giaTriMoi')" :error="loiGiaTri" :hint="khoang"
          :decimals="soLe" :suffix="hauTo" required
        />
        <WinDatePicker
          v-model="ngay" :label="t('luong.cauHinh.thamSo.ngayHieuLuc')" :hint="t('luong.cauHinh.thamSo.goiY')" :error="loiNgay" required
        />
      </form>
      <section class="flex flex-col gap-2">
        <h3 class="text-sm font-semibold text-fg">{{ t('luong.cauHinh.thamSo.lichSu') }}</h3>
        <ul class="divide-y divide-stroke rounded-lg border border-stroke">
          <li v-for="ls in lichSu" :key="ls.id" class="flex items-center gap-3 px-3 py-2 text-sm">
            <span class="w-28 tabular-nums text-fg-muted">{{ dinhDangNgay(ls.ngayHieuLuc) }}</span>
            <span class="font-medium tabular-nums">{{ giaTriThamSo(thamSo.kieu, ls.giaTri) }}</span>
            <span v-if="ls.daSuDung" class="ml-auto inline-flex items-center gap-1 text-xs text-fg-muted">
              <Lock class="size-3.5" :stroke-width="1.75" aria-hidden="true" />{{ t('luong.cauHinh.thamSo.daDung') }}
            </span>
          </li>
        </ul>
      </section>
    </div>
    <template v-if="coTheSua" #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="ghi.dangLuu.value" @click="luu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
