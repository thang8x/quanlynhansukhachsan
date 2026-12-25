import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'
import { useApolloClient, useMutation, useQuery } from '@vue/apollo-composable'
import {
  CapPhepNamMutation,
  DanhSachSoDuNghiQuery,
  DieuChinhSoDuNghiMutation,
  MauNhapSoDuDauKyQuery,
  NhapSoDuDauKyMutation,
  SoButToanNghiQuery,
  SoDuNghiCuaToiQuery,
  SoDuNghiNhanVienQuery,
} from '@/graphql/soDuNghi'
import type { DieuChinhSoDuNghiInput, LoaiQuyNghi, SoDuNghiFieldsFragment } from '@/graphql/generated/graphql'
import { useTrangCursor, useTuKhoaTre } from '@/composables/useTrangCursor'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { chuanHoaLoi, moPayload } from '@/utils/loi'

/** Số dư nghỉ (đợt 4B – module-4/05 §3.1, §3.6). Lỗi nghiệp vụ ném `LoiUngDung`. */

export const KICH_THUOC_TRANG_SO_DU = 25
export const KICH_THUOC_TRANG_BUT_TOAN = 25

/** Tải lại sau khi ghi sổ (danh sách, thẻ cá nhân, chi tiết NV, sổ bút toán, Dashboard). */
const NAP_LAI = ['DanhSachSoDuNghi', 'SoDuNghiCuaToi', 'SoDuNghiNhanVien', 'SoButToanNghi', 'DashboardKpi']

/** Số dư của chính tôi; `nam` null ⇒ năm hiện tại. */
export function useSoDuCuaToi(nam: MaybeRefOrGetter<number | null> = null) {
  const { result, loading, error, refetch } = useQuery(
    SoDuNghiCuaToiQuery, () => ({ nam: toValue(nam) }), { fetchPolicy: 'cache-and-network' },
  )
  const soDu = computed<SoDuNghiFieldsFragment | null>(() => result.value?.soDuNghiCuaToi ?? null)
  return { soDu, loading, error, refetch }
}

/** Số dư của một NV (HR / quản lý); id ≤ 0 ⇒ không truy vấn. */
export function useSoDuNhanVien(nhanVienId: MaybeRefOrGetter<number>, nam: MaybeRefOrGetter<number | null> = null) {
  const { result, loading, error, refetch } = useQuery(
    SoDuNghiNhanVienQuery,
    () => ({ nhanVienId: toValue(nhanVienId), nam: toValue(nam) }),
    () => ({ enabled: toValue(nhanVienId) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const soDu = computed<SoDuNghiFieldsFragment | null>(() => result.value?.soDuNghiNhanVien ?? null)
  return { soDu, loading, error, refetch }
}

/** Danh sách số dư theo năm phép + bộ lọc (bộ phận, từ khóa, sắp mất tồn, nghỉ bù sắp hết hạn). */
export function useDanhSachSoDu(namMacDinh: number) {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const nam = ref(namMacDinh)
  const boPhanId = ref<number | null>(null)
  const sapMatTon = ref(false)
  const nghiBuSapHetHan = ref(false)

  const pageInfo = computed(() => result.value?.danhSachSoDuNghi?.pageInfo)
  const pager = useTrangCursor([daAp, nam, boPhanId, sapMatTon, nghiBuSapHetHan], pageInfo)
  const bien = computed(() => ({
    nam: nam.value,
    boPhanId: boPhanId.value,
    timKiem: daAp.value || null,
    sapMatTon: sapMatTon.value || null,
    nghiBuSapHetHan: nghiBuSapHetHan.value || null,
    first: KICH_THUOC_TRANG_SO_DU,
    after: pager.after.value,
  }))
  const { result, loading, error, refetch } = useQuery(DanhSachSoDuNghiQuery, bien, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachSoDuNghi?.nodes ?? [])
  const tongSo = computed(() => result.value?.danhSachSoDuNghi?.totalCount ?? 0)

  return { tuKhoa, nam, boPhanId, sapMatTon, nghiBuSapHetHan, danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Sổ bút toán của một NV, lọc theo quỹ / năm phép. */
export function useSoButToan(nhanVienId: MaybeRefOrGetter<number>) {
  const loaiQuy = ref<LoaiQuyNghi | null>(null)
  const namPhep = ref<number | null>(null)
  const pageInfo = computed(() => result.value?.soButToanNghi?.pageInfo)
  const pager = useTrangCursor([loaiQuy, namPhep, () => toValue(nhanVienId)], pageInfo)
  const { result, loading, error, refetch } = useQuery(
    SoButToanNghiQuery,
    () => ({
      nhanVienId: toValue(nhanVienId), loaiQuy: loaiQuy.value, namPhep: namPhep.value,
      first: KICH_THUOC_TRANG_BUT_TOAN, after: pager.after.value,
    }),
    () => ({ enabled: toValue(nhanVienId) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const danhSach = computed(() => result.value?.soButToanNghi?.nodes ?? [])
  const tongSo = computed(() => result.value?.soButToanNghi?.totalCount ?? 0)
  return { loaiQuy, namPhep, danhSach, tongSo, loading, error, refetch, ...pager }
}

/** Thao tác ghi sổ của HR: điều chỉnh, nhập đầu kỳ, cấp phép năm, tải tệp mẫu. */
export function useGhiSoDu() {
  const dieuChinh = useMutation(DieuChinhSoDuNghiMutation, { refetchQueries: NAP_LAI })
  const nhap = useMutation(NhapSoDuDauKyMutation, { refetchQueries: NAP_LAI })
  const capPhep = useMutation(CapPhepNamMutation, { refetchQueries: [...NAP_LAI, 'DanhSachKyPhepNam'] })
  const { client } = useApolloClient()
  const dangTaiMau = ref(false)
  const dangLuu = computed(() => dieuChinh.loading.value || nhap.loading.value || capPhep.loading.value)

  async function taiMauAsync(): Promise<void> {
    dangTaiMau.value = true
    try {
      const { data } = await client.query({ query: MauNhapSoDuDauKyQuery, fetchPolicy: 'no-cache' })
      await taiXuongTep(data.mauNhapSoDuDauKy.duongDanTai, data.mauNhapSoDuDauKy.tenFile)
    } catch (e) {
      throw chuanHoaLoi(e)
    } finally {
      dangTaiMau.value = false
    }
  }

  return {
    dangLuu,
    dangTaiMau,
    taiMauAsync,
    dieuChinhAsync: async (input: DieuChinhSoDuNghiInput) =>
      moPayload((await dieuChinh.mutate({ input }))?.data?.dieuChinhSoDuNghi),
    nhapDauKyAsync: async (tep: File) =>
      moPayload((await nhap.mutate({ input: { tep } }))?.data?.nhapSoDuDauKy),
    capPhepAsync: async (nam: number, nhanVienId: number | null = null) =>
      moPayload((await capPhep.mutate({ input: { nam, nhanVienId } }))?.data?.capPhepNam),
  }
}
