import { computed } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  BieuThueTNCNQuery, CapNhatBieuThueMutation, CapNhatKhoanLuongMutation, CapNhatThamSoLuongMutation, DanhSachKhoanLuongQuery,
  TaoKhoanLuongMutation, ThamSoLuongQuery,
} from '@/graphql/luong'
import type { BacThueInput, CapNhatKhoanLuongInput, TaoKhoanLuongInput } from '@/graphql/generated/graphql'
import { moPayload } from '@/utils/loi'

/** Cấu hình lương – đợt 6A (module-6/04 §2.1, §3.1): khoản lương, biểu thuế, tham số. Lỗi nghiệp vụ ném `LoiUngDung`. */

const NAP_LAI = ['DanhSachKhoanLuong', 'BieuThueTNCN', 'ThamSoLuong', 'DanhSachKyLuong']

export function useKhoanLuong(baoGomNgung = true) {
  const { result, loading, error, refetch } = useQuery(DanhSachKhoanLuongQuery, { baoGomNgung }, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachKhoanLuong ?? [])
  return { danhSach, loading, error, refetch }
}

export function useBieuThue() {
  const { result, loading, error } = useQuery(BieuThueTNCNQuery, {}, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.bieuThueTNCN ?? [])
  return { danhSach, loading, error }
}

export function useThamSoLuong() {
  const { result, loading, error } = useQuery(ThamSoLuongQuery, {}, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.thamSoLuong ?? [])
  return { danhSach, loading, error }
}

export function useGhiCauHinhLuong() {
  const opts = { refetchQueries: NAP_LAI }
  const tao = useMutation(TaoKhoanLuongMutation, opts)
  const sua = useMutation(CapNhatKhoanLuongMutation, opts)
  const thue = useMutation(CapNhatBieuThueMutation, opts)
  const thamSo = useMutation(CapNhatThamSoLuongMutation, opts)
  const dangLuu = computed(() => [tao, sua, thue, thamSo].some((m) => m.loading.value))
  return {
    dangLuu,
    taoKhoanAsync: async (input: TaoKhoanLuongInput) => moPayload((await tao.mutate({ input }))?.data?.taoKhoanLuong),
    suaKhoanAsync: async (input: CapNhatKhoanLuongInput) => moPayload((await sua.mutate({ input }))?.data?.capNhatKhoanLuong),
    luuBieuThueAsync: async (ngayHieuLuc: string, bac: BacThueInput[]) =>
      moPayload((await thue.mutate({ input: { ngayHieuLuc, bac } }))?.data?.capNhatBieuThue),
    luuThamSoAsync: async (ma: string, giaTri: string, ngayHieuLuc: string) =>
      moPayload((await thamSo.mutate({ input: { ma, giaTri, ngayHieuLuc } }))?.data?.capNhatThamSoLuong),
  }
}
