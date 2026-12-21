<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Timer } from 'lucide-vue-next'
import { WinCard, WinDatePicker, WinEmptyState, WinInfoBar } from '@/components/ui'
import BieuDoThanh, { type MauBieuDo, type TuyChonBieuDo } from './BieuDoThanh.vue'
import GheTuyenDung from './GheTuyenDung.vue'
import { useBaoCaoTuyenDung } from '@/composables/useTuyenDung'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Báo cáo tuyển dụng (F2E.5 – FR-TD-16). Thời gian tuyển là một con số ⇒ ô số liệu, không vẽ biểu đồ.
 * Phễu: một chuỗi (accent), "Không tuyển" xám; theo nguồn: 2 chuỗi cùng thang (hồ sơ / tiếp nhận) – màu đã kiểm bằng validator.
 */
const { t } = useI18n()
const homNay = new Date()
const tuNgay = ref(sangLocalDate(new Date(homNay.getFullYear(), homNay.getMonth() - 2, 1)))
const denNgay = ref(sangLocalDate(homNay))
const { baoCao, error } = useBaoCaoTuyenDung(tuNgay, denNgay)

const BUOC = ['MOI', 'SANG_LOC', 'PHONG_VAN', 'DE_NGHI', 'NHAN_VIEC', 'KHONG_TUYEN'] as const
const pheu = computed(() => {
  const p = baoCao.value?.pheu
  if (!p) return []
  const so = [p.soMoi, p.soSangLoc, p.soPhongVan, p.soDeNghi, p.soNhanViec, p.soKhongTuyen]
  return BUOC.map((b, i) => ({ ten: t(`tuyenDung.enum.trangThaiHoSo.${b}`), so: so[i]!, laDung: b === 'KHONG_TUYEN' }))
})
const coDuLieu = computed(() => pheu.value.some((x) => x.so > 0))
const nguon = computed(() => baoCao.value?.theoNguon ?? [])

const truc = (m: MauBieuDo) => ({
  xAxis: { type: 'value' as const, minInterval: 1, splitLine: { lineStyle: { color: m.luoi } }, axisLabel: { color: m.chuPhu } },
  tooltip: { trigger: 'axis' as const, axisPointer: { type: 'shadow' as const }, backgroundColor: m.nen, borderColor: m.luoi, textStyle: { color: m.chu } },
})

const tuyChonPheu = computed(() => (m: MauBieuDo): TuyChonBieuDo => ({
  ...truc(m),
  grid: { left: 8, right: 40, top: 8, bottom: 8, containLabel: true },
  yAxis: { type: 'category', inverse: true, data: pheu.value.map((x) => x.ten), axisTick: { show: false }, axisLine: { show: false }, axisLabel: { color: m.chu } },
  series: [{
    type: 'bar', name: t('tuyenDung.baoCao.soHoSo'), barWidth: 14, itemStyle: { borderRadius: [0, 4, 4, 0] },
    data: pheu.value.map((x) => ({ value: x.so, itemStyle: { color: x.laDung ? m.nhat : m.chuoi1 } })),
    label: { show: true, position: 'right', color: m.chu, fontFamily: 'inherit' },
  }],
}))

const tuyChonNguon = computed(() => (m: MauBieuDo): TuyChonBieuDo => ({
  ...truc(m),
  grid: { left: 8, right: 40, top: 36, bottom: 8, containLabel: true },
  legend: { top: 0, left: 0, icon: 'roundRect', itemWidth: 12, itemHeight: 8, textStyle: { color: m.chu } },
  yAxis: { type: 'category', inverse: true, data: nguon.value.map((x) => x.nguonUngTuyen.ten), axisTick: { show: false }, axisLine: { show: false }, axisLabel: { color: m.chu } },
  series: [
    { type: 'bar', name: t('tuyenDung.baoCao.soHoSo'), barWidth: 10, barGap: '20%', itemStyle: { color: m.chuoi1, borderRadius: [0, 4, 4, 0] }, data: nguon.value.map((x) => x.soHoSo), label: { show: true, position: 'right', color: m.chuPhu } },
    { type: 'bar', name: t('tuyenDung.baoCao.soTiepNhan'), barWidth: 10, itemStyle: { color: m.chuoi2, borderRadius: [0, 4, 4, 0] }, data: nguon.value.map((x) => x.soTiepNhan), label: { show: true, position: 'right', color: m.chuPhu } },
  ],
}))
const tyLe = (a: number, b: number) => (b === 0 ? '–' : `${Math.round((a / b) * 100)}%`)
</script>

