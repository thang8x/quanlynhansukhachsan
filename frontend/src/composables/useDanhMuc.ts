import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatDanhMucMutation,
  DanhMucTheoLoaiQuery,
  DanhSachLoaiDanhMucQuery,
  NgungDanhMucMutation,
  TaoDanhMucMutation,
} from '@/graphql/danhMuc'
import type { CapNhatDanhMucInput, DanhMucFieldsFragment, TaoDanhMucInput } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { moPayload } from '@/utils/loi'

/** Query cần nạp lại khi danh sách thay đổi (thêm / ngừng làm đổi số mục của loại). */
const NAP_LAI = ['DanhSachLoaiDanhMuc', 'DanhMucTheoLoai']

/** Danh sách loại danh mục (cột trái màn Danh mục – module-2/05 §3.5). */
export function useLoaiDanhMuc() {
  const { result, loading, error, refetch } = useQuery(DanhSachLoaiDanhMucQuery)
  const danhSach = computed(() => result.value?.danhSachLoaiDanhMuc ?? [])
  return { danhSach, loading, error, refetch }
}

/**
 * Mục của một loại danh mục (gồm cả mục đã ngừng – màn quản trị cần thấy để kích hoạt lại).
 * Form chọn danh mục trong hồ sơ dùng `chiDangHoatDong: true` (mặc định của query).
 */
export function useMucDanhMuc(maLoai: MaybeRefOrGetter<string | null>, chiDangHoatDong = false) {
  const { result, loading, error, refetch } = useQuery(
    DanhMucTheoLoaiQuery,
    () => ({ maLoai: toValue(maLoai) ?? '', chiDangHoatDong }),
    () => ({ enabled: Boolean(toValue(maLoai)) }),
  )
  const danhSach = computed<DanhMucFieldsFragment[]>(() => result.value?.danhMucTheoLoai ?? [])
  return { danhSach, loading, error, refetch }
}

/** Thêm / sửa / ngừng mục danh mục – ném `LoiUngDung` khi backend trả lỗi nghiệp vụ. */
export function useLuuDanhMuc() {
  const tao = useMutation(TaoDanhMucMutation, { refetchQueries: NAP_LAI })
  const capNhat = useMutation(CapNhatDanhMucMutation)
  const ngung = useMutation(NgungDanhMucMutation, { refetchQueries: NAP_LAI })

  const dangLuu = computed(() => tao.loading.value || capNhat.loading.value || ngung.loading.value)

  return {
    dangLuu,
    taoAsync: async (input: TaoDanhMucInput) => moPayload((await tao.mutate({ input }))?.data?.taoDanhMuc),
    capNhatAsync: async (input: CapNhatDanhMucInput) =>
      moPayload((await capNhat.mutate({ input }))?.data?.capNhatDanhMuc),
    /** `ngung = false` để kích hoạt lại. */
    ngungAsync: async (id: number, ngungMuc: boolean) =>
      moPayload((await ngung.mutate({ input: { id, ngung: ngungMuc } }))?.data?.ngungDanhMuc),
  }
}

/** Lựa chọn `WinComboBox` từ danh mục đang hoạt động (form hồ sơ). Cache Apollo dùng chung theo `maLoai`. */
export function useLuaChonDanhMuc(maLoai: string) {
  const { danhSach, loading } = useMucDanhMuc(maLoai, true)
  const luaChon = computed<LuaChon<number>[]>(() =>
    danhSach.value.map((d) => ({ value: d.id, label: d.ten, moTa: d.tenVietTat ?? undefined })),
  )
  return { danhSach, luaChon, loading }
}

/** Id quốc tịch Việt Nam (mã "VN") – luật riêng cho người Việt (BR-08). */
export function useQuocTichVietNam() {
  const { danhSach, luaChon } = useLuaChonDanhMuc('QUOC_TICH')
  const id = computed(() => danhSach.value.find((d) => d.ma === 'VN')?.id ?? null)
  return { id, luaChon }
}
