import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  BienDongLuongQuery, CapNhatHeSoHieuQuaMutation, CapNhatQuyServiceChargeMutation, ChiTietKyLuongQuery, DanhSachKyLuongQuery,
  HeSoHieuQuaThangQuery,
  ImportBienDongLuongMutation, NhapBienDongLuongMutation, TepMauBienDongLuongQuery, TongBienDongTheoKhoanQuery,
  XoaBienDongLuongMutation,
} from '@/graphql/luong'
import type { HeSoHieuQuaInput, NguonBienDong, NhapBienDongLuongInput, TrangThaiKyLuong } from '@/graphql/generated/graphql'
import { useTrangCursor } from '@/composables/useTrangCursor'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { moPayload } from '@/utils/loi'

/** Kỳ lương, biến động, quỹ SVC, hệ số hiệu quả – đợt 6A (module-6/04 §2.2, §3.2). */

export const KICH_THUOC_TRANG_BIEN_DONG = 50
// BangLuong: ghi đầu vào bật cờ "cần tính lại" trên bảng (6B).
const NAP_LAI = ['DanhSachKyLuong', 'ChiTietKyLuong', 'BienDongLuong', 'TongBienDongTheoKhoan', 'HeSoHieuQuaThang', 'BangLuong']

/** Danh sách kỳ theo năm và / hoặc trạng thái (VD `DA_KHOA` cho ô kỳ gốc). */
export function useDanhSachKyLuong(nam: MaybeRefOrGetter<number | null>, trangThai: TrangThaiKyLuong | null = null) {
  const { result, loading, error, refetch } = useQuery(DanhSachKyLuongQuery,
    () => ({ nam: toValue(nam), trangThai }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachKyLuong ?? [])
  return { danhSach, loading, error, refetch }
}

/** Một kỳ cho trang làm việc của kỳ – không tải toàn bộ lịch sử kỳ (review 6A M-03). */
export function useChiTietKyLuong(id: MaybeRefOrGetter<number>) {
  const { result, loading, error } = useQuery(ChiTietKyLuongQuery, () => ({ id: toValue(id) }), { fetchPolicy: 'cache-and-network' })
  const ky = computed(() => result.value?.chiTietKyLuong ?? null)
  return { ky, loading, error }
}

export interface BoLocBienDong {
  boPhanId: number | null
  khoanLuongId: number | null
  nguon: NguonBienDong | null
  timKiem: string
}

export function useBienDongLuong(kyLuongId: MaybeRefOrGetter<number>, boLoc: MaybeRefOrGetter<BoLocBienDong>) {
  const pageInfo = computed(() => result.value?.bienDongLuong?.pageInfo)
  const pager = useTrangCursor([() => toValue(kyLuongId), () => toValue(boLoc)], pageInfo)
  const { result, loading, error, refetch } = useQuery(BienDongLuongQuery, () => {
    const b = toValue(boLoc)
    return {
      kyLuongId: toValue(kyLuongId), boPhanId: b.boPhanId, khoanLuongId: b.khoanLuongId, nguon: b.nguon, timKiem: b.timKiem || null,
      first: KICH_THUOC_TRANG_BIEN_DONG, after: pager.after.value,
    }
  }, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.bienDongLuong?.nodes ?? [])
  const tongSo = computed(() => result.value?.bienDongLuong?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch, ...pager }
}

export function useTongBienDong(kyLuongId: MaybeRefOrGetter<number>) {
  const { result, loading } = useQuery(TongBienDongTheoKhoanQuery, () => ({ kyLuongId: toValue(kyLuongId) }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.tongBienDongTheoKhoan ?? [])
  return { danhSach, loading }
}

export function useHeSoHieuQua(kyLuongId: MaybeRefOrGetter<number>, boPhanId: MaybeRefOrGetter<number | null>) {
  const { result, loading, error, refetch } = useQuery(HeSoHieuQuaThangQuery,
    () => ({ kyLuongId: toValue(kyLuongId), boPhanId: toValue(boPhanId) }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.heSoHieuQuaThang ?? [])
  return { danhSach, loading, error, refetch }
}

/** Tải tệp mẫu import biến động (link có hạn). */
export function useTepMauBienDong() {
  const { client } = useApolloClient()
  return async () => {
    const tep = (await client.query({ query: TepMauBienDongLuongQuery, fetchPolicy: 'network-only' })).data.tepMauBienDongLuong
    await taiXuongTep(tep.duongDanTai, tep.tenFile)
  }
}

export function useGhiBienDongLuong() {
  const opts = { refetchQueries: NAP_LAI }
  const nhap = useMutation(NhapBienDongLuongMutation, opts)
  const xoa = useMutation(XoaBienDongLuongMutation, opts)
  const imp = useMutation(ImportBienDongLuongMutation, opts)
  const svc = useMutation(CapNhatQuyServiceChargeMutation, opts)
  const heSo = useMutation(CapNhatHeSoHieuQuaMutation, opts)
  const dangLuu = computed(() => [nhap, xoa, imp, svc, heSo].some((m) => m.loading.value))
  return {
    dangLuu,
    nhapAsync: async (input: NhapBienDongLuongInput) => moPayload((await nhap.mutate({ input }))?.data?.nhapBienDongLuong),
    xoaAsync: async (id: number, rowVersion: string) => moPayload((await xoa.mutate({ input: { id, rowVersion } }))?.data?.xoaBienDongLuong),
    importAsync: async (kyLuongId: number, tep: File, kiemTraTruoc: boolean) =>
      moPayload((await imp.mutate({ input: { kyLuongId, tep, kiemTraTruoc } }))?.data?.importBienDongLuong),
    luuQuySvcAsync: async (kyLuongId: number, soTien: number, rowVersion: string) =>
      moPayload((await svc.mutate({ input: { kyLuongId, soTien, rowVersion } }))?.data?.capNhatQuyServiceCharge),
    luuHeSoAsync: async (kyLuongId: number, dong: HeSoHieuQuaInput[]) =>
      moPayload((await heSo.mutate({ input: { kyLuongId, dong } }))?.data?.capNhatHeSoHieuQua),
  }
}
