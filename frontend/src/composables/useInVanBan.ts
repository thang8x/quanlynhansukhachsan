import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  ChiTietMauVanBanQuery,
  DanhSachMauVanBanQuery,
  DatMauVanBanMacDinhMutation,
  DoiTrangThaiMauVanBanMutation,
  InTrinhKyHopDongMutation,
  KichHoatHopDongMutation,
  LichSuInHopDongQuery,
  TaiLenMauVanBanMutation,
  TaiLenPhienBanMauVanBanMutation,
  ThongTinInQuery,
  TruongTronMauVanBanQuery,
  XacNhanDaKyHopDongMutation,
  XoaMauVanBanMutation,
} from '@/graphql/inVanBan'
import type { DinhDangIn, LoaiVanBan, TaiLenMauVanBanInput } from '@/graphql/generated/graphql'
import { taoTuyChonNapLaiQueries } from '@/utils/apollo'
import { moPayload } from '@/utils/loi'

/** Mẫu văn bản + in trình ký + xác nhận ký + kích hoạt (đợt 3C). Mọi hàm ghi ném `LoiUngDung` đã dịch. */

const NAP_LAI_MAU = ['DanhSachMauVanBan', 'ChiTietMauVanBan']
/** Sau in / ký / kích hoạt: chi tiết + danh sách HĐ, bản in, trang in, hồ sơ NV, hàng chờ Dashboard. */
const NAP_LAI_HOP_DONG = [
  'ChiTietHopDong', 'DanhSachHopDong', 'LichSuInHopDong', 'ThongTinIn', 'HopDongCuaNhanVien', 'HopDongCuaToi',
  'ChiTietNhanVien', 'DashboardHangCho', 'DanhSachMauVanBan',
]

export function useDanhSachMauVanBan(loaiVanBan: MaybeRefOrGetter<LoaiVanBan | null> = null) {
  const { result, loading, error } = useQuery(
    DanhSachMauVanBanQuery, () => ({ loaiVanBan: toValue(loaiVanBan) }), { fetchPolicy: 'cache-and-network' },
  )
  const danhSach = computed(() => result.value?.danhSachMauVanBan ?? [])
  return { danhSach, loading, error }
}

export function useChiTietMauVanBan(id: MaybeRefOrGetter<number>) {
  const { result, loading, error } = useQuery(
    ChiTietMauVanBanQuery, () => ({ id: toValue(id) }),
    () => ({ enabled: toValue(id) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const chiTiet = computed(() => result.value?.chiTietMauVanBan ?? null)
  return { chiTiet, loading, error }
}

export function useTruongTron(loaiVanBan: MaybeRefOrGetter<LoaiVanBan>) {
  const { result, loading, error } = useQuery(TruongTronMauVanBanQuery, () => ({ loaiVanBan: toValue(loaiVanBan) }))
  const danhSach = computed(() => result.value?.truongTronMauVanBan ?? [])
  return { danhSach, loading, error }
}

/** Trang in: đổi mẫu / người ký ⇒ backend tính lại `truongThieu`. */
export function useThongTinIn(
  hopDongId: MaybeRefOrGetter<number>, mauId: MaybeRefOrGetter<number | null>, nguoiKyId: MaybeRefOrGetter<number | null>,
) {
  const { result, loading, error, refetch } = useQuery(
    ThongTinInQuery,
    () => ({ hopDongId: toValue(hopDongId), mauVanBanId: toValue(mauId), nguoiKyDaiDienId: toValue(nguoiKyId) }),
    () => ({ enabled: toValue(hopDongId) > 0, fetchPolicy: 'network-only' as const }),
  )
  const thongTin = computed(() => result.value?.thongTinIn ?? null)
  return { thongTin, loading, error, refetch }
}

/** Bản in của một HĐ (field `lichSuIn` rỗng khi không có quyền xem lương). */
export function useLichSuInHopDong(id: MaybeRefOrGetter<number>, batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error } = useQuery(
    LichSuInHopDongQuery, () => ({ id: toValue(id) }),
    () => ({ enabled: toValue(batDau) && toValue(id) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const danhSach = computed(() => result.value?.chiTietHopDong?.lichSuIn ?? [])
  return { danhSach, loading, error }
}

export function useGhiMauVanBan() {
  const opt = taoTuyChonNapLaiQueries(NAP_LAI_MAU)
  const taiLen = useMutation(TaiLenMauVanBanMutation, opt)
  const taiPhienBan = useMutation(TaiLenPhienBanMauVanBanMutation, opt)
  const macDinh = useMutation(DatMauVanBanMacDinhMutation, opt)
  const trangThai = useMutation(DoiTrangThaiMauVanBanMutation, opt)
  const xoa = useMutation(XoaMauVanBanMutation, opt)
  const dangLuu = computed(() => [taiLen, taiPhienBan, macDinh, trangThai, xoa].some((m) => m.loading.value))
  return {
    dangLuu,
    taiLenAsync: async (input: TaiLenMauVanBanInput) => moPayload((await taiLen.mutate({ input }))?.data?.taiLenMauVanBan),
    taiPhienBanAsync: async (mauVanBanId: number, rowVersion: string, tep: File, ghiChuThayDoi: string | null) =>
      moPayload((await taiPhienBan.mutate({ input: { mauVanBanId, rowVersion, tep, ghiChuThayDoi } }))?.data?.taiLenPhienBanMauVanBan),
    datMacDinhAsync: async (id: number, rowVersion: string) =>
      moPayload((await macDinh.mutate({ input: { id, rowVersion } }))?.data?.datMauVanBanMacDinh),
    doiTrangThaiAsync: async (id: number, rowVersion: string, dangHoatDong: boolean) =>
      moPayload((await trangThai.mutate({ input: { id, rowVersion, dangHoatDong } }))?.data?.doiTrangThaiMauVanBan),
    xoaAsync: async (id: number, rowVersion: string) => moPayload((await xoa.mutate({ input: { id, rowVersion } }))?.data?.xoaMauVanBan),
  }
}

export function useInKyHopDong() {
  const opt = taoTuyChonNapLaiQueries(NAP_LAI_HOP_DONG)
  const inTk = useMutation(InTrinhKyHopDongMutation, opt)
  const ky = useMutation(XacNhanDaKyHopDongMutation, opt)
  const kichHoat = useMutation(KichHoatHopDongMutation, opt)
  const dangLuu = computed(() => [inTk, ky, kichHoat].some((m) => m.loading.value))
  return {
    dangLuu,
    inTrinhKyAsync: async (hopDongId: number, mauVanBanId: number, nguoiKyDaiDienId: number, dinhDang: DinhDangIn) =>
      moPayload((await inTk.mutate({ input: { hopDongId, mauVanBanId, nguoiKyDaiDienId, dinhDang } }))?.data?.inTrinhKyHopDong),
    xacNhanDaKyAsync: async (id: number, rowVersion: string, ngayKyThucTe: string, lichSuInId: number | null) =>
      moPayload((await ky.mutate({ input: { id, rowVersion, ngayKyThucTe, lichSuInId } }))?.data?.xacNhanDaKyHopDong),
    kichHoatAsync: async (id: number, rowVersion: string) =>
      moPayload((await kichHoat.mutate({ input: { id, rowVersion } }))?.data?.kichHoatHopDong),
  }
}
