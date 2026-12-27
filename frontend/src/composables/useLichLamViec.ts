import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  CongBoLichMutation,
  DeNghiDoiCaMutation,
  DoiCaChoDuyetQuery,
  DoiCaChoToiDongYQuery,
  DoiCaCuaToiQuery,
  DongYDoiCaMutation,
  DuyetDoiCaMutation,
  HuyDoiCaMutation,
  LichCuaToiQuery,
  NhomLaoDongCuaToiQuery,
  LuoiLichQuery,
  PhanCaNhanVienMutation,
  PhanCaTuDongMutation,
  XemTruocPhanCaTuDongQuery,
  SinhLichHanhChinhMutation,
  SinhLichTheoMauMutation,
  TuChoiDoiCaMutation,
  TuChoiNhanCaMutation,
  UngVienDoiCaQuery,
  XemTruocSinhLichQuery,
} from '@/graphql/lichLamViec'
import type {
  DeNghiDoiCaInput,
  DonDoiCaFieldsFragment,
  OLichFieldsFragment,
  OLichInput,
  PhanCaTuDongInput,
  SinhLichInput,
  SinhLichTheoMauInput,
} from '@/graphql/generated/graphql'
import { moPayload } from '@/utils/loi'

/** Lịch làm việc & đổi ca – đợt 5B (module-5/04 §2.2, §4). Lỗi nghiệp vụ ném `LoiUngDung`. */

export interface BienLuoi {
  boPhanId: number | null
  tuNgay: string
  denNgay: string
  kipId: number | null
  timKiem: string
}

export function useLuoiLich(bien: MaybeRefOrGetter<BienLuoi>) {
  const { result, loading, error, refetch } = useQuery(LuoiLichQuery, () => {
    const b = toValue(bien)
    return { boPhanId: b.boPhanId ?? 0, tuNgay: b.tuNgay, denNgay: b.denNgay, kipId: b.kipId, timKiem: b.timKiem || null }
  }, () => ({ enabled: toValue(bien).boPhanId !== null, fetchPolicy: 'cache-and-network' as const }))
  const luoi = computed(() => result.value?.lichLamViecBoPhan ?? null)
  return { luoi, loading, error, refetch }
}

/** Xem trước sinh lịch – chỉ chạy khi `input` khác null. */
export function useXemTruocSinhLich(input: MaybeRefOrGetter<SinhLichInput | null>) {
  const { result, loading, error } = useQuery(XemTruocSinhLichQuery, () => ({ input: toValue(input) ?? DUMMY }),
    () => ({ enabled: toValue(input) !== null, fetchPolicy: 'network-only' as const }))
  const ketQua = computed(() => result.value?.xemTruocSinhLich ?? null)
  return { ketQua, loading, error }
}
/** Xem trước phân ca tự động (5F.2) – chỉ chạy khi `input` khác null (người dùng bấm “Tính đề xuất”). */
export function useXemTruocPhanCaTuDong(input: MaybeRefOrGetter<PhanCaTuDongInput | null>) {
  const { result, loading, error } = useQuery(XemTruocPhanCaTuDongQuery, () => {
    const i = toValue(input) ?? DUMMY_TD
    return { boPhanId: i.boPhanId, tuNgay: i.tuNgay, denNgay: i.denNgay, dungKipLamNen: i.dungKipLamNen ?? true, ghiDeNhapTuDong: i.ghiDeNhapTuDong ?? true }
  }, () => ({ enabled: toValue(input) !== null, fetchPolicy: 'network-only' as const }))
  const ketQua = computed(() => result.value?.xemTruocPhanCaTuDong ?? null)
  return { ketQua, loading, error }
}
const DUMMY_TD: PhanCaTuDongInput = { boPhanId: 0, tuNgay: '2000-01-01', denNgay: '2000-01-01' }

const DUMMY: SinhLichInput = { boPhanId: 0, tuNgay: '2000-01-01', denNgay: '2000-01-01', ghiDeNhap: false }