<template>
  <div class="flex flex-col gap-4">
    <div class="flex flex-wrap items-end gap-3">
      <WinDatePicker v-model="tuNgay" :label="t('chung.tuNgay')" :max="denNgay" class="w-44" />
      <WinDatePicker v-model="denNgay" :label="t('chung.denNgay')" :min="tuNgay" class="w-44" />
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />

    <div class="grid gap-4 lg:grid-cols-[1fr_1.4fr]">
      <WinCard :title="t('tuyenDung.baoCao.thoiGian')" :icon="Timer">
        <p v-if="baoCao?.thoiGianTuyenTrungBinhNgay != null" class="text-5xl font-semibold tabular-nums text-fg">
          {{ t('tuyenDung.baoCao.ngay', { so: baoCao.thoiGianTuyenTrungBinhNgay }) }}
        </p>
        <p v-else class="text-sm text-fg-muted">{{ t('tuyenDung.baoCao.chuaCo') }}</p>
        <p class="mt-2 text-xs text-fg-muted">{{ t('tuyenDung.baoCao.thoiGianMoTa') }}</p>
      </WinCard>
      <WinCard :title="t('tuyenDung.baoCao.pheu')" :subtitle="t('tuyenDung.baoCao.pheuMoTa')">
        <WinEmptyState v-if="!coDuLieu" compact :title="t('tuyenDung.baoCao.rong')" />
        <template v-else>
          <BieuDoThanh :tuy-chon="tuyChonPheu" :chieu-cao="220" :mo-ta="t('tuyenDung.baoCao.pheu')" />
          <details class="mt-2 text-sm">
            <summary class="cursor-pointer text-accent">{{ t('tuyenDung.baoCao.xemBang') }}</summary>
            <table class="mt-2 w-full text-left"><tbody>
              <tr v-for="b in pheu" :key="b.ten" class="border-t border-stroke"><th class="py-1 font-normal text-fg-muted">{{ b.ten }}</th><td class="text-right tabular-nums">{{ b.so }}</td></tr>
            </tbody></table>
          </details>
        </template>
      </WinCard>
    </div>

    <WinCard :title="t('tuyenDung.baoCao.nguon')">
      <WinEmptyState v-if="nguon.length === 0" compact :title="t('tuyenDung.baoCao.rong')" />
      <div v-else class="grid gap-4 lg:grid-cols-[1.4fr_1fr]">
        <BieuDoThanh :tuy-chon="tuyChonNguon" :chieu-cao="Math.max(160, 44 + nguon.length * 40)" :mo-ta="t('tuyenDung.baoCao.nguon')" />
        <table class="w-full self-start text-left text-sm">
          <thead><tr class="text-xs text-fg-muted"><th class="py-1 font-normal">{{ t('tuyenDung.hoSo.cot.nguon') }}</th><th class="text-right font-normal">{{ t('tuyenDung.baoCao.soHoSo') }}</th><th class="text-right font-normal">{{ t('tuyenDung.baoCao.soTiepNhan') }}</th><th class="text-right font-normal">{{ t('tuyenDung.baoCao.tyLe') }}</th></tr></thead>
          <tbody>
            <tr v-for="n in nguon" :key="n.nguonUngTuyenId" class="border-t border-stroke">
              <td class="py-1.5 text-fg">{{ n.nguonUngTuyen.ten }}</td><td class="text-right tabular-nums">{{ n.soHoSo }}</td>
              <td class="text-right tabular-nums">{{ n.soTiepNhan }}</td><td class="text-right tabular-nums text-fg-muted">{{ tyLe(n.soTiepNhan, n.soHoSo) }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </WinCard>

    <WinCard :title="t('tuyenDung.baoCao.dangTuyen')">
      <WinEmptyState v-if="!baoCao?.phieuDangTuyen.length" compact :title="t('tuyenDung.baoCao.rong')" />
      <ul v-else class="flex flex-col divide-y divide-stroke">
        <li v-for="p in baoCao.phieuDangTuyen" :key="p.phieuNhuCauTuyenDungId" class="flex flex-wrap items-center gap-x-4 gap-y-1 py-2.5">
          <RouterLink :to="{ name: 'nhan-su.tuyen-dung.phieu', params: { id: p.phieuNhuCauTuyenDungId } }" class="min-w-0 flex-1 hover:underline">
            <span class="font-semibold text-fg">{{ p.tenChucDanh }}</span> <span class="text-sm text-fg-muted">{{ p.tenBoPhan }}</span>
            <span class="block font-mono text-xs text-fg-muted">{{ p.soPhieu }}</span>
          </RouterLink>
          <GheTuyenDung :so-luong="p.soLuong" :so-da-tiep-nhan="p.soDaTiepNhan" />
          <span class="w-28 text-right text-sm tabular-nums text-fg-muted">{{ dinhDangNgay(p.ngayCanCo) }}</span>
        </li>
      </ul>
    </WinCard>
  </div>
</template>
