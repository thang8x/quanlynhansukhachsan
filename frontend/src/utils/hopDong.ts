import type {
  CachTinhPhuCap, CoSoTinhPhuCap, DonViTinhPhuCap, LoaiHopDong, NguonTaoHopDong, TrangThaiHopDong,
} from '@/graphql/generated/graphql'
import { dinhDangPhanTram, dinhDangTien } from '@/utils/dinhDang'
import type { StatusVariant } from '@/types/ui'

export type { LoaiHopDong, NguonTaoHopDong, TrangThaiHopDong }

/**
 * Tiện ích dùng chung Module 3 (F3A.2 – module-3/05 §4). Nhãn lấy qua khóa i18n `hopDong.*`; màu badge theo 05 §4.
 * Kiểu enum lấy từ codegen (type `HopDong` lộ ra schema từ 3B); danh sách dưới đây chỉ quy định thứ tự hiển thị.
 */
export const DS_TRANG_THAI_HOP_DONG: readonly TrangThaiHopDong[] =
  ['NHAP', 'CHO_DUYET', 'CHO_KY', 'DA_KY', 'HIEU_LUC', 'HET_HAN', 'CHAM_DUT', 'DA_HUY']

export const DS_LOAI_HOP_DONG: readonly LoaiHopDong[] = ['THU_VIEC', 'XAC_DINH_THOI_HAN', 'KHONG_XAC_DINH_THOI_HAN', 'THOI_VU']

export const DS_NGUON_TAO_HOP_DONG: readonly NguonTaoHopDong[] = ['THU_CONG', 'TUYEN_DUNG', 'QUYET_DINH', 'NHAP_LIEU', 'TAI_KY']

export const DS_VUNG = ['I', 'II', 'III', 'IV'] as const
export const DS_CACH_TINH_PHU_CAP = ['THEO_THANG', 'THEO_NGAY_CONG', 'THEO_GIO', 'THEO_QUY'] as const
export const DS_DON_VI_TINH_PHU_CAP = ['SO_TIEN', 'TY_LE'] as const
export const DS_CO_SO_TINH_PHU_CAP = ['LUONG_CO_BAN', 'LUONG_THOA_THUAN', 'LUONG_DONG_BAO_HIEM'] as const
export const DS_NHOM_LAO_DONG = ['BO', 'XOAY_CA'] as const

/** Kiểu hiển thị badge trạng thái (05 §4): màu đi kèm chữ, không chỉ màu (a11y). */
export interface KieuBadgeHopDong { variant: StatusVariant; lop?: string; gachChu?: boolean }

const BADGE: Readonly<Record<TrangThaiHopDong, KieuBadgeHopDong>> = {
  NHAP: { variant: 'neutral' },
  CHO_DUYET: { variant: 'accent' },
  CHO_KY: { variant: 'warning' },
  // Tím #E8E4F6 / #5B3FA8 – không có sẵn trong StatusVariant.
  DA_KY: { variant: 'neutral', lop: 'bg-[#E8E4F6] text-[#5B3FA8] dark:bg-[#3B2F66] dark:text-[#D9CFFF]' },
  HIEU_LUC: { variant: 'success' },
  HET_HAN: { variant: 'danger' },
  CHAM_DUT: { variant: 'neutral', lop: 'bg-[#EDEBE9] text-[#3B3A39] dark:bg-[#3B3A39] dark:text-[#EDEBE9]' },
  DA_HUY: { variant: 'neutral', gachChu: true },
}

export const kieuBadgeHopDong = (tt: TrangThaiHopDong): KieuBadgeHopDong => BADGE[tt]

/** Khóa i18n nhãn trạng thái. */
export const khoaTrangThaiHopDong = (tt: TrangThaiHopDong) => `hopDong.trangThai.${tt}` as const
export const khoaLoaiHopDong = (loai: LoaiHopDong) => `hopDong.loai.${loai}` as const

