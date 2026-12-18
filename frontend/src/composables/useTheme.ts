import { ref, watch } from 'vue'

export type ThemeMode = 'light' | 'dark' | 'system'

const KHOA_LUU = 'hotelhr.giao-dien'
const media = window.matchMedia('(prefers-color-scheme: dark)')

function docCheDoDaLuu(): ThemeMode {
  const giaTri = localStorage.getItem(KHOA_LUU)
  return giaTri === 'light' || giaTri === 'dark' ? giaTri : 'system'
}

const mode = ref<ThemeMode>(docCheDoDaLuu())
const isDark = ref(false)

function apDung(): void {
  isDark.value = mode.value === 'dark' || (mode.value === 'system' && media.matches)
  document.documentElement.classList.toggle('dark', isDark.value)
}

watch(mode, (giaTri) => {
  if (giaTri === 'system') localStorage.removeItem(KHOA_LUU)
  else localStorage.setItem(KHOA_LUU, giaTri)
  apDung()
})
media.addEventListener('change', apDung)

/** Chế độ Sáng/Tối/Theo hệ thống – trạng thái dùng chung toàn ứng dụng. */
export function useTheme() {
  return { mode, isDark, apply: apDung }
}
