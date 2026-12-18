import { computed, ref } from 'vue'

/** `day-du` 260px · `thu-gon` thanh icon 48px · `drawer` ẩn, mở dạng overlay. */
export type CheDoSidebar = 'day-du' | 'thu-gon' | 'drawer'

const KHOA_THU_GON = 'hotelhr.sidebarThuGon'
const mqRong = window.matchMedia('(min-width: 1280px)')
const mqVua = window.matchMedia('(min-width: 768px)')

function docThuGon(): boolean {
  try {
    return localStorage.getItem(KHOA_THU_GON) === '1'
  } catch {
    return false
  }
}

const laManRong = ref(mqRong.matches)
const laManVua = ref(mqVua.matches)
const nguoiDungThuGon = ref(docThuGon())
/** Panel đầy đủ đang mở dạng overlay (màn vừa/hẹp). */
const moOverlay = ref(false)

mqRong.addEventListener('change', (e) => {
  laManRong.value = e.matches
  moOverlay.value = false
})
mqVua.addEventListener('change', (e) => {
  laManVua.value = e.matches
  moOverlay.value = false
})

const cheDo = computed<CheDoSidebar>(() => {
  if (laManRong.value) return nguoiDungThuGon.value ? 'thu-gon' : 'day-du'
  return laManVua.value ? 'thu-gon' : 'drawer'
})

/**
 * Chế độ sidebar theo bề rộng (≥1280 / 768–1279 / <768) + lựa chọn thu gọn của người dùng (chỉ áp dụng màn rộng,
 * lưu localStorage). Trạng thái dùng chung toàn ứng dụng.
 */
export function useCheDoSidebar() {
  function batTat(): void {
    if (laManRong.value) {
      nguoiDungThuGon.value = !nguoiDungThuGon.value
      try {
        localStorage.setItem(KHOA_THU_GON, nguoiDungThuGon.value ? '1' : '0')
      } catch {
        /* bỏ qua */
      }
      return
    }
    moOverlay.value = !moOverlay.value
  }

  return { cheDo, moOverlay, batTat, dongOverlay: () => (moOverlay.value = false) }
}
