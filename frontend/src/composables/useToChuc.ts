import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatBoPhanMutation,
  CapNhatCapBacMutation,
  CapNhatChucDanhMutation,
  CayBoPhanQuery,
  DanhSachCapBacQuery,
  DanhSachChucDanhQuery,
  DanhSachChucVuQuery,
  NgungBoPhanMutation,
  NgungChucDanhMutation,
  TaoBoPhanMutation,
  TaoCapBacMutation,
  TaoChucDanhMutation,
} from '@/graphql/toChuc'
import type {
  BoPhanFieldsFragment,
  CapBacFieldsFragment,
  CapNhatBoPhanInput,
  CapNhatCapBacInput,
  CapNhatChucDanhInput,
  ChucDanhFieldsFragment,
  NhomLaoDong,
  TaoBoPhanInput,
  TaoCapBacInput,
  TaoChucDanhInput,
  TrinhDoYeuCau,
} from '@/graphql/generated/graphql'
import { moPayload } from '@/utils/loi'

export const NHAN_NHOM_LAO_DONG: Readonly<Record<NhomLaoDong, string>> = { BO: 'Văn phòng (BO, 40h/tuần)', XOAY_CA: 'Xoay ca (48h/tuần)' }
export const NHAN_TRINH_DO: Readonly<Record<TrinhDoYeuCau, string>> = {
  CAO_DANG_TRO_LEN: 'Cao đẳng trở lên',
  TRUNG_CAP: 'Trung cấp',
  PHO_THONG: 'Phổ thông',
}

/** Cây bộ phận (danh sách phẳng; dựng cây bằng `utils/cayBoPhan`). */
export function useCayBoPhan(chiDangHoatDong: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(CayBoPhanQuery, () => ({ chiDangHoatDong: toValue(chiDangHoatDong) }))
  const danhSach = computed<BoPhanFieldsFragment[]>(() => result.value?.cayBoPhan ?? [])
  return { danhSach, loading, error, refetch }
}

/** Chức danh; có `boPhanId` thì gồm cả chức danh của bộ phận cấp trên (BR-06). */
export function useChucDanh(boPhanId: MaybeRefOrGetter<number | null> = null, chiDangHoatDong: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(DanhSachChucDanhQuery, () => ({
    boPhanId: toValue(boPhanId),
    chiDangHoatDong: toValue(chiDangHoatDong),
  }))
  const danhSach = computed<ChucDanhFieldsFragment[]>(() => result.value?.danhSachChucDanh ?? [])
  return { danhSach, loading, error, refetch }
}

/** Cấp bậc – khung lương bị che (0) nếu không có quyền xem lương; dùng `daCauHinhKhung` để hiển thị. */
export function useCapBac() {
  const { result, loading, error } = useQuery(DanhSachCapBacQuery)
  const danhSach = computed<CapBacFieldsFragment[]>(() => result.value?.danhSachCapBac ?? [])
  return { danhSach, loading, error }
}

export function useChucVu() {
  const { result, loading, error } = useQuery(DanhSachChucVuQuery)
  const danhSach = computed(() => result.value?.danhSachChucVu ?? [])
  return { danhSach, loading, error }
}

const NAP_LAI_BO_PHAN = ['CayBoPhan', 'DanhSachChucDanh']

/** Mọi thao tác ghi của màn Tổ chức – ném `LoiUngDung` khi có lỗi nghiệp vụ. */
export function useLuuToChuc() {
  const taoBp = useMutation(TaoBoPhanMutation, { refetchQueries: NAP_LAI_BO_PHAN })
  const suaBp = useMutation(CapNhatBoPhanMutation, { refetchQueries: NAP_LAI_BO_PHAN })
  const ngungBp = useMutation(NgungBoPhanMutation, { refetchQueries: NAP_LAI_BO_PHAN })
  const taoCd = useMutation(TaoChucDanhMutation, { refetchQueries: ['DanhSachChucDanh'] })
  const suaCd = useMutation(CapNhatChucDanhMutation, { refetchQueries: ['DanhSachChucDanh'] })
  const ngungCd = useMutation(NgungChucDanhMutation, { refetchQueries: ['DanhSachChucDanh'] })
  const taoCb = useMutation(TaoCapBacMutation, { refetchQueries: ['DanhSachCapBac'] })
  const suaCb = useMutation(CapNhatCapBacMutation)

  const tatCa = [taoBp, suaBp, ngungBp, taoCd, suaCd, ngungCd, taoCb, suaCb]
  const dangLuu = computed(() => tatCa.some((m) => m.loading.value))

  return {
    dangLuu,
    taoBoPhanAsync: async (input: TaoBoPhanInput) => moPayload((await taoBp.mutate({ input }))?.data?.taoBoPhan),
    capNhatBoPhanAsync: async (input: CapNhatBoPhanInput) => moPayload((await suaBp.mutate({ input }))?.data?.capNhatBoPhan),
    ngungBoPhanAsync: async (id: number, ngung: boolean) =>
      moPayload((await ngungBp.mutate({ input: { id, ngung } }))?.data?.ngungBoPhan),
    taoChucDanhAsync: async (input: TaoChucDanhInput) => moPayload((await taoCd.mutate({ input }))?.data?.taoChucDanh),
    capNhatChucDanhAsync: async (input: CapNhatChucDanhInput) =>
      moPayload((await suaCd.mutate({ input }))?.data?.capNhatChucDanh),
    ngungChucDanhAsync: async (id: number, ngung: boolean) =>
      moPayload((await ngungCd.mutate({ input: { id, ngung } }))?.data?.ngungChucDanh),
    taoCapBacAsync: async (input: TaoCapBacInput) => moPayload((await taoCb.mutate({ input }))?.data?.taoCapBac),
    capNhatCapBacAsync: async (input: CapNhatCapBacInput) => moPayload((await suaCb.mutate({ input }))?.data?.capNhatCapBac),
  }
}
