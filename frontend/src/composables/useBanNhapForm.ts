import { computed, ref, watch, type Ref } from 'vue'
import { useI18n } from 'vue-i18n'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

/**
 * Trạng thái form trang (thêm / sửa): khởi tạo **một lần** khi `khoiTao()` trả khác null (dữ liệu sửa đã tải),
 * `daDoi` so với bản chụp – dùng cho hỏi khi rời trang; `loi` là lỗi đã dịch từ mã thông báo.
 */
export function useBanNhapForm<F, K extends string>(khoiTao: () => F | null) {
  const { t } = useI18n()
  const form = ref<F | null>(null) as Ref<F | null>
  const banGoc = ref('')
  const loiTruong = ref<LoiTruong<K>>({}) as Ref<LoiTruong<K>>

  watch(khoiTao, (f) => {
    if (form.value !== null || f === null) return
    form.value = f
    banGoc.value = JSON.stringify(f)
  }, { immediate: true })

  const daDoi = computed(() => form.value !== null && JSON.stringify(form.value) !== banGoc.value)
  const loi = computed(() => {
    const kq: Partial<Record<K, string>> = {}
    for (const [k, v] of Object.entries(loiTruong.value) as [K, { ma: string; thamSo?: Record<string, string | number> } | undefined][])
      if (v) kq[k] = t(`thongBao.${v.ma}` as never, v.thamSo ?? {})
    return kq
  })

  /** Sau khi lưu thành công – coi như không còn thay đổi. */
  function daLuu(): void {
    banGoc.value = JSON.stringify(form.value)
  }

  return { form, daDoi, loiTruong, loi, daLuu }
}
