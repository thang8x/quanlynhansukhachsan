import { computed, ref, toValue, watch, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  BoSungGiayToDonMutation, ChiTietDonNghiQuery, DanhSachDonNghiQuery, DoiThoiGianDonNghiMutation, DonChoDuyetQuery,
  DonCuaToiQuery, DuyetDonMutation, DuyetNhieuDonMutation, GuiDonNghiPhepMutation, HuyDonMutation, RutNganDonNghiMutation,
  TinhSoNgayNghiQuery, TuChoiDonMutation,
} from '@/graphql/donNghi'
import type {
  DoiThoiGianDonNghiInput, DonNghiTomTatFieldsFragment, DonViNghi, GuiDonNghiPhepInput, RutNganDonNghiInput, TinhSoNgayNghiInput,
  TrangThaiDon, XemTruocDonNghiFieldsFragment,
} from '@/graphql/generated/graphql'
import type { KhoangDon } from '@/utils/keoThaDon'
import { useTrangCursor, useTuKhoaTre } from '@/composables/useTrangCursor'
import { moPayload } from '@/utils/loi'

/** Đơn nghỉ & duyệt (đợt 4C – module-4/05 §3.1–§3.3, §3.11). Lỗi nghiệp vụ ném `LoiUngDung`. */

export const KICH_THUOC_TRANG_DON = 25

/** Sau mỗi thao tác: danh sách, đơn của tôi, hàng chờ, chi tiết, lịch, số dư, Dashboard. */
const NAP_LAI = [
  'DanhSachDonNghi', 'DonCuaToi', 'DonChoDuyet', 'ChiTietDonNghi', 'LichNghiPhep',
  'SoDuNghiCuaToi', 'SoDuNghiNhanVien', 'DanhSachSoDuNghi', 'DashboardHangCho',
]

export type DonTomTat = DonNghiTomTatFieldsFragment
/** Xử lý lỗi thao tác do thanh thao tác truyền cho các hộp thoại con (xung đột phiên bản ⇒ tải lại). */
export type XuLyLoi = (e: unknown, datLoi?: (m: string) => void) => void
const laDonNghi = (x: { __typename?: string } | DonTomTat | null): x is DonTomTat => x != null && 'tuNgay' in x

