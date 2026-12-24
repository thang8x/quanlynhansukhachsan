import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatPhuLucHopDongMutation,
  ChamDutHopDongMutation,
  ChiTietPhuLucQuery,
  DuyetPhuLucMutation,
  HuyPhuLucMutation,
  InTrinhKyPhuLucMutation,
  KichHoatPhuLucMutation,
  LichSuInPhuLucQuery,
  LuongApDungTheoKhoangQuery,
  LuongApDungTheoNgayQuery,
  PhuLucCuaHopDongQuery,
  TaoPhuLucHopDongMutation,
  ThongTinInPhuLucQuery,
  ThuHoiPhuLucMutation,
  TraLaiPhuLucMutation,
  TrinhDuyetPhuLucMutation,
  XacNhanDaKyPhuLucMutation,
  XoaPhuLucHopDongMutation,
} from '@/graphql/phuLuc'
import type {
  CapNhatPhuLucHopDongInput, ChamDutHopDongInput, DinhDangIn, TaoPhuLucHopDongInput,
} from '@/graphql/generated/graphql'
import { taoTuyChonNapLaiQueries } from '@/utils/apollo'
import { moPayload } from '@/utils/loi'

/** Phụ lục HĐ, lương áp dụng, chấm dứt HĐ (đợt 3D). Mọi hàm ghi ném `LoiUngDung` đã dịch theo mã thông báo. */

/** Sau khi ghi phụ lục: chi tiết phụ lục + HĐ cha, danh sách phụ lục, lương áp dụng, hàng chờ Dashboard. */
const NAP_LAI = [
  'ChiTietPhuLuc', 'PhuLucCuaHopDong', 'LichSuInPhuLuc', 'ThongTinInPhuLuc', 'LuongApDungTheoKhoang', 'LuongApDungTheoNgay',
  'ChiTietHopDong', 'DashboardHangCho',
]
const NAP_LAI_HOP_DONG = [
  'ChiTietHopDong', 'DanhSachHopDong', 'HopDongCuaNhanVien', 'HopDongCuaToi', 'PhuLucCuaHopDong', 'LuongApDungTheoKhoang',
  'ChiTietNhanVien',
]

