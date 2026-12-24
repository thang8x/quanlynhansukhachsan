<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { FileSignature } from 'lucide-vue-next'
import { WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import BadgeTrangThaiHopDong from '@/components/hop-dong/BadgeTrangThaiHopDong.vue'
import TheThongTinHopDong from '@/components/hop-dong/TheThongTinHopDong.vue'
import ThoiHanHopDong from '@/components/hop-dong/ThoiHanHopDong.vue'
import { useHopDongCuaToi } from '@/composables/useHopDong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * "Hợp đồng của tôi" (FR-CN-01, 05 §3.5): HĐ đang áp dụng hiển thị đầy đủ, các HĐ trước dạng danh sách gọn.
 * Backend chỉ trả HĐ từ "chờ ký" trở đi của chính NV; lương luôn hiện (NV xem lương của mình).
 */
const { t } = useI18n()
const { danhSach, loading, error } = useHopDongCuaToi()
const hienHanh = computed(() => danhSach.value.find((h) => h.trangThai === 'HIEU_LUC') ?? danhSach.value[0] ?? null)
const truocDo = computed(() => danhSach.value.filter((h) => h.id !== hienHanh.value?.id))
</script>

<template>
  <div class="flex flex-col gap-4">
    <p class="text-sm text-fg-muted">{{ t('hopDong.cuaToi.moTa') }}</p>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="loading && !danhSach.length" class="h-64 w-full" />
    <WinEmptyState v-else-if="!hienHanh" :icon="FileSignature" :title="t('hopDong.cuaToi.rong')" :description="t('hopDong.cuaToi.rongMoTa')" />
    <template v-else>
      <header class="flex flex-wrap items-center gap-2">
        <h2 class="text-lg font-semibold text-fg">{{ t('hopDong.cuaToi.hienHanh') }}</h2>
        <span class="font-mono text-fg-muted">{{ hienHanh.soHopDong }}</span>
        <BadgeTrangThaiHopDong :trang-thai="hienHanh.trangThai" />
      </header>
      <TheThongTinHopDong :hop-dong="hienHanh" an-lien-ket />

      <section v-if="truocDo.length" class="win-layer flex flex-col gap-3 p-4">
        <h2 class="text-base font-semibold text-fg">{{ t('hopDong.cuaToi.truocDo') }}</h2>
        <ul class="flex flex-col divide-y divide-stroke">
          <li v-for="h in truocDo" :key="h.id" class="flex flex-wrap items-center gap-x-4 gap-y-1 py-2 text-sm">
            <span class="w-32 font-mono">{{ h.soHopDong }}</span>
            <span class="w-44">{{ t(`hopDong.loai.${h.loai}`) }}</span>
            <ThoiHanHopDong :hop-dong="h" class="flex-1" />
            <BadgeTrangThaiHopDong :trang-thai="h.trangThai" />
          </li>
        </ul>
      </section>
    </template>
  </div>
</template>
