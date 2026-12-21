import { computed, ref, toValue, type MaybeRefOrGetter } from 'vue'
import { useMutation, useQuery } from '@vue/apollo-composable'
import {
  ApDungQuyetDinhMutation,
  CapNhatQuyetDinhMutation,
  ChiTietQuyetDinhQuery,
  ChoNghiViecMutation,
  DanhSachQuyetDinhQuery,
  DieuChuyenNhanVienMutation,
  HuyQuyetDinhMutation,
  KyQuyetDinhMutation,
  NhiemKyChucVuQuery,
  TaiLenBanScanQuyetDinhMutation,
  TaoQuyetDinhMutation,
} from '@/graphql/quyetDinh'
import type {
  CapNhatQuyetDinhInput,
  ChoNghiViecInput,
  DieuChuyenNhanVienInput,
  KyQuyetDinhInput,
  LoaiQuyetDinh,
  TaoQuyetDinhInput,
  TrangThaiQuyetDinh,
} from '@/graphql/generated/graphql'
import type { StatusVariant } from '@/types/ui'
import { moPayload } from '@/utils/loi'
import { useTrangCursor, useTuKhoaTre } from '@/composables/useTrangCursor'

export const KICH_THUOC_TRANG_QUYET_DINH = 25
/** Thứ tự hiển thị (tab, bộ lọc) – nhãn dịch qua `quyetDinh.loai.*` / `quyetDinh.trangThai.*`. */
export const DS_LOAI_QUYET_DINH: readonly LoaiQuyetDinh[] = [
  'TIEP_NHAN', 'DIEU_CHUYEN', 'BO_NHIEM', 'MIEN_NHIEM', 'KHEN_THUONG', 'KY_LUAT', 'THOI_VIEC', 'THAY_DOI_LUONG',
]
export const DS_TRANG_THAI_QUYET_DINH: readonly TrangThaiQuyetDinh[] = ['NHAP', 'DA_KY', 'DA_AP_DUNG', 'DA_HUY']
export const MAU_TRANG_THAI_QD: Readonly<Record<TrangThaiQuyetDinh, StatusVariant>> = {
  NHAP: 'neutral', DA_KY: 'warning', DA_AP_DUNG: 'success', DA_HUY: 'danger',
}
/** Loại backend chưa áp dụng được (LOAI_QUYET_DINH_CHUA_HO_TRO) – ẩn khỏi form tạo. */
export const LOAI_CHUA_HO_TRO: readonly LoaiQuyetDinh[] = ['THAY_DOI_LUONG']

/** Tải lại các truy vấn phụ thuộc sau khi đổi trạng thái quyết định. */
const NAP_LAI = ['DanhSachQuyetDinh', 'ChiTietQuyetDinh', 'NhiemKyChucVu', 'LichSuCongTac', 'ChiTietNhanVien']

/** Danh sách quyết định: tab trạng thái ('tat-ca' | TrangThai), từ khóa, loại; số đếm theo trạng thái. */
export function useDanhSachQuyetDinh(nhanVienId: MaybeRefOrGetter<number | null> = null) {
  const { tuKhoa, daAp } = useTuKhoaTre()
  const loai = ref<LoaiQuyetDinh | null>(null)
  const tab = ref<'tat-ca' | TrangThaiQuyetDinh>('tat-ca')

  const pageInfo = computed(() => result.value?.danhSachQuyetDinh?.pageInfo)
  const pager = useTrangCursor([daAp, loai, tab], pageInfo)

  const bien = computed(() => ({
    timKiem: daAp.value || null,
    loai: loai.value ? [loai.value] : null,
    trangThai: tab.value === 'tat-ca' ? null : [tab.value],
    nhanVienId: toValue(nhanVienId),
    first: KICH_THUOC_TRANG_QUYET_DINH,
    after: pager.after.value,
  }))
  const { result, loading, error, refetch } = useQuery(DanhSachQuyetDinhQuery, bien, { fetchPolicy: 'cache-and-network' })
  const danhSach = computed(() => result.value?.danhSachQuyetDinh?.nodes ?? [])
  const tongSo = computed(() => result.value?.danhSachQuyetDinh?.totalCount ?? 0)
  /** Số lượng theo trạng thái (không phụ thuộc tab đang chọn). */
  const soLuong = computed(() => {
    const kq = Object.fromEntries(DS_TRANG_THAI_QUYET_DINH.map((t) => [t, 0])) as Record<TrangThaiQuyetDinh, number>
    for (const d of result.value?.soLuongQuyetDinh ?? []) kq[d.trangThai] = d.soLuong
    return kq
  })
  const tongTatCa = computed(() => Object.values(soLuong.value).reduce((a, b) => a + b, 0))

  return { tuKhoa, loai, tab, danhSach, tongSo, soLuong, tongTatCa, loading, error, refetch, ...pager }
}
export type DanhSachQuyetDinh = ReturnType<typeof useDanhSachQuyetDinh>

