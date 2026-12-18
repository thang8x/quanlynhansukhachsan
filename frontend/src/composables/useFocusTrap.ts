import { nextTick, watch, type Ref } from 'vue'

const PHAN_TU_FOCUS =
  'a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])'

let soLopKhoaCuon = 0

/**
 * Giữ focus trong `container` khi `active` (modal/dialog), khóa cuộn body
 * và trả focus về phần tử cũ khi đóng. Hỗ trợ modal lồng nhau.
 */
export function useFocusTrap(container: Ref<HTMLElement | null>, active: Ref<boolean>) {
  let phanTuTruoc: HTMLElement | null = null

  function danhSachFocus(): HTMLElement[] {
    return container.value ? Array.from(container.value.querySelectorAll<HTMLElement>(PHAN_TU_FOCUS)) : []
  }

  function onKeydown(su: KeyboardEvent): void {
    if (su.key !== 'Tab') return
    const ds = danhSachFocus()
    const dau = ds[0]
    const cuoi = ds[ds.length - 1]
    if (!dau || !cuoi) {
      su.preventDefault()
      return
    }
    if (su.shiftKey && document.activeElement === dau) {
      su.preventDefault()
      cuoi.focus()
    } else if (!su.shiftKey && document.activeElement === cuoi) {
      su.preventDefault()
      dau.focus()
    }
  }

  watch(
    active,
    async (dangMo, daMo) => {
      if (dangMo) {
        phanTuTruoc = document.activeElement as HTMLElement | null
        if (++soLopKhoaCuon === 1) document.body.style.overflow = 'hidden'
        await nextTick()
        const autofocus = container.value?.querySelector<HTMLElement>('[autofocus]')
        ;(autofocus ?? danhSachFocus()[0] ?? container.value)?.focus()
      } else if (daMo) {
        if (--soLopKhoaCuon === 0) document.body.style.overflow = ''
        phanTuTruoc?.focus()
      }
    },
    { immediate: true },
  )

  return { onKeydown }
}
