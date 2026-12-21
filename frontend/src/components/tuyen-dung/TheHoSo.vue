<script setup lang="ts">
import { GripVertical } from 'lucide-vue-next'
import HanhTrinhUngVien from './HanhTrinhUngVien.vue'
import MenuChuyenSang from './MenuChuyenSang.vue'
import type { HoSoTomTatFieldsFragment, TrangThaiHoSoTuyenDung } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'

/** Thẻ hồ sơ trên kanban: mã, họ tên (mở chi tiết), nguồn, ngày nộp, dải hành trình gọn, menu chuyển bước. */
const props = defineProps<{ hoSo: HoSoTomTatFieldsFragment; keoDuoc: boolean }>()
const emit = defineEmits<{ chuyen: [hoSo: HoSoTomTatFieldsFragment, dich: TrangThaiHoSoTuyenDung] }>()
</script>

<template>
  <article
    class="group flex flex-col gap-2 rounded-lg border border-stroke bg-card p-3 shadow-card transition-colors duration-150 hover:bg-card-hover"
    :class="props.keoDuoc ? 'cursor-grab active:cursor-grabbing' : ''"
  >
    <header class="flex items-start gap-1.5">
      <GripVertical v-if="props.keoDuoc" :size="14" :stroke-width="1.75" class="mt-0.5 shrink-0 text-fg-subtle max-md:hidden" aria-hidden="true" />
      <div class="min-w-0 flex-1">
        <RouterLink
          :to="{ name: 'nhan-su.tuyen-dung.ho-so', params: { id: props.hoSo.id } }"
          class="block truncate font-semibold text-fg hover:text-accent hover:underline"
        >
          {{ props.hoSo.hoTen }}
        </RouterLink>
        <p class="font-mono text-xs text-fg-muted">{{ props.hoSo.maHoSo }}</p>
      </div>
      <MenuChuyenSang :dich="props.hoSo.chuyenSangDuoc" @chon="emit('chuyen', props.hoSo, $event)" />
    </header>
    <p class="flex flex-wrap items-center gap-x-2 text-xs text-fg-muted">
      <span>{{ props.hoSo.nguonUngTuyen.ten }}</span>
      <span class="tabular-nums">{{ dinhDangNgay(props.hoSo.ngayNop) }}</span>
    </p>
    <p v-if="props.hoSo.lyDoKhongTuyen" class="text-xs text-danger-fg">{{ props.hoSo.lyDoKhongTuyen.ten }}</p>
    <HanhTrinhUngVien :trang-thai="props.hoSo.trangThai" />
  </article>
</template>
