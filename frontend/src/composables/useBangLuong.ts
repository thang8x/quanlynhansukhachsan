import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  BangLuongQuery, ChiTietBangLuongQuery, DongBangLuongQuery, TinhLuongThangMutation, XuatBangLuongQuery,
} from '@/graphql/bangLuong'
import { useTrangCursor } from '@/composables/useTrangCursor'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { moPayload } from '@/utils/loi'

/** Bảng lương của kỳ – đợt 6B (module-6/04 TL-01..04). */

export const KICH_THUOC_TRANG_BANG_LUONG = 50
/** Sau khi tính: đầu bảng, dòng, kỳ (badge trạng thái), danh sách kỳ. */
const NAP_LAI = ['BangLuong', 'DongBangLuong', 'ChiTietKyLuong', 'DanhSachKyLuong']

export interface BoLocBangLuong {
  boPhanId: number | null
  timKiem: string
  chiCoCanhBao: boolean
}

/** Đầu bảng + thẻ tổng; `bang` null = kỳ chưa tính. */
export function useBangLuong(kyLuongId: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(BangLuongQuery, () => ({ kyLuongId: toValue(kyLuongId) }),
    { fetchPolicy: 'cache-and-network' })
  const bang = computed(() => result.value?.bangLuong ?? null)
  return { bang, loading, error, refetch }
}

/** Lưới dòng – cursor 50; `kichHoat` = false khi chưa có bảng (không gọi API). */
export function useDongBangLuong(kyLuongId: MaybeRefOrGetter<number>, boLoc: MaybeRefOrGetter<BoLocBangLuong>,
  kichHoat: MaybeRefOrGetter<boolean>) {
  const pageInfo = computed(() => result.value?.bangLuong?.dong?.pageInfo)
  const pager = useTrangCursor([() => toValue(kyLuongId), () => toValue(boLoc)], pageInfo)
  const { result, loading, error, refetch } = useQuery(DongBangLuongQuery, () => {
    const b = toValue(boLoc)
    return {
      kyLuongId: toValue(kyLuongId), boPhanId: b.boPhanId, timKiem: b.timKiem || null, chiCoCanhBao: b.chiCoCanhBao,
      first: KICH_THUOC_TRANG_BANG_LUONG, after: pager.after.value,
    }
  }, () => ({ fetchPolicy: 'cache-and-network', enabled: toValue(kichHoat) }))
  const danhSach = computed(() => result.value?.bangLuong?.dong?.nodes ?? [])
  const tongSo = computed(() => result.value?.bangLuong?.dong?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Chi tiết một dòng cho drawer; `id` null ⇒ không tải. */
export function useChiTietBangLuong(id: MaybeRefOrGetter<number | null>) {
  const { result, loading, error } = useQuery(ChiTietBangLuongQuery, () => ({ id: toValue(id) ?? 0 }),
    () => ({ fetchPolicy: 'cache-and-network', enabled: toValue(id) != null }))
  const chiTiet = computed(() => result.value?.chiTietBangLuong ?? null)
  return { chiTiet, loading, error }
}

export function useTinhLuong() {
  const tinh = useMutation(TinhLuongThangMutation, { refetchQueries: NAP_LAI, awaitRefetchQueries: true })
  return {
    dangTinh: tinh.loading,
    tinhAsync: async (kyLuongId: number, rowVersion: string | null) =>
      moPayload((await tinh.mutate({ input: { kyLuongId, rowVersion } }))?.data?.tinhLuongThang),
  }
}

/** Xuất Excel bảng lương (2 sheet) – link có hạn, tải ngay. */
export function useXuatBangLuong() {
  const { client } = useApolloClient()
  return async (kyLuongId: number) => {
    const tep = (await client.query({ query: XuatBangLuongQuery, variables: { kyLuongId }, fetchPolicy: 'network-only' })).data.xuatBangLuong
    await taiXuongTep(tep.duongDanTai, tep.tenFile)
  }
}
