import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  AnDanhHoSoMutation,
  CapNhatHoSoMutation,
  CapNhatThongTinNhanViecMutation,
  ChiTietHoSoQuery,
  ChuyenTrangThaiHoSoMutation,
  DanhSachHoSoQuery,
  DeNghiChoDuyetQuery,
  KiemTraTrungUngVienQuery,
  LichPhongVanCuaToiQuery,
  SaoChepHoSoMutation,
  TaiLenTepHoSoMutation,
  TaoHoSoMutation,
  XoaTepHoSoMutation,
} from '@/graphql/hoSoTuyenDung'
import type {
  CapNhatHoSoTuyenDungInput,
  CapNhatThongTinNhanViecInput,
  LoaiTaiLieu,
  TaoHoSoTuyenDungInput,
  TrangThaiHoSoTuyenDung,
} from '@/graphql/generated/graphql'
import { taoTuyChonNapLaiQueries } from '@/utils/apollo'
import { moPayload } from '@/utils/loi'

/** Kanban tải một lần đủ hồ sơ của phiếu (backend cho tối đa 200). */
export const KICH_THUOC_KANBAN = 200

/** Tải lại sau khi hồ sơ đổi (kanban, chi tiết hồ sơ & phiếu, báo cáo). */
export const NAP_LAI_HO_SO = ['DanhSachHoSo', 'ChiTietHoSo', 'ChiTietPhieuNhuCau', 'DanhSachPhieuNhuCau', 'PhieuNhuCauDangTuyen', 'BaoCaoTuyenDung', 'LichPhongVanCuaToi', 'DeNghiChoDuyet']

export function useDanhSachHoSo(
  phieuNhuCauId: MaybeRefOrGetter<number | null>, timKiem: MaybeRefOrGetter<string>, batTat: MaybeRefOrGetter<boolean> = true,
) {
  const { result, loading, error, refetch } = useQuery(
    DanhSachHoSoQuery,
    () => ({ phieuNhuCauId: toValue(phieuNhuCauId), timKiem: toValue(timKiem) || null, first: KICH_THUOC_KANBAN }),
    () => ({ enabled: toValue(batTat), fetchPolicy: 'cache-and-network' as const }),
  )
  const danhSach = computed(() => result.value?.danhSachHoSoTuyenDung?.nodes ?? [])
  const tongSo = computed(() => result.value?.danhSachHoSoTuyenDung?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch }
}

export function useChiTietHoSo(id: MaybeRefOrGetter<number>, batTat: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error, refetch } = useQuery(ChiTietHoSoQuery, () => ({ id: toValue(id) }), () => ({
    enabled: toValue(batTat), fetchPolicy: 'cache-and-network' as const,
  }))
  const hoSo = computed(() => result.value?.chiTietHoSoTuyenDung ?? null)
  return { hoSo, loading, error, refetch }
}

/** BR-22 – gọi trước khi lưu (debounce ở form). Rỗng ⇒ không truy vấn. */
export function useKiemTraTrung(
  bien: MaybeRefOrGetter<{ soCCCD: string | null; soDienThoai: string | null; email: string | null; boQuaHoSoId: number | null }>,
) {
  const { result, loading } = useQuery(KiemTraTrungUngVienQuery, () => toValue(bien), () => {
    const b = toValue(bien)
    return { enabled: !!(b.soCCCD || b.soDienThoai || b.email), fetchPolicy: 'network-only' as const }
  })
  const ketQua = computed(() => result.value?.kiemTraTrungUngVien ?? null)
  return { ketQua, loading }
}

export function useLichPhongVanCuaToi(tuNgay: MaybeRefOrGetter<string | null>) {
  const { result, loading, error } = useQuery(LichPhongVanCuaToiQuery, () => ({ tuNgay: toValue(tuNgay) }), {
    fetchPolicy: 'cache-and-network',
  })
  const danhSach = computed(() => result.value?.lichPhongVanCuaToi ?? [])
  return { danhSach, loading, error }
}

export function useDeNghiChoDuyet(batTat: MaybeRefOrGetter<boolean>) {
  const { result, loading } = useQuery(DeNghiChoDuyetQuery, {}, () => ({ enabled: toValue(batTat), fetchPolicy: 'cache-and-network' as const }))
  const danhSach = computed(() => result.value?.deNghiTuyenDungChoDuyet ?? [])
  return { danhSach, loading }
}

/** Ghi hồ sơ, tệp – ném `LoiUngDung` khi lỗi. */
export function useGhiHoSo() {
  const opt = taoTuyChonNapLaiQueries(NAP_LAI_HO_SO)
  const tao = useMutation(TaoHoSoMutation, opt)
  const capNhat = useMutation(CapNhatHoSoMutation, opt)
  const chuyen = useMutation(ChuyenTrangThaiHoSoMutation, opt)
  const saoChep = useMutation(SaoChepHoSoMutation, opt)
  const nhanViec = useMutation(CapNhatThongTinNhanViecMutation, opt)
  const anDanh = useMutation(AnDanhHoSoMutation, opt)
  const taiTep = useMutation(TaiLenTepHoSoMutation, taoTuyChonNapLaiQueries(['ChiTietHoSo']))
  const xoaTep = useMutation(XoaTepHoSoMutation, taoTuyChonNapLaiQueries(['ChiTietHoSo']))
  const dangLuu = computed(() => [tao, capNhat, chuyen, saoChep, nhanViec, anDanh, taiTep, xoaTep].some((m) => m.loading.value))
  return {
    dangLuu,
    taoAsync: async (input: TaoHoSoTuyenDungInput) => moPayload((await tao.mutate({ input }))?.data?.taoHoSoTuyenDung),
    capNhatAsync: async (input: CapNhatHoSoTuyenDungInput) => moPayload((await capNhat.mutate({ input }))?.data?.capNhatHoSoTuyenDung),
    chuyenAsync: async (id: number, rowVersion: string, trangThaiMoi: TrangThaiHoSoTuyenDung, lyDoKhongTuyenId: number | null = null, ghiChu: string | null = null) =>
      moPayload((await chuyen.mutate({ input: { id, rowVersion, trangThaiMoi, lyDoKhongTuyenId, ghiChu } }))?.data?.chuyenTrangThaiHoSoTuyenDung),
    saoChepAsync: async (id: number, phieuNhuCauDichId: number) =>
      moPayload((await saoChep.mutate({ input: { id, phieuNhuCauDichId } }))?.data?.saoChepHoSoTuyenDung),
    nhanViecAsync: async (input: CapNhatThongTinNhanViecInput) =>
      moPayload((await nhanViec.mutate({ input }))?.data?.capNhatThongTinNhanViec),
    anDanhAsync: async (id: number) => moPayload((await anDanh.mutate({ input: { id } }))?.data?.anDanhHoSoTuyenDung),
    taiTepAsync: async (hoSoTuyenDungId: number, loai: LoaiTaiLieu, tep: File) =>
      moPayload((await taiTep.mutate({ input: { hoSoTuyenDungId, loai, tep } }))?.data?.taiLenTepHoSoTuyenDung),
    xoaTepAsync: async (id: number) => moPayload((await xoaTep.mutate({ input: { id } }))?.data?.xoaTepHoSoTuyenDung),
  }
}
