import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  BaoCaoTuyenDungQuery,
  CapNhatPhieuNhuCauMutation,
  ChiTietPhieuNhuCauQuery,
  DanhSachPhieuNhuCauQuery,
  DongPhieuNhuCauMutation,
  DuyetPhieuNhuCauMutation,
  GuiPhieuNhuCauMutation,
  HuyPhieuNhuCauMutation,
  MoLaiPhieuNhuCauMutation,
  PhieuNhuCauDangTuyenQuery,
  TamDungPhieuNhuCauMutation,
  TaoPhieuNhuCauMutation,
  ThamDinhPhieuNhuCauMutation,
  TraLaiPhieuNhuCauMutation,
  TuChoiPhieuNhuCauMutation,
} from '@/graphql/tuyenDung'
import type { KetQuaThamDinh, TaoPhieuNhuCauTuyenDungInput, TrangThaiPhieuNhuCau } from '@/graphql/generated/graphql'
import { taoTuyChonNapLaiQueries } from '@/utils/apollo'
import { moPayload } from '@/utils/loi'
import { useTrangCursor, useTuKhoaTre } from '@/composables/useTrangCursor'

export const KICH_THUOC_TRANG_PHIEU = 25

/** Nhóm tab của danh sách phiếu (05 §3.8) – mỗi nhóm là một tập trạng thái; "cần tôi xử lý" do backend lọc theo vai trò. */
export type NhomPhieu = 'canToiXuLy' | 'dangTuyen' | 'nhap' | 'choXuLy' | 'daDong'
export const TRANG_THAI_THEO_NHOM: Readonly<Record<NhomPhieu, readonly TrangThaiPhieuNhuCau[] | null>> = {
  canToiXuLy: null,
  dangTuyen: ['DANG_TUYEN', 'TAM_DUNG'],
  nhap: ['NHAP'],
  choXuLy: ['CHO_THAM_DINH', 'CHO_DUYET'],
  daDong: ['HOAN_THANH', 'TU_CHOI', 'DA_HUY'],
}
export const DS_NHOM_PHIEU = Object.keys(TRANG_THAI_THEO_NHOM) as NhomPhieu[]

/** Tải lại sau khi phiếu đổi trạng thái (danh sách, chi tiết, ô chọn phiếu đang tuyển, báo cáo). */
const TUY_CHON_NAP_LAI = taoTuyChonNapLaiQueries([
  'DanhSachPhieuNhuCau', 'ChiTietPhieuNhuCau', 'PhieuNhuCauDangTuyen', 'BaoCaoTuyenDung',
])

export function useDanhSachPhieuNhuCau() {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const nhom = ref<NhomPhieu>('dangTuyen')
  const pageInfo = computed(() => result.value?.danhSachPhieuNhuCauTuyenDung?.pageInfo)
  const pager = useTrangCursor([daAp, nhom], pageInfo)

  const bien = computed(() => ({
    timKiem: daAp.value || null,
    trangThai: TRANG_THAI_THEO_NHOM[nhom.value] ? [...TRANG_THAI_THEO_NHOM[nhom.value]!] : null,
    canToiXuLy: nhom.value === 'canToiXuLy',
    first: KICH_THUOC_TRANG_PHIEU,
    after: pager.after.value,
  }))
  const { result, loading, error, refetch } = useQuery(DanhSachPhieuNhuCauQuery, bien, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachPhieuNhuCauTuyenDung?.nodes ?? [])
  const tongSo = computed(() => result.value?.danhSachPhieuNhuCauTuyenDung?.totalCount ?? 0)

  /** Số đếm cho từng nhóm (badge tab). */
  const soLuong = computed<Record<NhomPhieu, number>>(() => {
    const dem = result.value?.soLuongPhieuNhuCauTuyenDung
    const theo = (ds: readonly TrangThaiPhieuNhuCau[]) =>
      (dem?.theoTrangThai ?? []).filter((x) => ds.includes(x.trangThai)).reduce((a, x) => a + x.soLuong, 0)
    return {
      canToiXuLy: dem?.canToiXuLy ?? 0,
      dangTuyen: theo(TRANG_THAI_THEO_NHOM.dangTuyen!),
      nhap: theo(TRANG_THAI_THEO_NHOM.nhap!),
      choXuLy: theo(TRANG_THAI_THEO_NHOM.choXuLy!),
      daDong: theo(TRANG_THAI_THEO_NHOM.daDong!),
    }
  })
  return { tuKhoa, nhom, danhSach, tongSo, soLuong, loading, error, refetch, ...pager }
}
export type DanhSachPhieuNhuCau = ReturnType<typeof useDanhSachPhieuNhuCau>

export function useChiTietPhieuNhuCau(id: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(ChiTietPhieuNhuCauQuery, () => ({ id: toValue(id) }), {
    fetchPolicy: 'cache-and-network',
  })
  const phieu = computed(() => result.value?.chiTietPhieuNhuCauTuyenDung ?? null)
  return { phieu, loading, error, refetch }
}

/** Phiếu đang tuyển trong phạm vi – ô chọn phiếu (kanban, lập / sao chép hồ sơ). */
export function usePhieuDangTuyen(batTat: MaybeRefOrGetter<boolean> = true) {
  const { result, loading } = useQuery(PhieuNhuCauDangTuyenQuery, {}, () => ({ enabled: toValue(batTat), fetchPolicy: 'cache-and-network' as const }))
  const danhSach = computed(() => result.value?.phieuNhuCauDangTuyen ?? [])
  const luaChon = computed(() => danhSach.value.map((p) => ({
    value: p.id, label: `${p.soPhieu} – ${p.chucDanh.ten}`, moTa: `${p.boPhan.ten} · ${p.soDaTiepNhan}/${p.soLuong}`,
  })))
  return { danhSach, luaChon, loading }
}

