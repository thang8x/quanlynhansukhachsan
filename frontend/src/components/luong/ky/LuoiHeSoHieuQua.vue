<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { RotateCcw, Save } from 'lucide-vue-next'
import { WinBadge, WinButton, WinComboBox, WinEmptyState, WinInfoBar, WinNumberBox, WinSkeleton, WinTextBox } from '@/components/ui'
import { useGhiBienDongLuong, useHeSoHieuQua } from '@/composables/useBienDongLuong'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { HeSoHieuQuaInput } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { dinhDangSo, dinhDangTien } from '@/utils/dinhDang'
import { docHeSo, tachCotDan } from '@/utils/formLuong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Lưới hệ số lương hiệu quả tháng (FR-BD-06, module-6/05 §3.5): mặc định 1,0; ô đã sửa tô nhấn;
 * dán một cột từ Excel vào ô hệ số điền xuống các dòng dưới; lưu theo lô ≤ 500 dòng.
 */
const LO_TOI_DA = 500
const props = defineProps<{ kyLuongId: number; choPhepNhap: boolean }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiBienDongLuong()
const boPhanId = ref<number | null>(null)
const hs = useHeSoHieuQua(() => props.kyLuongId, boPhanId)
const cay = useCayBoPhan()
const boPhanOptions = computed(() => luaChonBoPhan(cay.danhSach.value))

interface Sua { heSo: string; ghiChu: string }
const sua = ref<Record<number, Sua>>({})
const dong = computed(() => hs.danhSach.value)
watch(() => props.kyLuongId, () => { sua.value = {} })

const goc = (id: number) => dong.value.find((x) => x.nhanVienId === id)
const heSoGoc = (id: number) => dinhDangSo(goc(id)?.heSo ?? 1)
const giaTri = (id: number): Sua => sua.value[id] ?? { heSo: heSoGoc(id), ghiChu: goc(id)?.ghiChu ?? '' }
function dat(id: number, truong: keyof Sua, v: string): void {
  sua.value = { ...sua.value, [id]: { ...giaTri(id), [truong]: v } }
}
const daDoi = (id: number) => {
  const s = sua.value[id]
  const g = goc(id)
  return !!s && !!g && (docHeSo(s.heSo) !== g.heSo || s.ghiChu.trim() !== (g.ghiChu ?? ''))
}
const loiO = (id: number) => (sua.value[id] && docHeSo(sua.value[id].heSo) === null ? t('thongBao.E9016') : undefined)
const doiThay = computed(() => dong.value.filter((x) => daDoi(x.nhanVienId)))
const coLoi = computed(() => dong.value.some((x) => loiO(x.nhanVienId)))

/** Dán nhiều dòng: điền từ dòng `viTri` xuống; một giá trị thì để ô tự xử lý. */
function dan(e: ClipboardEvent, viTri: number): void {
  const ds = tachCotDan(e.clipboardData?.getData('text') ?? '')
  if (ds.length <= 1) return
  e.preventDefault()
  ds.forEach((v, i) => {
    const x = dong.value[viTri + i]
    if (x) dat(x.nhanVienId, 'heSo', v)
  })
}

