<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Languages } from 'lucide-vue-next'
import { WinButton } from '@/components/ui'
import { DANH_SACH_NGON_NGU, doiNgonNgu, type NgonNgu } from '@/i18n'

/** Nút đổi ngôn ngữ vòng Việt → Anh → Pháp (lưu localStorage). Màn hình cũ chuyển i18n dần (NK-12). */
const { t, locale } = useI18n()
const hienTai = computed(() => locale.value as NgonNgu)
const nhan = computed(() => `${t('chung.ngonNgu')}: ${t(`chung.tenNgonNgu.${hienTai.value}`)}`)

function doi(): void {
  const i = DANH_SACH_NGON_NGU.indexOf(hienTai.value)
  doiNgonNgu(DANH_SACH_NGON_NGU[(i + 1) % DANH_SACH_NGON_NGU.length] ?? 'vi')
}
</script>

<template>
  <WinButton variant="subtle" :icon="Languages" :aria-label="nhan" :title="nhan" @click="doi">
    <span class="text-xs font-semibold uppercase">{{ hienTai }}</span>
  </WinButton>
</template>