export function useBaoCaoTuyenDung(tuNgay: MaybeRefOrGetter<string>, denNgay: MaybeRefOrGetter<string>) {
  const { result, loading, error } = useQuery(BaoCaoTuyenDungQuery, () => ({ tuNgay: toValue(tuNgay), denNgay: toValue(denNgay) }), () => ({
    enabled: !!toValue(tuNgay) && !!toValue(denNgay) && toValue(tuNgay) <= toValue(denNgay), fetchPolicy: 'cache-and-network' as const,
  }))
  const baoCao = computed(() => result.value?.baoCaoTuyenDung ?? null)
  return { baoCao, loading, error }
}

/** Hành động trên phiếu theo mã `hanhDongDuocPhep` của backend. */
export type HanhDongPhieu = 'GUI' | 'THAM_DINH_DAT' | 'TRA_LAI' | 'TU_CHOI' | 'DUYET' | 'TAM_DUNG' | 'MO_LAI' | 'DONG' | 'HUY'

/** Ghi phiếu – mọi hàm ném `LoiUngDung` (đã dịch theo mã thông báo). */
export function useGhiPhieuNhuCau() {
  const opt = TUY_CHON_NAP_LAI
  const tao = useMutation(TaoPhieuNhuCauMutation, opt)
  const capNhat = useMutation(CapNhatPhieuNhuCauMutation, opt)
  const gui = useMutation(GuiPhieuNhuCauMutation, opt)
  const thamDinh = useMutation(ThamDinhPhieuNhuCauMutation, opt)
  const duyet = useMutation(DuyetPhieuNhuCauMutation, opt)
  const tuChoi = useMutation(TuChoiPhieuNhuCauMutation, opt)
  const traLai = useMutation(TraLaiPhieuNhuCauMutation, opt)
  const tamDung = useMutation(TamDungPhieuNhuCauMutation, opt)
  const moLai = useMutation(MoLaiPhieuNhuCauMutation, opt)
  const dong = useMutation(DongPhieuNhuCauMutation, opt)
  const huy = useMutation(HuyPhieuNhuCauMutation, opt)
  const tatCa = [tao, capNhat, gui, thamDinh, duyet, tuChoi, traLai, tamDung, moLai, dong, huy]
  const dangLuu = computed(() => tatCa.some((m) => m.loading.value))

  /**
   * Chuyển trạng thái phiếu. Ở trạng thái "chờ thẩm định", trả lại / từ chối đi qua mutation thẩm định (HR);
   * ở "chờ duyệt" đi qua mutation của GM.
   */
  async function xuLyAsync(
    hanhDong: HanhDongPhieu, p: { id: number; rowVersion: string; trangThai: TrangThaiPhieuNhuCau }, yKien: string | null,
  ): Promise<{ trangThai: TrangThaiPhieuNhuCau }> {
    const co = { id: p.id, rowVersion: p.rowVersion, yKien }
    const thamDinhAsync = async (ketQua: KetQuaThamDinh) =>
      moPayload((await thamDinh.mutate({ input: { ...co, ketQua } }))?.data?.thamDinhPhieuNhuCauTuyenDung)
    const choThamDinh = p.trangThai === 'CHO_THAM_DINH'
    switch (hanhDong) {
      case 'GUI': return moPayload((await gui.mutate({ input: co }))?.data?.guiPhieuNhuCauTuyenDung)
      case 'THAM_DINH_DAT': return thamDinhAsync('DAT')
      case 'TRA_LAI': return choThamDinh ? thamDinhAsync('TRA_LAI')
        : moPayload((await traLai.mutate({ input: { ...co, yKien: yKien ?? '' } }))?.data?.traLaiPhieuNhuCauTuyenDung)
      case 'TU_CHOI': return choThamDinh ? thamDinhAsync('TU_CHOI')
        : moPayload((await tuChoi.mutate({ input: { ...co, yKien: yKien ?? '' } }))?.data?.tuChoiPhieuNhuCauTuyenDung)
      case 'DUYET': return moPayload((await duyet.mutate({ input: co }))?.data?.duyetPhieuNhuCauTuyenDung)
      case 'TAM_DUNG': return moPayload((await tamDung.mutate({ input: co }))?.data?.tamDungPhieuNhuCauTuyenDung)
      case 'MO_LAI': return moPayload((await moLai.mutate({ input: co }))?.data?.moLaiPhieuNhuCauTuyenDung)
      case 'DONG': return moPayload((await dong.mutate({ input: co }))?.data?.dongPhieuNhuCauTuyenDung)
      case 'HUY': return moPayload((await huy.mutate({ input: { ...co, yKien: yKien ?? '' } }))?.data?.huyPhieuNhuCauTuyenDung)
    }
  }

  return {
    dangLuu,
    xuLyAsync,
    taoAsync: async (input: TaoPhieuNhuCauTuyenDungInput) =>
      moPayload((await tao.mutate({ input }))?.data?.taoPhieuNhuCauTuyenDung),
    capNhatAsync: async (id: number, rowVersion: string, input: TaoPhieuNhuCauTuyenDungInput) =>
      moPayload((await capNhat.mutate({ input: { ...input, id, rowVersion } }))?.data?.capNhatPhieuNhuCauTuyenDung),
  }
}
