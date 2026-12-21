<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { CalendarCheck, MapPin, Video } from 'lucide-vue-next'
import { WinBadge, WinDatePicker, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import DialogChamDiem from './DialogChamDiem.vue'
import { useLichPhongVanCuaToi } from '@/composables/useHoSoTuyenDung'
import type { PhongVanFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Lịch phỏng vấn của tôi (F2E.3) – nhóm theo ngày; ghi kết quả ngay tại đây. */
const { t, locale } = useI18n()
const tuNgay = ref(sangLocalDate(new Date()))
const { danhSach, loading, error } = useLichPhongVanCuaToi(tuNgay)

const homNay = sangLocalDate(new Date())
const ngayCua = (iso: string) => sangLocalDate(new Date(iso))
const gio = (iso: string) => new Intl.DateTimeFormat(locale.value, { hour: '2-digit', minute: '2-digit' }).format(new Date(iso))
const theoNgay = computed(() => {
  const nhom = new Map<string, typeof danhSach.value>()
  for (const p of danhSach.value) nhom.set(ngayCua(p.thoiGian), [...(nhom.get(ngayCua(p.thoiGian)) ?? []), p])
  return [...nhom.entries()]
})

const cham = ref<PhongVanFieldsFragment | null>(null)
const moCham = computed({ get: () => cham.value !== null, set: (v) => { if (!v) cham.value = null } })
</script>

<template>
  <div class="flex flex-col gap-4">
    <div class="flex items-end gap-2">
      <WinDatePicker v-model="tuNgay" :label="t('tuyenDung.phongVan.cuaToi.tuNgay')" class="w-48" />
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-if="loading && danhSach.length === 0" class="h-24 w-full" />
    <WinEmptyState v-else-if="danhSach.length === 0" :icon="CalendarCheck" :title="t('tuyenDung.phongVan.cuaToi.rong')" />
    <section v-for="[ngay, ds] in theoNgay" :key="ngay" class="flex flex-col gap-2">
      <h3 class="text-sm font-semibold text-fg">
        {{ ngay === homNay ? t('tuyenDung.phongVan.cuaToi.homNay') : dinhDangNgay(ngay) }}
      </h3>
      <ul class="flex flex-col gap-2">
        <li v-for="p in ds" :key="p.id" class="win-layer flex flex-wrap items-center gap-4 px-4 py-3">
          <span class="w-14 text-lg font-semibold tabular-nums text-fg">{{ gio(p.thoiGian) }}</span>
          <div class="min-w-0 flex-1">
            <RouterLink :to="{ name: 'nhan-su.tuyen-dung.ho-so', params: { id: p.hoSo.id } }" class="font-semibold text-fg hover:text-accent hover:underline">
              {{ p.hoSo.hoTen }}
            </RouterLink>
            <p class="text-sm text-fg-muted">
              {{ p.hoSo.phieuNhuCau.chucDanh.ten }} – {{ t('tuyenDung.phongVan.vong', { so: p.vong }) }}
            </p>
            <p v-if="p.diaDiem" class="mt-0.5 inline-flex items-center gap-1 text-xs text-fg-muted">
              <component :is="p.hinhThuc === 'TRUC_TUYEN' ? Video : MapPin" :size="13" :stroke-width="1.75" aria-hidden="true" />{{ p.diaDiem }}
            </p>
          </div>
          <WinBadge :variant="p.trangThai === 'DA_HOAN_THANH' ? 'success' : 'accent'">{{ t(`tuyenDung.enum.trangThaiPhongVan.${p.trangThai}`) }}</WinBadge>
          <button
            v-if="p.trangThai === 'DA_LEN_LICH' || p.trangThai === 'DA_HOAN_THANH'" type="button"
            class="rounded px-3 py-1 text-sm text-accent hover:bg-subtle-hover" @click="cham = p"
          >
            {{ t('tuyenDung.phongVan.chamDiem') }}
          </button>
        </li>
      </ul>
    </section>
  </div>
  <DialogChamDiem v-model:open="moCham" :phong-van="cham" />
</template>