/** Danh sách đơn nghỉ trong phạm vi `DON.XEM` + bộ lọc. */
export function useDanhSachDonNghi() {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const boPhanId = ref<number | null>(null)
  const loaiNghiPhepId = ref<number | null>(null)
  const trangThai = ref<TrangThaiDon | null>(null)
  const tuNgay = ref('')
  const denNgay = ref('')
  const pageInfo = computed(() => result.value?.danhSachDonNghi?.pageInfo)
  const pager = useTrangCursor([daAp, boPhanId, loaiNghiPhepId, trangThai, tuNgay, denNgay], pageInfo)
  const { result, loading, error, refetch } = useQuery(DanhSachDonNghiQuery, () => ({
    boPhanId: boPhanId.value, loaiNghiPhepId: loaiNghiPhepId.value, trangThai: trangThai.value ? [trangThai.value] : null,
    tuNgay: tuNgay.value || null, denNgay: denNgay.value || null, timKiem: daAp.value || null,
    first: KICH_THUOC_TRANG_DON, after: pager.after.value,
  }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<DonTomTat[]>(() => result.value?.danhSachDonNghi?.nodes ?? [])
  const tongSo = computed(() => result.value?.danhSachDonNghi?.totalCount ?? 0)
  return { tuKhoa, boPhanId, loaiNghiPhepId, trangThai, tuNgay, denNgay, danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Đơn nghỉ của chính tôi (tab "Đơn nghỉ" trong Đơn của tôi). */
export function useDonCuaToi(nam: MaybeRefOrGetter<number | null>) {
  const pageInfo = computed(() => result.value?.donCuaToi?.pageInfo)
  const pager = useTrangCursor([() => toValue(nam)], pageInfo)
  const { result, loading, error, refetch } = useQuery(DonCuaToiQuery, () => ({
    nam: toValue(nam), first: KICH_THUOC_TRANG_DON, after: pager.after.value,
  }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<DonTomTat[]>(() => (result.value?.donCuaToi?.nodes ?? []).filter(laDonNghi))
  const tongSo = computed(() => result.value?.donCuaToi?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Hộp duyệt: đơn đang chờ chính tôi duyệt (BE lọc theo `thaoTac.duyet`). */
export function useDonChoDuyet() {
  const boPhanId = ref<number | null>(null)
  const pageInfo = computed(() => result.value?.donChoDuyet?.pageInfo)
  const pager = useTrangCursor([boPhanId], pageInfo)
  const { result, loading, error, refetch } = useQuery(DonChoDuyetQuery, () => ({
    boPhanId: boPhanId.value, first: KICH_THUOC_TRANG_DON, after: pager.after.value,
  }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<DonTomTat[]>(() => (result.value?.donChoDuyet?.nodes ?? []).filter(laDonNghi))
  const tongSo = computed(() => result.value?.donChoDuyet?.totalCount ?? 0)
  return { boPhanId, danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Chi tiết đơn; id ≤ 0 ⇒ không truy vấn. `null` khi không tồn tại / ngoài phạm vi. */
export function useChiTietDonNghi(id: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(
    ChiTietDonNghiQuery, () => ({ id: toValue(id) }),
    () => ({ enabled: toValue(id) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const don = computed(() => result.value?.chiTietDonNghi ?? null)
  return { don, loading, error, refetch }
}

/**
 * Xem trước số ngày (`tinhSoNgayNghi`), gọi lại sau 300 ms khi input đổi. `input` null ⇒ chưa đủ dữ liệu.
 * Lỗi nghiệp vụ nằm trong `xemTruoc.loi` (không ném).
 */
export function useXemTruocDonNghi(input: MaybeRefOrGetter<TinhSoNgayNghiInput | null>) {
  const bien = ref<TinhSoNgayNghiInput | null>(null)
  let hen: ReturnType<typeof setTimeout> | undefined
  watch(() => JSON.stringify(toValue(input)), () => {
    clearTimeout(hen)
    const gt = toValue(input)
    if (!gt) { bien.value = null; return }
    hen = setTimeout(() => (bien.value = gt), 300)
  }, { immediate: true })
  const { result, loading, error } = useQuery(
    TinhSoNgayNghiQuery, () => ({ input: bien.value ?? ({} as TinhSoNgayNghiInput) }),
    () => ({ enabled: bien.value !== null, fetchPolicy: 'network-only' as const }),
  )
  const xemTruoc = computed<XemTruocDonNghiFieldsFragment | null>(() => (bien.value ? result.value?.tinhSoNgayNghi ?? null : null))
  const dangTinh = computed(() => loading.value || JSON.stringify(toValue(input)) !== JSON.stringify(bien.value))
  return { xemTruoc, dangTinh, error }
}

/** Mọi thao tác ghi trên đơn nghỉ. */
export function useThaoTacDon() {
  const opts = { refetchQueries: NAP_LAI }
  const gui = useMutation(GuiDonNghiPhepMutation, opts)
  const duyet = useMutation(DuyetDonMutation, opts)
  const duyetNhieu = useMutation(DuyetNhieuDonMutation, opts)
  const tuChoi = useMutation(TuChoiDonMutation, opts)
  const huy = useMutation(HuyDonMutation, opts)
  const rutNgan = useMutation(RutNganDonNghiMutation, opts)
  const doiThoiGian = useMutation(DoiThoiGianDonNghiMutation, opts)
  const boSung = useMutation(BoSungGiayToDonMutation, opts)
  const dangLuu = computed(() => [gui, duyet, duyetNhieu, tuChoi, huy, rutNgan, doiThoiGian, boSung].some((m) => m.loading.value))
  const coLyDo = (lyDo: string) => lyDo.trim() || null

  return {
    dangLuu,
    guiAsync: async (input: GuiDonNghiPhepInput) => moPayload((await gui.mutate({ input }))?.data?.guiDonNghiPhep),
    duyetAsync: async (id: number, rowVersion: string, yKien = '') =>
      moPayload((await duyet.mutate({ input: { id, rowVersion, yKien: coLyDo(yKien) } }))?.data?.duyetDon),
    duyetNhieuAsync: async (ds: { id: number; rowVersion: string }[], yKien = '') =>
      moPayload((await duyetNhieu.mutate({ input: { ds, yKien: coLyDo(yKien) } }))?.data?.duyetNhieuDon),
    tuChoiAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await tuChoi.mutate({ input: { id, rowVersion, lyDo: coLyDo(lyDo) } }))?.data?.tuChoiDon),
    huyAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await huy.mutate({ input: { id, rowVersion, lyDo: coLyDo(lyDo) } }))?.data?.huyDon),
    rutNganAsync: async (input: RutNganDonNghiInput) => moPayload((await rutNgan.mutate({ input }))?.data?.rutNganDonNghi),
    doiThoiGianAsync: async (input: DoiThoiGianDonNghiInput) =>
      moPayload((await doiThoiGian.mutate({ input }))?.data?.doiThoiGianDonNghi),
    boSungAsync: async (donTuId: number, rowVersion: string, taiLieu: File) =>
      moPayload((await boSung.mutate({ input: { donTuId, rowVersion, taiLieu } }))?.data?.boSungGiayToDon),
  }
}

/** Hình dạng tối thiểu để đổi thời gian – khớp cả `DonNghiTomTatFields` lẫn đơn trên lịch (`DonTrenLich`). */
export interface DonDoiThoiGian extends KhoangDon {
  id: number
  rowVersion: string
  soGio?: number | null
  trangThai: TrangThaiDon
  nhanVien?: { id: number }
  loaiNghiPhep: { id: number; ten: string; donViToiThieu: DonViNghi }
}
