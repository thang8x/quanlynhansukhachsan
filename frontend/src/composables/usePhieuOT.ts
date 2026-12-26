import { computed, ref, toValue, watch, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import { DuyetNhieuDonMutation } from '@/graphql/donNghi'
import {
  ChiTietPhieuOTQuery, DanhSachPhieuOTQuery, DuyetPhieuOTMutation, HuyPhieuOTMutation, PhieuOTChoDuyetQuery, PhieuOTCuaToiQuery,
  QuyDoiOTSangNghiBuMutation, TaoPhieuOTMutation, TongHopGioOTQuery, TuChoiPhieuOTMutation, XacNhanGioOTMutation, XemTruocPhieuOTQuery,
} from '@/graphql/phieuOT'
import type {
  PhieuOtTomTatFieldsFragment, TaoPhieuOtInput, TrangThaiDon, XemTruocPhieuOtFieldsFragment, XemTruocPhieuOtInput,
} from '@/graphql/generated/graphql'
import { useTrangCursor, useTuKhoaTre } from '@/composables/useTrangCursor'
import { sangLocalTime } from '@/utils/formPhieuOT'
import { moPayload } from '@/utils/loi'

/** Phiếu tăng ca (đợt 4D – module-4/05 §3.4–§3.5). Lỗi nghiệp vụ của mutation ném `LoiUngDung`. */

export const KICH_THUOC_TRANG_OT = 25
const NAP_LAI = [
  'DanhSachPhieuOT', 'PhieuOTCuaToi', 'PhieuOTChoDuyet', 'ChiTietPhieuOT', 'TongHopGioOT', 'DashboardHangCho', 'SoDuNghiCuaToi',
  'TrangThaiKyDonTu',
]

export type PhieuTomTat = PhieuOtTomTatFieldsFragment
const laPhieu = (x: { __typename?: string } | PhieuTomTat | null): x is PhieuTomTat => x != null && 'ngayOT' in x

/** Danh sách phiếu OT trong phạm vi `DON.XEM` + bộ lọc. */
export function useDanhSachPhieuOT() {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const boPhanId = ref<number | null>(null)
  const trangThai = ref<TrangThaiDon | null>(null)
  const daXacNhanGio = ref<boolean | null>(null)
  const tuNgay = ref('')
  const denNgay = ref('')
  const pageInfo = computed(() => result.value?.danhSachPhieuOT?.pageInfo)
  const pager = useTrangCursor([daAp, boPhanId, trangThai, daXacNhanGio, tuNgay, denNgay], pageInfo)
  const { result, loading, error, refetch } = useQuery(DanhSachPhieuOTQuery, () => ({
    boPhanId: boPhanId.value, trangThai: trangThai.value ? [trangThai.value] : null, daXacNhanGio: daXacNhanGio.value,
    tuNgay: tuNgay.value || null, denNgay: denNgay.value || null, timKiem: daAp.value || null,
    first: KICH_THUOC_TRANG_OT, after: pager.after.value,
  }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<PhieuTomTat[]>(() => result.value?.danhSachPhieuOT?.nodes ?? [])
  const tongSo = computed(() => result.value?.danhSachPhieuOT?.totalCount ?? 0)
  return { tuKhoa, boPhanId, trangThai, daXacNhanGio, tuNgay, denNgay, danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Phiếu OT của chính tôi (tab "Tăng ca" trong Đơn của tôi). */
export function usePhieuOTCuaToi(nam: MaybeRefOrGetter<number | null>) {
  const pageInfo = computed(() => result.value?.donCuaToi?.pageInfo)
  const pager = useTrangCursor([() => toValue(nam)], pageInfo)
  const { result, loading, error, refetch } = useQuery(PhieuOTCuaToiQuery, () => ({
    nam: toValue(nam), first: KICH_THUOC_TRANG_OT, after: pager.after.value,
  }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<PhieuTomTat[]>(() => (result.value?.donCuaToi?.nodes ?? []).filter(laPhieu))
  const tongSo = computed(() => result.value?.donCuaToi?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Hộp duyệt – tab Tăng ca: phiếu đang chờ chính tôi duyệt. */
export function usePhieuOTChoDuyet(boPhanId: MaybeRefOrGetter<number | null>) {
  const pageInfo = computed(() => result.value?.donChoDuyet?.pageInfo)
  const pager = useTrangCursor([() => toValue(boPhanId)], pageInfo)
  const { result, loading, error, refetch } = useQuery(PhieuOTChoDuyetQuery, () => ({
    boPhanId: toValue(boPhanId), first: KICH_THUOC_TRANG_OT, after: pager.after.value,
  }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<PhieuTomTat[]>(() => (result.value?.donChoDuyet?.nodes ?? []).filter(laPhieu))
  const tongSo = computed(() => result.value?.donChoDuyet?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Chi tiết phiếu; id ≤ 0 ⇒ không truy vấn. `null` khi không tồn tại / ngoài phạm vi. */
export function useChiTietPhieuOT(id: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(
    ChiTietPhieuOTQuery, () => ({ id: toValue(id) }),
    () => ({ enabled: toValue(id) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const phieu = computed(() => result.value?.chiTietPhieuOT ?? null)
  return { phieu, loading, error, refetch }
}

/** Xem trước phân đoạn / trần theo từng NV, gọi lại sau 300 ms khi input đổi. Lỗi nằm trong `loi` của từng NV. */
export function useXemTruocPhieuOT(input: MaybeRefOrGetter<XemTruocPhieuOtInput | null>) {
  const bien = ref<XemTruocPhieuOtInput | null>(null)
  let hen: ReturnType<typeof setTimeout> | undefined
  watch(() => JSON.stringify(toValue(input)), () => {
    clearTimeout(hen)
    const gt = toValue(input)
    if (!gt) { bien.value = null; return }
    hen = setTimeout(() => (bien.value = gt), 300)
  }, { immediate: true })
  const { result, loading, error } = useQuery(
    XemTruocPhieuOTQuery, () => ({ input: bien.value ?? ({} as XemTruocPhieuOtInput) }),
    () => ({ enabled: bien.value !== null, fetchPolicy: 'network-only' as const }),
  )
  const xemTruoc = computed<XemTruocPhieuOtFieldsFragment[]>(() => (bien.value ? result.value?.xemTruocPhieuOT ?? [] : []))
  const dangTinh = computed(() => loading.value || JSON.stringify(toValue(input)) !== JSON.stringify(bien.value))
  return { xemTruoc, dangTinh, error }
}

/** Báo cáo giờ OT theo NV (tháng hoặc cả năm). */
export function useTongHopGioOT(nam: MaybeRefOrGetter<number>, thang: MaybeRefOrGetter<number | null>, boPhanId: MaybeRefOrGetter<number | null>) {
  const { result, loading, error, refetch } = useQuery(TongHopGioOTQuery, () => ({
    nam: toValue(nam), thang: toValue(thang), boPhanId: toValue(boPhanId),
  }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.tongHopGioOT ?? [])
  return { danhSach, loading, error, refetch }
}

/** Mọi thao tác ghi trên phiếu OT. */
export function useThaoTacPhieuOT() {
  const opts = { refetchQueries: NAP_LAI }
  const tao = useMutation(TaoPhieuOTMutation, opts)
  const duyet = useMutation(DuyetPhieuOTMutation, opts)
  const duyetNhieu = useMutation(DuyetNhieuDonMutation, opts)
  const tuChoi = useMutation(TuChoiPhieuOTMutation, opts)
  const huy = useMutation(HuyPhieuOTMutation, opts)
  const xacNhan = useMutation(XacNhanGioOTMutation, opts)
  const doiNghiBu = useMutation(QuyDoiOTSangNghiBuMutation, opts)
  const dangLuu = computed(() => [tao, duyet, duyetNhieu, tuChoi, huy, xacNhan, doiNghiBu].some((m) => m.loading.value))
  const coChu = (s: string) => s.trim() || null

  return {
    dangLuu,
    taoAsync: async (input: TaoPhieuOtInput) => moPayload((await tao.mutate({ input }))?.data?.taoPhieuOT),
    duyetAsync: async (id: number, rowVersion: string, yKien = '') =>
      moPayload((await duyet.mutate({ input: { id, rowVersion, yKien: coChu(yKien) } }))?.data?.duyetPhieuOT),
    duyetNhieuAsync: async (ds: { id: number; rowVersion: string }[], yKien = '') =>
      moPayload((await duyetNhieu.mutate({ input: { ds, yKien: coChu(yKien) } }))?.data?.duyetNhieuDon),
    tuChoiAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await tuChoi.mutate({ input: { id, rowVersion, lyDo: coChu(lyDo) } }))?.data?.tuChoiPhieuOT),
    huyAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await huy.mutate({ input: { id, rowVersion, lyDo: coChu(lyDo) } }))?.data?.huyPhieuOT),
    xacNhanGioAsync: async (id: number, rowVersion: string, gioBatDau: string, gioKetThuc: string, ghiChu = '') =>
      moPayload((await xacNhan.mutate({ input: {
        id, rowVersion, gioBatDauThucTe: sangLocalTime(gioBatDau), gioKetThucThucTe: sangLocalTime(gioKetThuc), ghiChu: coChu(ghiChu),
      } }))?.data?.xacNhanGioOT),
    doiNghiBuAsync: async (id: number, rowVersion: string) =>
      moPayload((await doiNghiBu.mutate({ input: { id, rowVersion } }))?.data?.quyDoiOTSangNghiBu),
  }
}
