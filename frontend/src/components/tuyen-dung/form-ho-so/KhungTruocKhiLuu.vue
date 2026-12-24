<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { Save } from 'lucide-vue-next'
import { WinButton, WinCheckbox } from '@/components/ui'
import CanhBaoTrung from '../CanhBaoTrung.vue'
import GheTuyenDung from '../GheTuyenDung.vue'
import type { FormHoSo } from '@/utils/formHoSoTuyenDung'

/** Phiếu đang chọn (tóm tắt cho khung bên phải). */
export interface PhieuTomTat { soPhieu: string; soLuong: number; soDaTiepNhan: number; chucDanh: { ten: string }; boPhan: { ten: string } }

/**
 * Khung "trước khi lưu" (cột phải, dính khi cuộn): vị trí ứng tuyển, kiểm tra trùng trực tiếp (BR-22), đồng ý xử lý dữ liệu
 * (BR-21 – điều kiện để lưu nên đặt sát nút lưu) và hành động. Mobile: nút thành thanh dính đáy.
 */
const props = defineProps<{ phieu: PhieuTomTat | null; hoSoId: number | null; loiDongY?: string; dangLuu: boolean; laSua: boolean }>()
const form = defineModel<FormHoSo>('form', { required: true })
const emit = defineEmits<{ huy: [] }>()
const { t } = useI18n()
</script>

<template>
  <aside class="flex flex-col gap-4 lg:sticky lg:top-4">
    <section class="win-layer flex flex-col gap-2 p-4" :aria-label="t('tuyenDung.hoSo.form.viTri')">
      <h2 class="text-sm font-semibold text-fg-muted">{{ t('tuyenDung.hoSo.form.viTri') }}</h2>
      <template v-if="props.phieu">
        <p class="text-lg font-semibold leading-snug text-fg">{{ props.phieu.chucDanh.ten }}</p>
        <p class="text-sm text-fg-muted">{{ props.phieu.boPhan.ten }}</p>
        <div class="flex items-center justify-between gap-2 pt-1">
          <span class="font-mono text-xs text-fg-muted">{{ props.phieu.soPhieu }}</span>
          <GheTuyenDung :so-luong="props.phieu.soLuong" :so-da-tiep-nhan="props.phieu.soDaTiepNhan" />
        </div>
      </template>
      <p v-else class="text-sm text-fg-muted">{{ t('tuyenDung.hoSo.form.chuaChonPhieu') }}</p>
    </section>

    <section class="win-layer flex flex-col gap-2 p-4" :aria-label="t('tuyenDung.hoSo.trung.kiemTra')">
      <h2 class="text-sm font-semibold text-fg-muted">{{ t('tuyenDung.hoSo.trung.kiemTra') }}</h2>
      <CanhBaoTrung :so-dien-thoai="form.soDienThoai" :email="form.email" :so-c-c-c-d="form.soCCCD" :bo-qua-ho-so-id="props.hoSoId" luon-hien />
    </section>

    <section
      class="win-layer flex flex-col gap-3 p-4 max-lg:sticky max-lg:bottom-0 max-lg:z-10 max-lg:rounded-b-none max-lg:shadow-flyout"
    >
      <div class="flex flex-col gap-1">
        <WinCheckbox v-model="form.dongYXuLyDuLieu" :label="t('tuyenDung.hoSo.truong.dongYXuLyDuLieu')" :disabled="props.laSua" />
        <p v-if="props.loiDongY" class="text-xs text-danger-fg" role="alert">{{ props.loiDongY }}</p>
      </div>
      <div class="flex gap-2">
        <WinButton variant="accent" type="submit" form="form-ho-so-trang" :icon="Save" :loading="props.dangLuu" class="flex-1">
          {{ t('tuyenDung.hoSo.form.luu') }}
        </WinButton>
        <WinButton :disabled="props.dangLuu" @click="emit('huy')">{{ t('chung.huy') }}</WinButton>
      </div>
    </section>
  </aside>
</template>