export function usePhuLucCuaHopDong(hopDongId: MaybeRefOrGetter<number>, batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error } = useQuery(
    PhuLucCuaHopDongQuery, () => ({ id: toValue(hopDongId) }),
    () => ({ enabled: toValue(batDau) && toValue(hopDongId) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const danhSach = computed(() => result.value?.chiTietHopDong?.phuLuc ?? [])
  return { danhSach, loading, error }
}

/** Chi tiết phụ lục; id ≤ 0 ⇒ không truy vấn. */
export function useChiTietPhuLuc(id: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(
    ChiTietPhuLucQuery, () => ({ id: toValue(id) }),
    () => ({ enabled: toValue(id) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const phuLuc = computed(() => result.value?.chiTietPhuLuc ?? null)
  return { phuLuc, loading, error, refetch }
}

export function useLichSuInPhuLuc(id: MaybeRefOrGetter<number>, batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading } = useQuery(
    LichSuInPhuLucQuery, () => ({ id: toValue(id) }),
    () => ({ enabled: toValue(batDau) && toValue(id) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const danhSach = computed(() => result.value?.chiTietPhuLuc?.lichSuIn ?? [])
  return { danhSach, loading }
}

/** Lương đang áp dụng tại một ngày (cột "Đang áp dụng" của form phụ lục); ngày rỗng ⇒ không truy vấn. */
export function useLuongApDungTheoNgay(nhanVienId: MaybeRefOrGetter<number>, ngay: MaybeRefOrGetter<string | null>) {
  const { result, loading, error } = useQuery(
    LuongApDungTheoNgayQuery, () => ({ nhanVienId: toValue(nhanVienId), ngay: toValue(ngay) ?? '' }),
    () => ({ enabled: toValue(nhanVienId) > 0 && !!toValue(ngay), fetchPolicy: 'network-only' as const }),
  )
  const luong = computed(() => result.value?.luongApDungTheoNgay ?? null)
  return { luong, loading, error }
}

/** Dòng thời gian lương trong khoảng (≤ 366 ngày – backend chặn). */
export function useLuongApDungTheoKhoang(
  nhanVienId: MaybeRefOrGetter<number>, tuNgay: MaybeRefOrGetter<string>, denNgay: MaybeRefOrGetter<string>,
  batDau: MaybeRefOrGetter<boolean> = true,
) {
  const { result, loading, error } = useQuery(
    LuongApDungTheoKhoangQuery,
    () => ({ nhanVienId: toValue(nhanVienId), tuNgay: toValue(tuNgay), denNgay: toValue(denNgay) }),
    () => ({ enabled: toValue(batDau) && toValue(nhanVienId) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const doan = computed(() => result.value?.luongApDungTheoKhoang ?? [])
  return { doan, loading, error }
}

export function useThongTinInPhuLuc(
  phuLucId: MaybeRefOrGetter<number>, mauId: MaybeRefOrGetter<number | null>, nguoiKyId: MaybeRefOrGetter<number | null>,
) {
  const { result, loading, error } = useQuery(
    ThongTinInPhuLucQuery,
    () => ({ phuLucId: toValue(phuLucId), mauVanBanId: toValue(mauId), nguoiKyDaiDienId: toValue(nguoiKyId) }),
    () => ({ enabled: toValue(phuLucId) > 0, fetchPolicy: 'network-only' as const }),
  )
  const thongTin = computed(() => result.value?.thongTinInPhuLuc ?? null)
  return { thongTin, loading, error }
}

/** Lập / sửa / xóa + quy trình duyệt + in / ký / kích hoạt phụ lục. */
export function useGhiPhuLuc() {
  const opt = taoTuyChonNapLaiQueries(NAP_LAI)
  const tao = useMutation(TaoPhuLucHopDongMutation, opt)
  const capNhat = useMutation(CapNhatPhuLucHopDongMutation, opt)
  const xoa = useMutation(XoaPhuLucHopDongMutation, opt)
  const trinh = useMutation(TrinhDuyetPhuLucMutation, opt)
  const duyet = useMutation(DuyetPhuLucMutation, opt)
  const traLai = useMutation(TraLaiPhuLucMutation, opt)
  const thuHoi = useMutation(ThuHoiPhuLucMutation, opt)
  const huy = useMutation(HuyPhuLucMutation, opt)
  const ky = useMutation(XacNhanDaKyPhuLucMutation, opt)
  const kichHoat = useMutation(KichHoatPhuLucMutation, opt)
  const inTk = useMutation(InTrinhKyPhuLucMutation, opt)
  const tatCa = [tao, capNhat, xoa, trinh, duyet, traLai, thuHoi, huy, ky, kichHoat, inTk]
  const dangLuu = computed(() => tatCa.some((m) => m.loading.value))
  const id = (x: number, rowVersion: string) => ({ id: x, rowVersion })
  return {
    dangLuu,
    taoAsync: async (input: TaoPhuLucHopDongInput) => moPayload((await tao.mutate({ input }))?.data?.taoPhuLucHopDong),
    capNhatAsync: async (input: CapNhatPhuLucHopDongInput) =>
      moPayload((await capNhat.mutate({ input }))?.data?.capNhatPhuLucHopDong),
    xoaAsync: async (x: number, rv: string) => moPayload((await xoa.mutate({ input: id(x, rv) }))?.data?.xoaPhuLucHopDong),
    trinhDuyetAsync: async (x: number, rv: string) =>
      moPayload((await trinh.mutate({ input: id(x, rv) }))?.data?.trinhDuyetPhuLuc),
    duyetAsync: async (x: number, rv: string, yKien: string | null) =>
      moPayload((await duyet.mutate({ input: { ...id(x, rv), yKien } }))?.data?.duyetPhuLuc),
    traLaiAsync: async (x: number, rv: string, lyDo: string) =>
      moPayload((await traLai.mutate({ input: { ...id(x, rv), lyDo } }))?.data?.traLaiPhuLuc),
    thuHoiAsync: async (x: number, rv: string, lyDo: string) =>
      moPayload((await thuHoi.mutate({ input: { ...id(x, rv), lyDo } }))?.data?.thuHoiPhuLuc),
    huyAsync: async (x: number, rv: string, lyDo: string) =>
      moPayload((await huy.mutate({ input: { ...id(x, rv), lyDo } }))?.data?.huyPhuLuc),
    xacNhanDaKyAsync: async (x: number, rv: string, ngayKyThucTe: string, lichSuInId: number | null) =>
      moPayload((await ky.mutate({ input: { ...id(x, rv), ngayKyThucTe, lichSuInId } }))?.data?.xacNhanDaKyPhuLuc),
    kichHoatAsync: async (x: number, rv: string) =>
      moPayload((await kichHoat.mutate({ input: id(x, rv) }))?.data?.kichHoatPhuLuc),
    inTrinhKyAsync: async (phuLucId: number, mauVanBanId: number, nguoiKyDaiDienId: number, dinhDang: DinhDangIn) =>
      moPayload((await inTk.mutate({ input: { phuLucId, mauVanBanId, nguoiKyDaiDienId, dinhDang } }))?.data?.inTrinhKyPhuLuc),
  }
}

/** Chấm dứt HĐ thủ công (chỉ Chuyển chính thức / Khác – nghỉ việc phải qua QĐ thôi việc, BR-43). */
export function useChamDutHopDong() {
  const m = useMutation(ChamDutHopDongMutation, taoTuyChonNapLaiQueries(NAP_LAI_HOP_DONG))
  return {
    dangLuu: m.loading,
    chamDutAsync: async (input: ChamDutHopDongInput) => moPayload((await m.mutate({ input }))?.data?.chamDutHopDong),
  }
}