export function useLichCuaToi(tuNgay: MaybeRefOrGetter<string>, denNgay: MaybeRefOrGetter<string>) {
  const { result, loading, error, refetch } = useQuery(LichCuaToiQuery,
    () => ({ tuNgay: toValue(tuNgay), denNgay: toValue(denNgay) }), { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<OLichFieldsFragment[]>(() => result.value?.lichCuaToi ?? [])
  return { danhSach, loading, error, refetch }
}

/** `laBo` = NV khối hành chính – không có thao tác đổi / nhường ca (E8045). */
export function useLaKhoiHanhChinh() {
  const { result } = useQuery(NhomLaoDongCuaToiQuery, null, { fetchPolicy: 'cache-first' })
  return computed(() => result.value?.hoSoCuaToi?.nhomLaoDong === 'BO')
}

export function useDoiCaChoToiDongY() {
  const { result, loading, refetch } = useQuery(DoiCaChoToiDongYQuery, null, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed<DonDoiCaFieldsFragment[]>(() => result.value?.doiCaChoToiDongY ?? [])
  return { danhSach, loading, refetch }
}

const laDoiCa = (x: object | DonDoiCaFieldsFragment | null): x is DonDoiCaFieldsFragment => x != null && 'laNhuongCa' in x

export function useDoiCaChoDuyet(boPhanId: MaybeRefOrGetter<number | null>) {
  const { result, loading, error, refetch } = useQuery(DoiCaChoDuyetQuery, () => ({ boPhanId: toValue(boPhanId) }),
    { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => (result.value?.donChoDuyet?.nodes ?? []).filter(laDoiCa))
  const tongSo = computed(() => result.value?.donChoDuyet?.totalCount ?? 0)
  return { danhSach, tongSo, loading, error, refetch }
}

export function useDoiCaCuaToi() {
  const { result, loading, error } = useQuery(DoiCaCuaToiQuery, null, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => (result.value?.donCuaToi?.nodes ?? []).filter(laDoiCa))
  return { danhSach, loading, error }
}

const NAP_LUOI = { refetchQueries: ['LuoiLich', 'LichCuaToi'] }
const NAP_DOI_CA = { refetchQueries: ['DoiCaChoToiDongY', 'DoiCaChoDuyet', 'DoiCaCuaToi', 'LichCuaToi', 'LuoiLich'] }

/** Ghi lịch: sinh theo mẫu, sinh HC, phân ca theo lô, công bố. */
export function useGhiLich() {
  const sinh = useMutation(SinhLichTheoMauMutation, NAP_LUOI)
  const sinhHc = useMutation(SinhLichHanhChinhMutation, NAP_LUOI)
  const phan = useMutation(PhanCaNhanVienMutation, NAP_LUOI)
  const congBo = useMutation(CongBoLichMutation, NAP_LUOI)
  const tuDong = useMutation(PhanCaTuDongMutation, NAP_LUOI)
  const dangLuu = computed(() => [sinh, sinhHc, phan, congBo, tuDong].some((m) => m.loading.value))
  return {
    dangLuu,
    sinhTheoMauAsync: async (input: SinhLichTheoMauInput) => moPayload((await sinh.mutate({ input }))?.data?.sinhLichTheoMau),
    sinhHanhChinhAsync: async (tuNgay: string, denNgay: string, boPhanId: number | null) =>
      moPayload((await sinhHc.mutate({ input: { tuNgay, denNgay, boPhanId } }))?.data?.sinhLichHanhChinh),
    phanCaAsync: async (o: OLichInput[], lyDo: string | null) =>
      moPayload((await phan.mutate({ input: { o, lyDo } }))?.data?.phanCaNhanVien),
    congBoAsync: async (boPhanId: number, tuNgay: string, denNgay: string, xacNhanCanhBao: boolean) =>
      moPayload((await congBo.mutate({ input: { boPhanId, tuNgay, denNgay, xacNhanCanhBao } }))?.data?.congBoLich),
    phanCaTuDongAsync: async (input: PhanCaTuDongInput) => moPayload((await tuDong.mutate({ input }))?.data?.phanCaTuDong),
  }
}

/** Mọi thao tác đơn đổi ca (A gửi / hủy, B đồng ý / từ chối, TBP duyệt / từ chối). */
export function useThaoTacDoiCa() {
  const gui = useMutation(DeNghiDoiCaMutation, NAP_DOI_CA)
  const dongY = useMutation(DongYDoiCaMutation, NAP_DOI_CA)
  const tuChoiNhan = useMutation(TuChoiNhanCaMutation, NAP_DOI_CA)
  const duyet = useMutation(DuyetDoiCaMutation, NAP_DOI_CA)
  const tuChoi = useMutation(TuChoiDoiCaMutation, NAP_DOI_CA)
  const huy = useMutation(HuyDoiCaMutation, NAP_DOI_CA)
  const dangLuu = computed(() => [gui, dongY, tuChoiNhan, duyet, tuChoi, huy].some((m) => m.loading.value))
  return {
    dangLuu,
    guiAsync: async (input: DeNghiDoiCaInput) => moPayload((await gui.mutate({ input }))?.data?.deNghiDoiCa),
    dongYAsync: async (id: number, rowVersion: string) => moPayload((await dongY.mutate({ input: { id, rowVersion } }))?.data?.dongYDoiCa),
    tuChoiNhanAsync: async (id: number, rowVersion: string, lyDo: string | null) =>
      moPayload((await tuChoiNhan.mutate({ input: { id, rowVersion, lyDo } }))?.data?.tuChoiNhanCa),
    duyetAsync: async (id: number, rowVersion: string, yKien: string | null) =>
      moPayload((await duyet.mutate({ input: { id, rowVersion, yKien } }))?.data?.duyetDoiCa),
    tuChoiAsync: async (id: number, rowVersion: string, lyDo: string) =>
      moPayload((await tuChoi.mutate({ input: { id, rowVersion, lyDo } }))?.data?.tuChoiDoiCa),
    huyAsync: async (id: number, rowVersion: string) => moPayload((await huy.mutate({ input: { id, rowVersion } }))?.data?.huyDoiCa),
  }
}

/** Đồng nghiệp nhận đổi / nhường ca cho ô lịch của chính người dùng (id ≤ 0 ⇒ không truy vấn). */
export function useUngVienDoiCa(lichLamViecId: MaybeRefOrGetter<number>) {
  const { result, loading } = useQuery(UngVienDoiCaQuery, () => ({ lichLamViecId: toValue(lichLamViecId) }),
    () => ({ enabled: toValue(lichLamViecId) > 0 }))
  const danhSach = computed(() => result.value?.ungVienDoiCa ?? [])
  return { danhSach, loading }
}
