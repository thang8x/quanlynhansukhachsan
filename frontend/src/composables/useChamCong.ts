import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  BangChamCongNgayQuery,
  ChiTietNgayCongQuery,
  CongCuaToiQuery,
  DuyetGiaiTrinhMutation,
  GiaiTrinhChoDuyetQuery,
  GiaiTrinhCuaToiQuery,
  GoiYGioOTQuery,
  GuiGiaiTrinhMutation,
  HuyGiaiTrinhMutation,
  ImportLogChamCongMutation,
  LichSuImportQuery,
  NhapChamCongThuCongMutation,
  TepMauImportChamCongQuery,
  TinhLaiNgayCongMutation,
  TuChoiGiaiTrinhMutation,
} from '@/graphql/chamCong'
import type { DonGiaiTrinhFieldsFragment, TrangThaiNgayCong } from '@/graphql/generated/graphql'
import { moPayload } from '@/utils/loi'

/** Chấm công & giải trình – đợt 5C (module-5/04 §2.3, §5). Lỗi nghiệp vụ ném `LoiUngDung`. */

export interface BienBangNgay {
  ngay: string
  boPhanId: number | null
  trangThai: TrangThaiNgayCong[]
  timKiem: string
}

export function useBangChamCongNgay(bien: MaybeRefOrGetter<BienBangNgay>) {
  const { result, loading, error, refetch } = useQuery(BangChamCongNgayQuery, () => {
    const b = toValue(bien)
    return { ngay: b.ngay, boPhanId: b.boPhanId, trangThai: b.trangThai.length ? b.trangThai : null, timKiem: b.timKiem || null }
  }, { fetchPolicy: 'cache-and-network' })
  const bang = computed(() => result.value?.bangChamCongNgay ?? null)
  return { bang, loading, error, refetch }
}

/** Chi tiết ngày công kèm log – id ≤ 0 ⇒ không truy vấn. */
export function useChiTietNgayCong(id: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(ChiTietNgayCongQuery, () => ({ id: toValue(id) }),
    () => ({ enabled: toValue(id) > 0, fetchPolicy: 'cache-and-network' as const }))
  const ngayCong = computed(() => result.value?.chiTietNgayCong ?? null)
  return { ngayCong, loading, error, refetch }
}

export function useCongCuaToi(nam: MaybeRefOrGetter<number>, thang: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(CongCuaToiQuery,
    () => ({ nam: toValue(nam), thang: toValue(thang) }), { fetchPolicy: 'cache-and-network' })
  const cong = computed(() => result.value?.congCuaToi ?? null)
  return { cong, loading, error, refetch }
}

