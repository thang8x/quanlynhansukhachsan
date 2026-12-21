<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinInfoBar, WinModal, WinTextArea } from '@/components/ui'
import { useMucDanhMuc } from '@/composables/useDanhMuc'
import { useQuyTrinhTuyenDung } from '@/composables/useQuyTrinhTuyenDung'
import type { KetQuaPhongVan, PhongVanFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Ghi kết quả phỏng vấn (FR-TD-07, FR-TD-17): điểm 1–5 cho từng tiêu chí đang hoạt động; tiêu chí đã chấm trước khi
 * bị ngừng vẫn hiện để giữ điểm cũ. Chỉ người phỏng vấn được phân công lưu được (backend kiểm).
 */
const props = defineProps<{ phongVan: PhongVanFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { dangLuu, chamDiemAsync } = useQuyTrinhTuyenDung()
const { danhSach: tieuChiTatCa } = useMucDanhMuc('TIEU_CHI_PHONG_VAN', false)

const diem = ref<Record<number, number>>({})
const ketQua = ref<KetQuaPhongVan | null>(null)
const nhanXet = ref('')
const loi = ref('')

const tieuChi = computed(() => {
  const daCham = new Set(props.phongVan?.danhGia.map((d) => d.tieuChiId) ?? [])
  return tieuChiTatCa.value.filter((c) => c.dangHoatDong || daCham.has(c.id))
})
const diemTb = computed(() => {
  const ds = Object.values(diem.value)
  return ds.length ? (ds.reduce((a, b) => a + b, 0) / ds.length).toFixed(2) : '–'
})

watch(open, (mo) => {
  if (!mo || !props.phongVan) return
  diem.value = Object.fromEntries(props.phongVan.danhGia.map((d) => [d.tieuChiId, d.diem]))
  ketQua.value = props.phongVan.ketQua ?? null
  nhanXet.value = props.phongVan.nhanXet ?? ''
  loi.value = ''
})

async function luu(): Promise<void> {
  if (!props.phongVan) return
  const danhGia = Object.entries(diem.value).map(([id, d]) => ({ tieuChiId: Number(id), diem: d }))
  if (danhGia.length === 0 || !ketQua.value) {
    loi.value = t('thongBao.E0010', { truong: danhGia.length === 0 ? t('tuyenDung.phongVan.chamDiem') : t('tuyenDung.phongVan.truong.ketQua') })
    return
  }
  try {
    await chamDiemAsync({ phongVanId: props.phongVan.id, ketQua: ketQua.value, danhGia, nhanXet: nhanXet.value.trim() || null })
    thongBao.thanhCong(t('thongBao.N5013'))
    open.value = false
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinModal v-model:open="open" size="md" :persistent="dangLuu">
    <template #header>
      <div>
        <h2 class="text-xl font-semibold text-fg">{{ t('tuyenDung.phongVan.chamDiem') }}</h2>
        <p v-if="props.phongVan" class="text-sm text-fg-muted">{{ t('tuyenDung.phongVan.vong', { so: props.phongVan.vong }) }}</p>
      </div>
    </template>
    <div class="flex flex-col gap-4">
      <p class="text-sm text-fg-muted">{{ t('tuyenDung.phongVan.chamDiemMoTa') }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <fieldset v-for="c in tieuChi" :key="c.id" class="flex flex-wrap items-center justify-between gap-2">
        <legend class="sr-only">{{ c.ten }}</legend>
        <span class="text-sm text-fg" :class="c.dangHoatDong ? '' : 'italic text-fg-muted'" aria-hidden="true">{{ c.ten }}</span>
        <div class="inline-flex gap-1" role="radiogroup" :aria-label="c.ten">
          <button
            v-for="d in 5" :key="d" type="button" role="radio" :aria-checked="diem[c.id] === d"
            :aria-label="`${d} – ${t(`tuyenDung.phongVan.diem.${d}`)}`" :title="t(`tuyenDung.phongVan.diem.${d}`)"
            class="h-8 w-9 rounded border text-sm tabular-nums transition-colors duration-150"
            :class="(diem[c.id] ?? 0) >= d ? 'border-accent bg-accent text-fg-on-accent' : 'border-stroke-strong/40 bg-control text-fg-muted hover:bg-control-hover'"
            @click="diem[c.id] = d"
          >
            {{ d }}
          </button>
        </div>
      </fieldset>
      <div class="flex flex-wrap items-center justify-between gap-3 border-t border-stroke pt-3">
        <div class="inline-flex gap-1" role="radiogroup" :aria-label="t('tuyenDung.phongVan.truong.ketQua')">
          <button
            v-for="k in (['DAT', 'CAN_NHAC', 'KHONG_DAT'] as const)" :key="k" type="button" role="radio" :aria-checked="ketQua === k"
            class="rounded border px-3 py-1 text-sm transition-colors duration-150"
            :class="ketQua === k ? (k === 'KHONG_DAT' ? 'border-danger-fg bg-danger-bg text-danger-fg' : k === 'DAT' ? 'border-success-fg bg-success-bg text-success-fg' : 'border-warning-fg bg-warning-bg text-warning-fg') : 'border-stroke-strong/40 bg-control text-fg-muted'"
            @click="ketQua = k"
          >
            {{ t(`tuyenDung.enum.ketQua.${k}`) }}
          </button>
        </div>
        <span class="text-sm text-fg-muted">{{ t('tuyenDung.phongVan.diemTb') }} <span class="text-lg font-semibold tabular-nums text-fg">{{ diemTb }}</span></span>
      </div>
      <WinTextArea v-model="nhanXet" :label="t('tuyenDung.phongVan.truong.nhanXet')" :rows="3" :maxlength="2000" />
    </div>
    <template #footer>
      <WinButton variant="accent" :loading="dangLuu" @click="luu">{{ t('chung.luu') }}</WinButton>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
    </template>
  </WinModal>
</template>