export function useChiTietQuyetDinh(id: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(ChiTietQuyetDinhQuery, () => ({ id: toValue(id) }), {
    fetchPolicy: 'cache-and-network',
  })
  const quyetDinh = computed(() => result.value?.chiTietQuyetDinh ?? null)
  return { quyetDinh, loading, error, refetch }
}

/** Nhiệm kỳ chức vụ của một nhân viên (tab "Chức vụ" hồ sơ NV); id ≤ 0 ⇒ không truy vấn. */
export function useNhiemKyChucVu(nhanVienId: MaybeRefOrGetter<number>) {
  const { result, loading, error } = useQuery(
    NhiemKyChucVuQuery,
    () => ({ nhanVienId: toValue(nhanVienId) }),
    () => ({ enabled: toValue(nhanVienId) > 0, fetchPolicy: 'cache-and-network' as const }),
  )
  const danhSach = computed(() => result.value?.nhiemKyChucVu ?? [])
  return { danhSach, loading, error }
}

/** Ghi quyết định – mọi hàm ném `LoiUngDung` (đã dịch theo mã thông báo) khi backend trả lỗi. */
export function useGhiQuyetDinh() {
  const opt = { refetchQueries: NAP_LAI }
  const tao = useMutation(TaoQuyetDinhMutation, opt)
  const capNhat = useMutation(CapNhatQuyetDinhMutation, opt)
  const ky = useMutation(KyQuyetDinhMutation, opt)
  const apDung = useMutation(ApDungQuyetDinhMutation, opt)
  const huy = useMutation(HuyQuyetDinhMutation, opt)
  const dieuChuyen = useMutation(DieuChuyenNhanVienMutation, opt)
  const nghiViec = useMutation(ChoNghiViecMutation, opt)
  const banScan = useMutation(TaiLenBanScanQuyetDinhMutation)
  const dangLuu = computed(() =>
    [tao, capNhat, ky, apDung, huy, dieuChuyen, nghiViec, banScan].some((m) => m.loading.value),
  )
  return {
    dangLuu,
    taoAsync: async (input: TaoQuyetDinhInput) => moPayload((await tao.mutate({ input }))?.data?.taoQuyetDinh),
    capNhatAsync: async (input: CapNhatQuyetDinhInput) =>
      moPayload((await capNhat.mutate({ input }))?.data?.capNhatQuyetDinh),
    kyAsync: async (input: KyQuyetDinhInput) => moPayload((await ky.mutate({ input }))?.data?.kyQuyetDinh),
    apDungAsync: async (id: number, rowVersion: string) =>
      moPayload((await apDung.mutate({ input: { id, rowVersion } }))?.data?.apDungQuyetDinh),
    huyAsync: async (id: number, lyDo: string, rowVersion: string) =>
      moPayload((await huy.mutate({ input: { id, lyDo, rowVersion } }))?.data?.huyQuyetDinh),
    dieuChuyenAsync: async (input: DieuChuyenNhanVienInput) =>
      moPayload((await dieuChuyen.mutate({ input }))?.data?.dieuChuyenNhanVien),
    choNghiViecAsync: async (input: ChoNghiViecInput) =>
      moPayload((await nghiViec.mutate({ input }))?.data?.choNghiViec),
    taiLenBanScanAsync: async (id: number, tep: File) =>
      moPayload((await banScan.mutate({ input: { id, tep } }))?.data?.taiLenBanScanQuyetDinh),
  }
}