export function useLichSuImport(tuNgay: MaybeRefOrGetter<string>, denNgay: MaybeRefOrGetter<string>) {
  const { result, loading, error, refetch } = useQuery(LichSuImportQuery,
    () => ({ tuNgay: toValue(tuNgay), denNgay: toValue(denNgay) }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachLichSuImport ?? [])
  return { danhSach, loading, error, refetch }
}

/** Tệp mẫu import – gọi theo yêu cầu (link tải có hạn). */
export function useTepMauImport() {
  const { client } = useApolloClient()
  return async () => (await client.query({ query: TepMauImportChamCongQuery, fetchPolicy: 'network-only' })).data.tepMauImportChamCong
}

/** Gợi ý giờ OT thực tế – id ≤ 0 ⇒ không truy vấn. */
export function useGoiYGioOT(phieuOTId: MaybeRefOrGetter<number>) {
  const { result, loading } = useQuery(GoiYGioOTQuery, () => ({ phieuOTId: toValue(phieuOTId) }),
    () => ({ enabled: toValue(phieuOTId) > 0, fetchPolicy: 'network-only' as const }))
  const goiY = computed(() => result.value?.goiYGioOT ?? null)
  return { goiY, loading }
}

const laGiaiTrinh = (x: object | null): x is DonGiaiTrinhFieldsFragment => x != null && 'ngayCongId' in x

export function useGiaiTrinhChoDuyet(boPhanId: MaybeRefOrGetter<number | null>) {
  const { result, loading, error, refetch } = useQuery(GiaiTrinhChoDuyetQuery, () => ({ boPhanId: toValue(boPhanId) }),
    { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => (result.value?.donChoDuyet?.nodes ?? []).filter(laGiaiTrinh))
  const tongSo = computed(() => result.value?.donChoDuyet?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch }
}

export function useGiaiTrinhCuaToi() {
  const { result, loading, error } = useQuery(GiaiTrinhCuaToiQuery, null, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => (result.value?.donCuaToi?.nodes ?? []).filter(laGiaiTrinh))
  return { danhSach, loading, error }
}

const NAP_NGAY = { refetchQueries: ['BangChamCongNgay', 'ChiTietNgayCong', 'CongCuaToi'] }
const NAP_GIAI_TRINH = { refetchQueries: ['GiaiTrinhChoDuyet', 'GiaiTrinhCuaToi', 'CongCuaToi', 'ChiTietNgayCong', 'BangChamCongNgay'] }

/** Ghi chấm công: import, nhập tay, tính lại. */
export function useGhiChamCong() {
  const imp = useMutation(ImportLogChamCongMutation, { refetchQueries: ['LichSuImportChamCong', 'BangChamCongNgay'] })
  const nhap = useMutation(NhapChamCongThuCongMutation, NAP_NGAY)
  const tinhLai = useMutation(TinhLaiNgayCongMutation, NAP_NGAY)
  const dangLuu = computed(() => [imp, nhap, tinhLai].some((m) => m.loading.value))
  return {
    dangLuu,
    importAsync: async (tep: File) => moPayload((await imp.mutate({ input: { tep } }))?.data?.importLogChamCong),
    nhapTayAsync: async (nhanVienId: number, ngay: string, gioVao: string | null, gioRa: string | null, lyDo: string) =>
      moPayload((await nhap.mutate({ input: { nhanVienId, ngay, gioVao, gioRa, lyDo } }))?.data?.nhapChamCongThuCong),
    tinhLaiAsync: async (boPhanId: number | null, tuNgay: string, denNgay: string) =>
      moPayload((await tinhLai.mutate({ input: { boPhanId, tuNgay, denNgay } }))?.data?.tinhLaiNgayCong),
  }
}

/** Thao tác giải trình: NV gửi / hủy, TBP duyệt / từ chối. */
export function useThaoTacGiaiTrinh() {
  const gui = useMutation(GuiGiaiTrinhMutation, NAP_GIAI_TRINH)
  const duyet = useMutation(DuyetGiaiTrinhMutation, NAP_GIAI_TRINH)
  const tuChoi = useMutation(TuChoiGiaiTrinhMutation, NAP_GIAI_TRINH)
  const huy = useMutation(HuyGiaiTrinhMutation, NAP_GIAI_TRINH)
  const dangLuu = computed(() => [gui, duyet, tuChoi, huy].some((m) => m.loading.value))
  return {
    dangLuu,
    guiAsync: async (ngayCongId: number, gioVaoDeNghi: string | null, gioRaDeNghi: string | null, lyDo: string) =>
      moPayload((await gui.mutate({ input: { ngayCongId, gioVaoDeNghi, gioRaDeNghi, lyDo } }))?.data?.guiGiaiTrinhChamCong),
    duyetAsync: async (id: number, rowVersion: string, yKien: string | null) =>
      moPayload((await duyet.mutate({ input: { id, rowVersion, yKien } }))?.data?.duyetGiaiTrinh),
    tuChoiAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await tuChoi.mutate({ input: { id, rowVersion, lyDo } }))?.data?.tuChoiGiaiTrinh),
    huyAsync: async (id: number, rowVersion: string) => moPayload((await huy.mutate({ input: { id, rowVersion } }))?.data?.huyGiaiTrinh),
  }
}