async function luu(): Promise<void> {
  const ds: HeSoHieuQuaInput[] = doiThay.value.map((x) => {
    const s = giaTri(x.nhanVienId)
    return { nhanVienId: x.nhanVienId, heSo: docHeSo(s.heSo) ?? 1, ghiChu: s.ghiChu.trim() || null }
  })
  let soDong = 0
  try {
    for (let i = 0; i < ds.length; i += LO_TOI_DA) soDong += await ghi.luuHeSoAsync(props.kyLuongId, ds.slice(i, i + LO_TOI_DA))
    sua.value = {}
    thongBao.thanhCong(t('thongBao.N9017', { soDong }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <section class="flex flex-col gap-3">
    <div class="flex flex-wrap items-end gap-3">
      <div class="flex max-w-2xl flex-col gap-0.5">
        <h2 class="text-base font-semibold text-fg">{{ t('luong.heSo.tieuDe') }}</h2>
        <p class="text-sm text-fg-muted">{{ t('luong.heSo.moTa') }}</p>
      </div>
      <WinComboBox v-model="boPhanId" :options="boPhanOptions" :placeholder="t('luong.bienDong.tatCaBoPhan')" clearable class="ml-auto w-56" />
    </div>
    <WinInfoBar v-if="hs.error.value" severity="error" :message="chuanHoaLoi(hs.error.value).message" />
    <WinSkeleton v-if="hs.loading.value && !dong.length" shape="text" :lines="6" />
    <WinEmptyState v-else-if="!dong.length" :title="t('luong.heSo.rong')" :description="t('luong.heSo.rongMoTa')" compact />
    <div v-else class="max-h-[60vh] overflow-auto rounded-lg border border-stroke bg-card">
      <table class="w-full text-sm">
        <caption class="sr-only">{{ t('luong.heSo.tieuDe') }}</caption>
        <thead class="sticky top-0 z-10 bg-card text-left text-xs text-fg-muted shadow-[0_1px_0_var(--win-stroke)]">
          <tr>
            <th scope="col" class="w-28 px-3 py-2 font-medium">{{ t('luong.heSo.cot.maNhanVien') }}</th>
            <th scope="col" class="px-3 py-2 font-medium">{{ t('luong.heSo.cot.hoTen') }}</th>
            <th scope="col" class="w-44 px-3 py-2 font-medium">{{ t('luong.heSo.cot.boPhan') }}</th>
            <th scope="col" class="w-40 px-3 py-2 text-right font-medium">{{ t('luong.heSo.cot.luongHieuQua') }}</th>
            <th scope="col" class="w-36 px-3 py-2 font-medium">{{ t('luong.heSo.cot.heSo') }}</th>
            <th scope="col" class="w-56 px-3 py-2 font-medium">{{ t('luong.heSo.cot.ghiChu') }}</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(x, i) in dong" :key="x.nhanVienId" class="border-t border-stroke align-top" :class="daDoi(x.nhanVienId) ? 'bg-accent-soft/40' : ''">
            <td class="px-3 py-2 font-mono text-xs">{{ x.maNhanVien }}</td>
            <td class="px-3 py-2">
              {{ x.hoTen }}
              <WinBadge v-if="x.laMacDinh && !daDoi(x.nhanVienId)" size="sm" class="ml-1">{{ t('luong.heSo.macDinh') }}</WinBadge>
            </td>
            <td class="px-3 py-2 text-fg-muted">{{ x.tenBoPhan ?? t('chung.khongCo') }}</td>
            <td class="px-3 py-2 text-right tabular-nums">{{ dinhDangTien(x.luongHieuQua) }}</td>
            <td class="px-3 py-1" @paste="dan($event, i)">
              <WinNumberBox
                :model-value="giaTri(x.nhanVienId).heSo" :decimals="2" :min="0" :max="2" :step="0.05" :disabled="!choPhepNhap"
                :error="loiO(x.nhanVienId)" :aria-label="`${t('luong.heSo.cot.heSo')} ${x.hoTen}`"
                @update:model-value="dat(x.nhanVienId, 'heSo', $event)"
              />
            </td>
            <td class="px-3 py-1">
              <WinTextBox
                :model-value="giaTri(x.nhanVienId).ghiChu" :maxlength="500" :disabled="!choPhepNhap"
                :aria-label="`${t('luong.heSo.cot.ghiChu')} ${x.hoTen}`" @update:model-value="dat(x.nhanVienId, 'ghiChu', $event)"
              />
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    <div v-if="choPhepNhap && dong.length" class="flex justify-end gap-2">
      <WinButton :icon="RotateCcw" :disabled="!doiThay.length || ghi.dangLuu.value" @click="sua = {}">{{ t('luong.heSo.huy') }}</WinButton>
      <WinButton variant="accent" :icon="Save" :disabled="!doiThay.length || coLoi" :loading="ghi.dangLuu.value" @click="luu">
        {{ t('luong.heSo.luu', { n: doiThay.length }) }}
      </WinButton>
    </div>
  </section>
</template>