/** HĐ đã kết thúc vòng đời – không còn thao tác chuyển trạng thái (BR-42 / DA_HUY). */
export const laKetThuc = (tt: TrangThaiHopDong): boolean => tt === 'HET_HAN' || tt === 'CHAM_DUT' || tt === 'DA_HUY'

/** Người ký còn hiệu lực tại ngày `yyyy-MM-dd` (FR-KY-02) – so chuỗi ISO là đủ. */
export function nguoiKyConHieuLuc(nk: { dangHoatDong: boolean; hieuLucTu: string; hieuLucDen?: string | null }, ngay: string): boolean {
  return nk.dangHoatDong && nk.hieuLucTu <= ngay && (!nk.hieuLucDen || nk.hieuLucDen >= ngay)
}

/** Mức lương tối thiểu vùng đang áp dụng tại `ngay` cho `vung` (bản ghi ngày hiệu lực lớn nhất ≤ ngày). */
export function mucDangApDung<T extends { vung: string; ngayHieuLuc: string }>(ds: readonly T[], vung: string, ngay: string): T | null {
  return ds.filter((m) => m.vung === vung && m.ngayHieuLuc <= ngay)
    .reduce<T | null>((tot, m) => (tot === null || m.ngayHieuLuc > tot.ngayHieuLuc ? m : tot), null)
}

// ── Danh sách: tab (05 §2, analyze/tra-cuu §5) ──
export type TabHopDong = 'tat-ca' | 'NHAP' | 'CHO_DUYET' | 'CHO_KY' | 'HIEU_LUC' | 'sap-het-han' | 'da-ket-thuc'
export const DS_TAB_HOP_DONG: readonly TabHopDong[] =
  ['tat-ca', 'NHAP', 'CHO_DUYET', 'CHO_KY', 'HIEU_LUC', 'sap-het-han', 'da-ket-thuc']
/** Tab chỉ người xem toàn KS có (Q6: TBP không thấy nháp / chờ duyệt). */
export const TAB_TRUOC_KY: readonly TabHopDong[] = ['NHAP', 'CHO_DUYET']
const DA_KET_THUC: readonly TrangThaiHopDong[] = ['HET_HAN', 'CHAM_DUT', 'DA_HUY']

/** Bộ lọc gửi backend cho từng tab; `sapHetHan` = số ngày cảnh báo (mặc định theo tham số hệ thống). */
export function locTheoTab(tab: TabHopDong, soNgayCanhBao: number): { trangThai: TrangThaiHopDong[] | null; sapHetHanTrongNgay: number | null } {
  if (tab === 'tat-ca') return { trangThai: null, sapHetHanTrongNgay: null }
  if (tab === 'sap-het-han') return { trangThai: null, sapHetHanTrongNgay: soNgayCanhBao }
  if (tab === 'da-ket-thuc') return { trangThai: [...DA_KET_THUC], sapHetHanTrongNgay: null }
  return { trangThai: [tab], sapHetHanTrongNgay: null }
}

/** Số trên badge tab từ kết quả đếm. */
export function soTheoTab(tab: TabHopDong, dem: Readonly<Partial<Record<TrangThaiHopDong, number>>>, sapHetHan: number): number {
  const tong = (ds: readonly TrangThaiHopDong[]) => ds.reduce((a, t) => a + (dem[t] ?? 0), 0)
  if (tab === 'tat-ca') return tong(DS_TRANG_THAI_HOP_DONG)
  if (tab === 'sap-het-han') return sapHetHan
  if (tab === 'da-ket-thuc') return tong(DA_KET_THUC)
  return dem[tab] ?? 0
}

/** Số ngày còn lại đến hết hạn (tính cả ngày hết hạn là ngày làm việc cuối); null khi không có ngày hết hạn. */
export function soNgayConLai(ngayHetHan: string | null | undefined, homNay: string): number | null {
  if (!ngayHetHan) return null
  const ngay = (s: string) => Date.UTC(Number(s.slice(0, 4)), Number(s.slice(5, 7)) - 1, Number(s.slice(8, 10)))
  return Math.round((ngay(ngayHetHan) - ngay(homNay)) / 86_400_000)
}

