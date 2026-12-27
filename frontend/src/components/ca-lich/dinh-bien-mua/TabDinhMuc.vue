<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import {
  WinButton, WinCard, WinComboBox, WinDatePicker, WinEmptyState, WinInfoBar, WinNumberBox, WinSkeleton, WinTextArea,
} from '@/components/ui'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import KhoiHieuChinh from '@/components/ca-lich/dinh-bien-mua/KhoiHieuChinh.vue'
import { useBoPhanCaLich, useDanhSachCa } from '@/composables/useCaLich'
import { useDinhMucNangSuat, useGhiDinhBienMua } from '@/composables/useDinhBienMua'
import { useQuyen } from '@/composables/useQuyen'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import {
  CHI_SO_DAN, formTuDinhMuc, kiemTraDinhMuc, sangInputDinhMuc, tongTyLe, type FormDinhMuc, type TruongDinhMuc,
} from '@/utils/dinhBienMua'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Định mức năng suất" (API-DB-05, BR-MUA-04): một năng suất / bộ phận + tỉ lệ & sàn từng ca xoay; kèm báo cáo hiệu chỉnh. */
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { coQuyen } = useQuyen()
const quanLy = computed(() => coQuyen('CA.QUAN_LY'))
const { luaChon, macDinh } = useBoPhanCaLich('CA.XEM')
const boPhanId = ref<number | null>(null)
watch([macDinh, luaChon], () => {
  if (boPhanId.value === null) boPhanId.value = macDinh.value ?? luaChon.value[0]?.value ?? null
}, { immediate: true })

const { danhSach: dsCa, loading: taiCa } = useDanhSachCa(boPhanId, false, true)
const caXoay = computed(() => dsCa.value.filter((c) => !c.laCaNghi && !c.laCaHanhChinh
  && (c.boPhanId == null || c.boPhanId === boPhanId.value)))
const { dinhMuc, loading, error } = useDinhMucNangSuat(boPhanId)
const ghi = useGhiDinhBienMua()

const form = ref<FormDinhMuc | null>(null)
const goc = ref('')
const loiTruong = ref<LoiTruong<TruongDinhMuc>>({})
function datLai(): void {
  form.value = formTuDinhMuc(dinhMuc.value, caXoay.value.map((c) => c.id), sangLocalDate(new Date()))
  goc.value = JSON.stringify(form.value)
  loiTruong.value = {}
}
watch([dinhMuc, caXoay], datLai, { immediate: true })
const daDoi = computed(() => form.value !== null && JSON.stringify(form.value) !== goc.value)

const luaChonChiSo = computed<LuaChon<string>[]>(() => CHI_SO_DAN.map((c) => ({ value: c, label: t(`dinhBienMua.dinhMuc.chiSo.${c}`) })))
const chiSo = computed({
  get: () => form.value?.chiSoDan ?? 'PHONG_BAN',
  set: (v: string | null) => { if (form.value && v) form.value.chiSoDan = v as FormDinhMuc['chiSoDan'] },
})
const ten = (k: string) => t(`dinhBienMua.dinhMuc.${k}`)
const loi = (k: TruongDinhMuc) => {
  const x = loiTruong.value[k]
  return x ? t(`thongBao.${x.ma}` as never, x.thamSo ?? {}) : undefined
}
const caTheoId = computed(() => new Map(caXoay.value.map((c) => [c.id, c])))
const tong = computed(() => (form.value ? tongTyLe(form.value) : 0))

