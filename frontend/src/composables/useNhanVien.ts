import { computed, toValue, type MaybeRefOrGetter } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { ChiTietNhanVienQuery, ChungChiSapHetHanQuery, HoSoCuaToiQuery, LichSuCongTacQuery } from '@/graphql/nhanVien'
import type {
  GioiTinh,
  LoaiChungChi,
  LoaiHinhLamViec,
  LoaiTaiLieu,
  LoaiThayDoiCongTac,
  TinhTrangCuTru,
  TinhTrangHonNhan,
  TrangThaiDangKyNpt,
  TrangThaiNhanVien,
} from '@/graphql/generated/graphql'
import type { LuaChon, StatusVariant } from '@/types/ui'

// ── Nhãn hiển thị (khớp enum GraphQL) ──
export const NHAN_TRANG_THAI_NV: Readonly<Record<TrangThaiNhanVien, string>> = {
  THU_VIEC: 'Thử việc',
  CHINH_THUC: 'Chính thức',
  TAM_NGHI: 'Tạm nghỉ',
  DA_NGHI_VIEC: 'Đã nghỉ việc',
}
/** Badge trạng thái (05 §3.2): thử việc vàng đồng · chính thức xanh · tạm nghỉ xám · đã nghỉ đỏ nhạt. */
export const MAU_TRANG_THAI_NV: Readonly<Record<TrangThaiNhanVien, StatusVariant>> = {
  THU_VIEC: 'brass',
  CHINH_THUC: 'success',
  TAM_NGHI: 'neutral',
  DA_NGHI_VIEC: 'danger',
}
export const NHAN_GIOI_TINH: Readonly<Record<GioiTinh, string>> = { NAM: 'Nam', NU: 'Nữ', KHAC: 'Khác' }
export const NHAN_LOAI_HINH: Readonly<Record<LoaiHinhLamViec, string>> = {
  TOAN_THOI_GIAN: 'Toàn thời gian',
  BAN_THOI_GIAN: 'Bán thời gian',
  THOI_VU: 'Thời vụ',
}
export const NHAN_HON_NHAN: Readonly<Record<TinhTrangHonNhan, string>> = {
  DOC_THAN: 'Độc thân',
  DA_KET_HON: 'Đã kết hôn',
  LY_HON: 'Ly hôn',
  GOA: 'Góa',
}
export const NHAN_CU_TRU: Readonly<Record<TinhTrangCuTru, string>> = { CU_TRU: 'Cư trú', KHONG_CU_TRU: 'Không cư trú' }
export const NHAN_LOAI_CHUNG_CHI: Readonly<Record<LoaiChungChi, string>> = {
  ATTP: 'An toàn thực phẩm',
  KHAM_SUC_KHOE: 'Khám sức khỏe',
  NGOAI_NGU: 'Ngoại ngữ',
  PCCC: 'PCCC',
  NGHIEP_VU: 'Nghiệp vụ',
  KHAC: 'Khác',
}
export const NHAN_LOAI_TAI_LIEU: Readonly<Record<LoaiTaiLieu, string>> = {
  CV: 'CV',
  BANG_CAP: 'Bằng cấp',
  GIAY_KHAM_SUC_KHOE: 'Giấy khám sức khỏe',
  GIAY_TO_TUY_THAN: 'Giấy tờ tùy thân',
  QUYET_DINH: 'Quyết định',
  KHAC: 'Khác',
  HOP_DONG_DA_KY: 'Hợp đồng đã ký',
  PHU_LUC_DA_KY: 'Phụ lục đã ký',
  GIAY_TO_NGHI: 'Giấy tờ đơn nghỉ',
}
export const NHAN_LOAI_THAY_DOI: Readonly<Record<LoaiThayDoiCongTac, string>> = {
  TIEP_NHAN: 'Tiếp nhận',
  DIEU_CHUYEN: 'Điều chuyển',
  THAY_DOI_CHUC_DANH: 'Thay đổi chức danh',
  THAY_DOI_CAP_BAC: 'Thay đổi cấp bậc',
  THAY_DOI_NHOM_LAO_DONG: 'Thay đổi nhóm lao động',
  NGHI_VIEC: 'Nghỉ việc',
  TAI_TUYEN: 'Tái tuyển',
}
export const NHAN_DANG_KY_NPT: Readonly<Record<TrangThaiDangKyNpt, string>> = {
  CHUA_DANG_KY: 'Chưa đăng ký',
  DA_GUI_DANG_KY: 'Đã gửi đăng ký',
  DA_CO_MST: 'Đã có MST',
  NGUNG_GIAM_TRU: 'Ngừng giảm trừ',
}

/** `Record` nhãn → danh sách lựa chọn cho `WinComboBox`. */
export function luaChonTu<T extends string>(nhan: Readonly<Record<T, string>>): LuaChon<T>[] {
  return (Object.keys(nhan) as T[]).map((value) => ({ value, label: nhan[value] }))
}

/** "Hà Giang (nay thuộc Tuyên Quang)" cho tên tỉnh cũ đã sáp nhập (PRD §3.5). */
export function tenTinhThanh(t: { ten: string; conHieuLuc: boolean; sapNhapVao?: { ten: string } | null } | null | undefined): string {
  if (!t) return ''
  return !t.conHieuLuc && t.sapNhapVao ? `${t.ten} (nay thuộc ${t.sapNhapVao.ten})` : t.ten
}

// ── Truy vấn ──
export function useChiTietNhanVien(id: MaybeRefOrGetter<number>) {
  const { result, loading, error, refetch } = useQuery(ChiTietNhanVienQuery, () => ({ id: toValue(id) }), () => ({
    enabled: toValue(id) > 0,
    fetchPolicy: 'cache-and-network',
  }))
  const nhanVien = computed(() => result.value?.chiTietNhanVien ?? null)
  return { nhanVien, loading, error, refetch }
}

export function useHoSoCuaToi() {
  const { result, loading, error, refetch } = useQuery(HoSoCuaToiQuery, null, { fetchPolicy: 'cache-and-network' })
  const hoSo = computed(() => result.value?.hoSoCuaToi ?? null)
  return { hoSo, loading, error, refetch }
}

export function useLichSuCongTac(nhanVienId: MaybeRefOrGetter<number>, batDau: MaybeRefOrGetter<boolean> = true) {
  const { result, loading, error } = useQuery(LichSuCongTacQuery, () => ({ nhanVienId: toValue(nhanVienId) }), () => ({
    enabled: toValue(batDau) && toValue(nhanVienId) > 0,
  }))
  const danhSach = computed(() => result.value?.lichSuCongTac ?? [])
  return { danhSach, loading, error }
}

export function useChungChiSapHetHan(soNgay: MaybeRefOrGetter<number | null> = null) {
  const { result, loading, error } = useQuery(ChungChiSapHetHanQuery, () => ({ soNgay: toValue(soNgay) }))
  const danhSach = computed(() => result.value?.chungChiSapHetHan ?? [])
  return { danhSach, loading, error }
}