/** Nhãn hạn trên khối cảnh báo Dashboard (3E): khóa `dashboard.canhBao.*` + số ngày (luôn dương). */
export function nhanHanCanhBao(ngayHetHan: string, homNay: string): { khoa: 'conNgay' | 'quaNgay' | 'homNay'; n: number } {
  const n = soNgayConLai(ngayHetHan, homNay) ?? 0
  if (n === 0) return { khoa: 'homNay', n: 0 }
  return n > 0 ? { khoa: 'conNgay', n } : { khoa: 'quaNgay', n: -n }
}

// ── Tiến trình (05 §3.2, §3.4). Bước "In trình ký" bổ sung ở 3C. ──
export type BuocHopDong = 'lap' | 'duyet' | 'ky' | 'hieuLuc'
export type TinhTrangBuoc = 'xong' | 'hienTai' | 'cho'
export interface BuocTienTrinh { buoc: BuocHopDong; tinhTrang: TinhTrangBuoc; thoiDiem: string | null; nguoi: string | null }
interface DongLichSu { hanhDong: string; thoiDiem: string; nguoiThucHien?: string | null }

const DS_BUOC: readonly BuocHopDong[] = ['lap', 'duyet', 'ky', 'hieuLuc']
/** Bước đang làm theo trạng thái; 4 = đã qua hết (hiệu lực / hết hạn / chấm dứt). */
const BUOC_HIEN_TAI: Readonly<Record<TrangThaiHopDong, number>> = {
  NHAP: 0, CHO_DUYET: 1, CHO_KY: 2, DA_KY: 3, HIEU_LUC: 4, HET_HAN: 4, CHAM_DUT: 4, DA_HUY: -1,
}
/** Hành động đánh dấu hoàn tất từng bước (lấy lần gần nhất trong lịch sử). */
const HANH_DONG_XONG: Readonly<Record<BuocHopDong, string>> = {
  lap: 'TRINH_DUYET', duyet: 'DUYET', ky: 'XAC_NHAN_DA_KY', hieuLuc: 'KICH_HOAT',
}

/** Các bước + tình trạng; HĐ đã hủy ⇒ mọi bước "chờ" (giao diện hiển thị lý do hủy riêng). */
export function tienTrinhHopDong(trangThai: TrangThaiHopDong, lichSu: readonly DongLichSu[] = []): BuocTienTrinh[] {
  const hienTai = BUOC_HIEN_TAI[trangThai]
  return DS_BUOC.map((buoc, i) => {
    const tinhTrang: TinhTrangBuoc = hienTai < 0 ? 'cho' : i < hienTai ? 'xong' : i === hienTai ? 'hienTai' : 'cho'
    const dong = tinhTrang === 'xong' ? [...lichSu].reverse().find((l) => l.hanhDong === HANH_DONG_XONG[buoc]) : undefined
    return { buoc, tinhTrang, thoiDiem: dong?.thoiDiem ?? null, nguoi: dong?.nguoiThucHien ?? null }
  })
}

/** Phụ cấp trên HĐ để hiển thị: "500.000 ₫ mỗi tháng" hoặc "30% lương cơ bản, mỗi tháng" (analyze/dieu-chinh-lap-hop-dong P3). */
export function giaTriPhuCap(
  p: { soTien: number | null; tyLe: number | null; donViTinh: DonViTinhPhuCap; coSoTinh: CoSoTinhPhuCap | null; cachTinh: CachTinhPhuCap },
  t: (khoa: string) => string,
): string {
  const ky = t(`hopDong.lap.moiKy.${p.cachTinh}`)
  if (p.donViTinh !== 'TY_LE') return `${dinhDangTien(p.soTien)} ${ky}`
  return `${dinhDangPhanTram((p.tyLe ?? 0) / 100)} ${t(`hopDong.coSoTinh.${p.coSoTinh}`)}, ${ky}`
}
