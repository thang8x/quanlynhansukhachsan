import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapNhatLoaiPhuCapMutation,
  CapNhatLuongToiThieuVungMutation,
  CapNhatNguoiKyDaiDienMutation,
  CapNhatThongTinDonViMutation,
  DanhSachLoaiPhuCapQuery,
  DanhSachLuongToiThieuVungQuery,
  DanhSachNguoiKyDaiDienQuery,
  DatNguoiKyMacDinhMutation,
  DoiTrangThaiLoaiPhuCapMutation,
  DoiTrangThaiNguoiKyMutation,
  TaoLoaiPhuCapMutation,
  TaoNguoiKyDaiDienMutation,
  ThemLuongToiThieuVungMutation,
  ThongTinDonViQuery,
} from '@/graphql/cauHinhHopDong'
import type {
  CapNhatLoaiPhuCapInput,
  CapNhatLuongToiThieuVungInput,
  CapNhatNguoiKyDaiDienInput,
  CapNhatThongTinDonViInput,
  LoaiPhuCapFieldsFragment,
  LuongToiThieuVungFieldsFragment,
  NguoiKyDaiDienFieldsFragment,
  TaoLoaiPhuCapInput,
  TaoNguoiKyDaiDienInput,
  ThemLuongToiThieuVungInput,
} from '@/graphql/generated/graphql'
import { moPayload } from '@/utils/loi'

/** Cấu hình nền tảng hợp đồng (đợt 3A): đọc danh sách + mọi thao tác ghi; lỗi nghiệp vụ ném `LoiUngDung`. */

export function useLoaiPhuCap(dangHoatDong: MaybeRefOrGetter<boolean | null> = null, batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(
    DanhSachLoaiPhuCapQuery, () => ({ dangHoatDong: toValue(dangHoatDong) }), () => ({ enabled: toValue(batDau) }),
  )
  const danhSach = computed<LoaiPhuCapFieldsFragment[]>(() => result.value?.danhSachLoaiPhuCap ?? [])
  return { danhSach, loading, error, refetch }
}

export function useNguoiKyDaiDien(batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(
    DanhSachNguoiKyDaiDienQuery, () => ({ conHieuLucNgay: null }), () => ({ enabled: toValue(batDau) }),
  )
  const danhSach = computed<NguoiKyDaiDienFieldsFragment[]>(() => result.value?.danhSachNguoiKyDaiDien ?? [])
  return { danhSach, loading, error, refetch }
}

export function useThongTinDonVi(batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(ThongTinDonViQuery, {}, () => ({ enabled: toValue(batDau) }))
  const donVi = computed(() => result.value?.thongTinDonVi ?? null)
  return { donVi, loading, error, refetch }
}

export function useLuongToiThieuVung(batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(DanhSachLuongToiThieuVungQuery, {}, () => ({ enabled: toValue(batDau) }))
  const danhSach = computed<LuongToiThieuVungFieldsFragment[]>(() => result.value?.danhSachLuongToiThieuVung ?? [])
  return { danhSach, loading, error, refetch }
}

const NAP_PHU_CAP = { refetchQueries: ['DanhSachLoaiPhuCap'] }
const NAP_NGUOI_KY = { refetchQueries: ['DanhSachNguoiKyDaiDien'] }
const NAP_LTTV = { refetchQueries: ['DanhSachLuongToiThieuVung'] }

/** Mọi thao tác ghi của màn Cấu hình hợp đồng. */
export function useGhiCauHinhHopDong() {
  const taoPc = useMutation(TaoLoaiPhuCapMutation, NAP_PHU_CAP)
  const suaPc = useMutation(CapNhatLoaiPhuCapMutation, NAP_PHU_CAP)
  const doiPc = useMutation(DoiTrangThaiLoaiPhuCapMutation, NAP_PHU_CAP)
  const taoNk = useMutation(TaoNguoiKyDaiDienMutation, NAP_NGUOI_KY)
  const suaNk = useMutation(CapNhatNguoiKyDaiDienMutation, NAP_NGUOI_KY)
  const macDinhNk = useMutation(DatNguoiKyMacDinhMutation, NAP_NGUOI_KY)
  const doiNk = useMutation(DoiTrangThaiNguoiKyMutation, NAP_NGUOI_KY)
  const suaDv = useMutation(CapNhatThongTinDonViMutation)
  const themLt = useMutation(ThemLuongToiThieuVungMutation, NAP_LTTV)
  const suaLt = useMutation(CapNhatLuongToiThieuVungMutation, NAP_LTTV)

  const tatCa = [taoPc, suaPc, doiPc, taoNk, suaNk, macDinhNk, doiNk, suaDv, themLt, suaLt]
  const dangLuu = computed(() => tatCa.some((m) => m.loading.value))

  return {
    dangLuu,
    taoLoaiPhuCapAsync: async (input: TaoLoaiPhuCapInput) => moPayload((await taoPc.mutate({ input }))?.data?.taoLoaiPhuCap),
    capNhatLoaiPhuCapAsync: async (input: CapNhatLoaiPhuCapInput) =>
      moPayload((await suaPc.mutate({ input }))?.data?.capNhatLoaiPhuCap),
    doiTrangThaiLoaiPhuCapAsync: async (id: number, rowVersion: string, dangHoatDong: boolean) =>
      moPayload((await doiPc.mutate({ input: { id, rowVersion, dangHoatDong } }))?.data?.doiTrangThaiLoaiPhuCap),
    taoNguoiKyAsync: async (input: TaoNguoiKyDaiDienInput) =>
      moPayload((await taoNk.mutate({ input }))?.data?.taoNguoiKyDaiDien),
    capNhatNguoiKyAsync: async (input: CapNhatNguoiKyDaiDienInput) =>
      moPayload((await suaNk.mutate({ input }))?.data?.capNhatNguoiKyDaiDien),
    datNguoiKyMacDinhAsync: async (id: number, rowVersion: string) =>
      moPayload((await macDinhNk.mutate({ input: { id, rowVersion } }))?.data?.datNguoiKyMacDinh),
    doiTrangThaiNguoiKyAsync: async (id: number, rowVersion: string, dangHoatDong: boolean) =>
      moPayload((await doiNk.mutate({ input: { id, rowVersion, dangHoatDong } }))?.data?.doiTrangThaiNguoiKy),
    capNhatThongTinDonViAsync: async (input: CapNhatThongTinDonViInput) =>
      moPayload((await suaDv.mutate({ input }))?.data?.capNhatThongTinDonVi),
    themLuongToiThieuVungAsync: async (input: ThemLuongToiThieuVungInput) =>
      moPayload((await themLt.mutate({ input }))?.data?.themLuongToiThieuVung),
    capNhatLuongToiThieuVungAsync: async (input: CapNhatLuongToiThieuVungInput) =>
      moPayload((await suaLt.mutate({ input }))?.data?.capNhatLuongToiThieuVung),
  }
}