async function luu(): Promise<void> {
  const f = form.value
  if (!f || boPhanId.value === null) return
  loiTruong.value = kiemTraDinhMuc(f, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    await ghi.luuDinhMucAsync(sangInputDinhMuc(f, boPhanId.value))
    thongBao.thanhCong(t('dinhBienMua.dinhMuc.daLuu'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

function dungTrungVi(v: number): void {
  if (form.value) form.value.nangSuat = String(v)
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div class="flex flex-wrap items-end gap-3">
      <WinComboBox v-model="boPhanId" :options="luaChon" :label="t('caLich.boPhan.nhan')" class="w-72" />
      <p class="max-w-2xl text-sm text-fg-muted">{{ t('dinhBienMua.dinhMuc.tomTat') }}</p>
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinEmptyState v-if="boPhanId === null" :title="t('caLich.dinhBien.chonBoPhan')" />
    <WinSkeleton v-else-if="(loading || taiCa) && !form?.ca.length" :lines="4" />
    <WinEmptyState v-else-if="!caXoay.length" :title="t('dinhBienMua.dinhMuc.khongCoCa')" />
    <template v-else-if="form">
      <WinInfoBar v-if="!dinhMuc" severity="info" :message="t('dinhBienMua.dinhMuc.chuaCo')" />
      <WinCard>
        <div class="grid gap-4 sm:grid-cols-3">
          <WinComboBox v-model="chiSo" :options="luaChonChiSo" :label="ten('chiSoDan')" :disabled="!quanLy" />
          <WinNumberBox
            v-model="form.nangSuat" :label="ten('nangSuat')" :error="loi('nangSuat')" :decimals="2" :min="0" :max="9999"
            :readonly="!quanLy" required
          />
          <WinDatePicker v-model="form.hieuLucTu" :label="ten('hieuLucTu')" :error="loi('hieuLucTu')" :disabled="!quanLy" required />
          <WinTextArea v-model="form.ghiChu" :label="ten('ghiChu')" :rows="2" :readonly="!quanLy" class="sm:col-span-3" />
        </div>
      </WinCard>
      <WinCard padding="none" class="overflow-x-auto">
        <table class="w-full text-sm">
          <caption class="sr-only">{{ t('dinhBienMua.tab.dinhMuc') }}</caption>
          <thead>
            <tr class="border-b border-stroke bg-subtle text-left text-xs font-semibold text-fg-muted">
              <th scope="col" class="px-4 py-2">{{ ten('ca') }}</th>
              <th scope="col" class="w-44 px-4 py-2 text-right">{{ ten('tyLe') }}</th>
              <th scope="col" class="w-44 px-4 py-2 text-right">{{ ten('san') }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="o in form.ca" :key="o.caId" class="border-b border-stroke last:border-b-0">
              <th scope="row" class="px-4 py-2 text-left font-normal">
                <span class="inline-flex items-center gap-2">
                  <ChipCa :ma="caTheoId.get(o.caId)?.ma" :mau="caTheoId.get(o.caId)?.mauHienThi" />{{ caTheoId.get(o.caId)?.ten }}
                </span>
              </th>
              <td class="px-4 py-1.5">
                <WinNumberBox
                  v-model="o.tyLe" :aria-label="`${caTheoId.get(o.caId)?.ma} – ${ten('tyLe')}`" :decimals="2" :min="0" :max="100"
                  suffix="%" :readonly="!quanLy" class="ml-auto w-32"
                />
              </td>
              <td class="px-4 py-1.5">
                <WinNumberBox
                  v-model="o.san" :aria-label="`${caTheoId.get(o.caId)?.ma} – ${ten('san')}`" :min="0" :max="999" spin
                  :readonly="!quanLy" class="ml-auto w-28"
                />
              </td>
            </tr>
          </tbody>
          <tfoot>
            <tr class="bg-subtle text-sm">
              <td class="px-4 py-2" :class="loi('tongTyLe') || loi('ca') ? 'text-danger-fg' : 'text-fg-muted'" colspan="3">
                {{ t('dinhBienMua.dinhMuc.tong', { tong: `${dinhDangSo(tong)} %` }) }}
                <span v-if="loi('tongTyLe') || loi('ca')"> – {{ loi('tongTyLe') ?? loi('ca') }}</span>
              </td>
            </tr>
          </tfoot>
        </table>
      </WinCard>
      <div v-if="quanLy" class="flex justify-end gap-2">
        <WinButton :disabled="!daDoi || ghi.dangLuu.value" @click="datLai">{{ ten('boQua') }}</WinButton>
        <WinButton variant="accent" :disabled="!daDoi" :loading="ghi.dangLuu.value" @click="luu">{{ ten('luu') }}</WinButton>
      </div>
      <KhoiHieuChinh :bo-phan-id="boPhanId" :ca="caXoay" :co-dinh-muc="!!dinhMuc" :sua-duoc="quanLy" @dung-trung-vi="dungTrungVi" />
    </template>
  </div>
</template>
