<script setup lang="ts">
import { watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { WinToastHost } from '@/components/ui'
import { useXacThucStore } from '@/stores/useXacThucStore'

const xacThuc = useXacThucStore()
const route = useRoute()
const router = useRouter()

// Phiên kết thúc ở bất kỳ đâu (hết hạn, đăng xuất ở tab khác, bấm Đăng xuất) ⇒ về trang đăng nhập.
watch(
  () => xacThuc.daDangNhap,
  (dangNhap, truocDo) => {
    if (!truocDo || dangNhap || route.meta.congKhai) return
    const query = xacThuc.lyDoKetThuc === 'het-han' ? { quayLai: route.fullPath } : {}
    void router.replace({ name: 'dang-nhap', query })
  },
)
</script>

<template>
  <RouterView />
  <WinToastHost />
</template>
