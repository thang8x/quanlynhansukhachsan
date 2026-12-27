<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCard, WinComboBox, WinEmptyState, WinInfoBar, WinNumberBox, WinSkeleton } from '@/components/ui'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import KhoiDeXuatDinhBien from '@/components/ca-lich/dinh-bien-mua/KhoiDeXuatDinhBien.vue'
import { useMuaKinhDoanh } from '@/composables/useDinhBienMua'
import { useBoPhanCaLich, useDanhSachCa, useDinhBien, useGhiCaLich } from '@/composables/useCaLich'
import { useQuyen } from '@/composables/useQuyen'
import type { LoaiNgay } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Định biên" (FR-DB-01, module-5/05 §3.4): ma trận ca làm × loại ngày của một bộ phận; ô trống = không đặt.
 * "Lưu" gửi toàn bộ ma trận (`luuDinhBien` thay toàn bộ) của mùa đang chọn (0 = mặc định – BR-MUA-02).
 * Khối đề xuất (5F.1) tính từ kế hoạch công suất × định mức.
 */
const LOAI: readonly LoaiNgay[] = ['NGAY_THUONG', 'CUOI_TUAN', 'NGAY_LE']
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
const caLam = computed(() => dsCa.value.filter((c) => !c.laCaNghi && (c.boPhanId == null || c.boPhanId === boPhanId.value)))
const { danhSach: dsMua } = useMuaKinhDoanh()
const muaChon = ref(0)
const muaId = computed(() => (muaChon.value ? muaChon.value : null))
const luaChonMua = computed(() => [{ value: 0, label: t('dinhBienMua.dinhBien.macDinh') },
  ...dsMua.value.map((m) => ({ value: m.id, label: m.ten, moTa: m.ma }))])
const { danhSach, loading, error } = useDinhBien(boPhanId, muaId)
const ghi = useGhiCaLich()

const khoa = (caId: number, loai: LoaiNgay) => `${caId}-${loai}`
const banGoc = computed(() => Object.fromEntries(danhSach.value.map((d) => [khoa(d.ca.id, d.loaiNgay), String(d.soNguoiToiThieu)])))
const banNhap = ref<Record<string, string>>({})
watch(banGoc, (g) => { banNhap.value = { ...g } }, { immediate: true })
const daDoi = computed(() => JSON.stringify(banNhap.value) !== JSON.stringify(banGoc.value))
const sai = computed(() => Object.values(banNhap.value).some((v) => v.trim() !== '' && !/^\d{1,3}$/.test(v.trim())))

async function luu(): Promise<void> {
  if (boPhanId.value === null || sai.value) return
  const dong = caLam.value.flatMap((c) => LOAI.flatMap((loai) => {
    const v = (banNhap.value[khoa(c.id, loai)] ?? '').trim()
    return v === '' ? [] : [{ caId: c.id, loaiNgay: loai, soNguoiToiThieu: Number(v) }]
  }))
  try {
    await ghi.luuDinhBienAsync(boPhanId.value, dong, muaId.value)
    thongBao.thanhCong(t('thongBao.N8007'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div class="flex flex-wrap items-end gap-3">
      <WinComboBox v-model="boPhanId" :options="luaChon" :label="t('caLich.boPhan.nhan')" class="w-72" />
      <WinComboBox v-model="muaChon" :options="luaChonMua" :label="t('dinhBienMua.dinhBien.mua')" class="w-64" />
      <p class="max-w-xl text-sm text-fg-muted">{{ t('caLich.dinhBien.tomTat') }}</p>
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinEmptyState v-if="boPhanId === null" :title="t('caLich.dinhBien.chonBoPhan')" />
    <WinSkeleton v-else-if="(loading || taiCa) && !caLam.length" :lines="4" />
    <WinEmptyState v-else-if="!caLam.length" :title="t('caLich.dinhBien.khongCoCa')" />
    <WinCard v-else padding="none" class="overflow-x-auto">
      <table class="w-full text-sm">
        <caption class="sr-only">{{ t('caLich.tab.dinhBien') }}</caption>
        <thead>
          <tr class="border-b border-stroke bg-subtle text-left text-xs font-semibold text-fg-muted">
            <th scope="col" class="px-4 py-2">{{ t('caLich.dinhBien.ca') }}</th>
            <th v-for="l in LOAI" :key="l" scope="col" class="w-44 px-4 py-2 text-right">{{ t(`caLich.dinhBien.loaiNgay.${l}`) }}</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="c in caLam" :key="c.id" class="border-b border-stroke last:border-b-0">
            <th scope="row" class="px-4 py-2 text-left font-normal">
              <span class="inline-flex items-center gap-2"><ChipCa :ma="c.ma" :mau="c.mauHienThi" />{{ c.ten }}</span>
            </th>
            <td v-for="l in LOAI" :key="l" class="px-4 py-1.5">
              <WinNumberBox
                v-model="banNhap[khoa(c.id, l)]" :aria-label="`${c.ma} – ${t(`caLich.dinhBien.loaiNgay.${l}`)}`"
                :min="0" :max="999" spin :readonly="!quanLy" class="ml-auto w-28"
              />
            </td>
          </tr>
        </tbody>
      </table>
    </WinCard>
    <div v-if="quanLy && caLam.length" class="flex justify-end gap-2">
      <WinButton :disabled="!daDoi || ghi.dangLuu.value" @click="banNhap = { ...banGoc }">{{ t('caLich.dinhBien.boQua') }}</WinButton>
      <WinButton variant="accent" :disabled="!daDoi || sai" :loading="ghi.dangLuu.value" @click="luu">
        {{ t('caLich.dinhBien.luu') }}
      </WinButton>
    </div>
    <KhoiDeXuatDinhBien v-if="quanLy && boPhanId !== null" :bo-phan-id="boPhanId" :mua-kinh-doanh-id="muaId" />
  </div>
</template>
