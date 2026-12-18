import { computed, type Ref } from 'vue'

/** Trạng thái hiển thị của một khối Dashboard (KhungKhoi.vue). */
export type TrangThaiKhoi = 'dang-tai' | 'loi' | 'chua-trien-khai' | 'san-sang'

/**
 * Suy trạng thái hiển thị của một khối Dashboard từ kết quả query.
 * Có dữ liệu cũ trong cache thì vẫn hiển thị (không nháy skeleton/lỗi khi refetch nền).
 */
export function useTrangThaiKhoi(
  dangTai: Ref<boolean>,
  loi: Ref<unknown>,
  khoi: Ref<{ daTrienKhai: boolean } | null | undefined>,
) {
  return computed<TrangThaiKhoi>(() => {
    if (khoi.value) return khoi.value.daTrienKhai ? 'san-sang' : 'chua-trien-khai'
    if (loi.value) return 'loi'
    return dangTai.value ? 'dang-tai' : 'san-sang'
  })
}

/** Lời chào theo giờ máy khách: < 11h sáng, < 13h trưa, < 18h chiều, còn lại tối. */
export function loiChao(gio: number): string {
  if (gio < 11) return 'Chào buổi sáng'
  if (gio < 13) return 'Chào buổi trưa'
  if (gio < 18) return 'Chào buổi chiều'
  return 'Chào buổi tối'
}
