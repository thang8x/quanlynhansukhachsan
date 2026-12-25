import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'
import type { DonViNghi } from '@/graphql/generated/graphql'
import {
  cungKhoang, dichChuyen, phimSangKeo, pxSangBuoc, sangViTri, tuViTri, type KhoangDon, type KieuKeo, type ViTriNua,
} from '@/utils/keoThaDon'

/**
 * Trạng thái kéo thả một thẻ đơn trên Gantt (module-4/05 §3.11): Pointer Events (chỉ chuột / bút – cảm ứng dùng nút
 * "Đổi thời gian") và bàn phím. Kết thúc kéo khác vị trí cũ ⇒ gọi `ketThuc(khoangMoi)` để trang mở hộp thoại xác nhận.
 */
export function useKeoThaDon(opts: {
  khoang: MaybeRefOrGetter<KhoangDon>
  ngayGoc: MaybeRefOrGetter<string>
  donVi: MaybeRefOrGetter<DonViNghi>
  rongNgayPx: MaybeRefOrGetter<number>
  batKeo: MaybeRefOrGetter<boolean>
  ketThuc: (k: KhoangDon) => void
}) {
  const goc = computed<ViTriNua>(() => sangViTri(toValue(opts.khoang), toValue(opts.ngayGoc)))
  const tam = ref<ViTriNua | null>(null)
  const keo = ref<{ kieu: KieuKeo; x0: number; pointerId: number } | null>(null)
  const viTri = computed(() => tam.value ?? goc.value)
  const dangKeo = computed(() => tam.value !== null)
  /** Lần nhấn vừa rồi có dời thẻ ⇒ bỏ qua sự kiện click ngay sau đó (không mở drawer). */
  const daDiChuyen = ref(false)

  function batDau(e: PointerEvent, kieu: KieuKeo): void {
    if (!toValue(opts.batKeo) || e.pointerType === 'touch' || e.button !== 0) return
    e.preventDefault()
    e.stopPropagation()
    ;(e.currentTarget as HTMLElement | null)?.setPointerCapture?.(e.pointerId)
    keo.value = { kieu, x0: e.clientX, pointerId: e.pointerId }
    daDiChuyen.value = false
    tam.value = goc.value
  }

  function diChuyen(e: PointerEvent): void {
    const k = keo.value
    if (!k || e.pointerId !== k.pointerId) return
    const soBuoc = pxSangBuoc(e.clientX - k.x0, toValue(opts.rongNgayPx), toValue(opts.donVi))
    if (soBuoc !== 0) daDiChuyen.value = true
    tam.value = dichChuyen(goc.value, k.kieu, soBuoc, toValue(opts.donVi)) ?? goc.value
  }

  function xong(): void {
    const v = tam.value
    keo.value = null
    tam.value = null
    if (!v) return
    const moi = tuViTri(v, toValue(opts.ngayGoc))
    if (!cungKhoang(moi, toValue(opts.khoang))) opts.ketThuc(moi)
  }

  function huy(): void {
    keo.value = null
    tam.value = null
  }

  /** Bàn phím trên thẻ đang focus. Trả true khi đã xử lý (để chặn cuộn). */
  function phim(e: KeyboardEvent): boolean {
    if (!toValue(opts.batKeo)) return false
    if (e.key === 'Escape' && tam.value) { huy(); return true }
    if (e.key === 'Enter' && tam.value) { xong(); return true }
    const p = phimSangKeo(e.key, e.shiftKey, e.altKey)
    if (!p) return false
    const v = dichChuyen(tam.value ?? goc.value, p.kieu, p.soBuoc, toValue(opts.donVi))
    if (v) tam.value = v
    return true
  }

  return { viTri, dangKeo, daDiChuyen, batDau, diChuyen, xong, huy, phim }
}
