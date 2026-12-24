import type {
  CapNhatHopDongInput,
  GoiYHopDongQuery,
  HinhThucTraLuong,
  HopDongChiTietFieldsFragment,
  LoaiHopDong,
  LoaiPhuCapFieldsFragment,
  NhomLaoDong,
  TaoHopDongLaoDongInput,
} from '@/graphql/generated/graphql'
import { docSoTien } from '@/utils/formQuyetDinh'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { docSoThapPhan } from '@/utils/kiemTraForm'

/**
 * Form lập / sửa HĐ (F3B.2 – module-3/05 §3.3, analyze/lap-hop-dong-nhap, analyze/dieu-chinh-lap-hop-dong).
 * Model giữ chuỗi; kiểm tra trả mã thông báo. Đây chỉ là kiểm tra sớm – backend kiểm lại toàn bộ BR.
 */
/** `giaTri` là số tiền mỗi kỳ hoặc tỷ lệ % tùy đơn vị tính của loại phụ cấp (P3). */
export interface DongPhuCap { loaiPhuCapId: number | null; giaTri: string }
export interface FormHopDong {
  nhanVienId: number | null
  loai: LoaiHopDong
  hopDongTruocId: number | null
  ngayKy: string
  ngayHieuLuc: string
  ngayHetHan: string
  chucDanhId: number | null
  boPhanId: number | null
  /** null ⇒ chưa biết (chờ gợi ý) – backend lấy theo hồ sơ NV. */
  nhomLaoDong: NhomLaoDong | null
  hinhThucTraLuong: HinhThucTraLuong
  /** HĐ chính thức: nhập. HĐ thử việc: tự tính = chính thức × tỷ lệ (chỉ hiển thị). */
  luongCoBan: string
  luongHieuQua: string
  /** Chỉ HĐ thử việc (P2). */
  tyLeLuongThuViec: string
  luongCoBanChinhThuc: string
  luongHieuQuaChinhThuc: string
  luongDongBaoHiem: string
  phuCap: DongPhuCap[]
  diaDiemLamViec: string
  thoiGioLamViec: string
  ghiChu: string
}
export type TruongHopDong =
  | 'nhanVienId' | 'loai' | 'ngayKy' | 'ngayHieuLuc' | 'ngayHetHan' | 'chucDanhId' | 'boPhanId'
  | 'luongCoBan' | 'luongHieuQua' | 'tyLeLuongThuViec' | 'luongCoBanChinhThuc' | 'luongHieuQuaChinhThuc'
  | 'luongDongBaoHiem' | 'phuCap'
export type GoiYHopDong = GoiYHopDongQuery['goiYHopDong']
export type LoaiPhuCapGon = Pick<LoaiPhuCapFieldsFragment, 'id' | 'tinhBaoHiem' | 'donViTinh' | 'coSoTinh' | 'cachTinh'>
/** Tra thuộc tính loại phụ cấp theo id (từ danh mục đã tải). */
export type TraLoaiPhuCap = (id: number) => LoaiPhuCapGon | undefined

/**
 * Ngưỡng kiểm tra sớm theo mặc định pháp luật (PRD §4.1). Tỷ lệ thử việc lấy từ `goiYHopDong.tyLeLuongThuViecToiThieu`
 * khi đã tải; các ngưỡng XĐTH chưa có API đọc – backend vẫn là nơi quyết định.
 */
export const NGUONG_HOP_DONG = { tyLeLuongThuViec: 85, xdthThoiHanToiDaThang: 36, xdthSoLanToiDa: 2 } as const
export const DO_DAI_HOP_DONG = { diaDiem: 300, ghiChu: 1000, lyDo: 1000 } as const

// ── Ngày (chuỗi yyyy-MM-dd, tính theo UTC để không lệch múi giờ) ──
const sangSo = (s: string) => Date.UTC(Number(s.slice(0, 4)), Number(s.slice(5, 7)) - 1, Number(s.slice(8, 10)))
const sangChuoi = (ms: number) => new Date(ms).toISOString().slice(0, 10)
export const congNgay = (s: string, n: number) => sangChuoi(sangSo(s) + n * 86_400_000)
/** Cộng tháng kiểu .NET AddMonths (ngày cuối tháng được kẹp). */
export function congThang(s: string, n: number): string {
  const [y, m, d] = [Number(s.slice(0, 4)), Number(s.slice(5, 7)) - 1 + n, Number(s.slice(8, 10))]
  const cuoiThang = new Date(Date.UTC(y, m + 1, 0)).getUTCDate()
  return sangChuoi(Date.UTC(y, m, Math.min(d, cuoiThang)))
}
/** Số ngày lịch gồm cả hai đầu (Q1). */
export const soNgayLich = (tu: string, den: string) => Math.round((sangSo(den) - sangSo(tu)) / 86_400_000) + 1

export const coNgayHetHan = (loai: LoaiHopDong) => loai !== 'KHONG_XAC_DINH_THOI_HAN'

const chuoiSo = (n: number | null | undefined) => (n == null ? '' : String(n))
const rongThanhNull = (s: string) => (s.trim() ? s.trim() : null)
/** Số đã đọc (NaN / rỗng ⇒ 0) – chỉ để hiển thị và tính tạm. */
const so = (s: string) => { const v = docSoTien(s); return v === null || Number.isNaN(v) ? 0 : v }
const soLe = (s: string) => docSoThapPhan(s) ?? 0
/** Làm tròn 2 chữ số thập phân, nửa lên (khớp Math.Round AwayFromZero của backend – Q4). */
export const lamTron2 = (x: number) => Math.sign(x) * Math.round(Math.abs(x) * 100 + Number.EPSILON) / 100
export const theoTyLe = (goc: number, tyLe: number) => lamTron2((goc * tyLe) / 100)

export function formHopDongRong(nhanVienId: number | null, homNay: string): FormHopDong {
  return {
    nhanVienId, loai: 'XAC_DINH_THOI_HAN', hopDongTruocId: null, ngayKy: homNay, ngayHieuLuc: homNay, ngayHetHan: '',
    chucDanhId: null, boPhanId: null, nhomLaoDong: null, hinhThucTraLuong: 'THEO_THANG', luongCoBan: '', luongHieuQua: '',
    tyLeLuongThuViec: '', luongCoBanChinhThuc: '', luongHieuQuaChinhThuc: '', luongDongBaoHiem: '', phuCap: [],
    diaDiemLamViec: '', thoiGioLamViec: '', ghiChu: '',
  }
}

const dongPhuCap = (p: { loaiPhuCapId: number; soTien?: number | null; tyLe?: number | null }): DongPhuCap =>
  ({ loaiPhuCapId: p.loaiPhuCapId, giaTri: chuoiSo(p.tyLe ?? p.soTien) })

/** Điền theo gợi ý (lập mới / tái ký – FR-HD-13, 14): lương gợi ý là mức chính thức; thử việc dùng tỷ lệ tối thiểu. */
export function apDungGoiY(f: FormHopDong, g: GoiYHopDong, hopDongTruocId: number | null): FormHopDong {
  const coBan = chuoiSo(g.luongCoBanGoiY)
  const hieuQua = chuoiSo(g.luongHieuQuaGoiY)
  return {
    ...f, loai: g.loaiGoiY, hopDongTruocId, ngayKy: g.ngayHieuLucGoiY, ngayHieuLuc: g.ngayHieuLucGoiY,
    ngayHetHan: g.ngayHetHanGoiY ?? '', chucDanhId: g.chucDanhId, boPhanId: g.boPhanId,
    nhomLaoDong: g.nhomLaoDongGoiY, thoiGioLamViec: f.thoiGioLamViec || (g.thoiGioLamViecGoiY ?? ''),
    luongCoBan: coBan, luongHieuQua: hieuQua, luongCoBanChinhThuc: coBan, luongHieuQuaChinhThuc: hieuQua,
    tyLeLuongThuViec: f.tyLeLuongThuViec || String(g.tyLeLuongThuViecToiThieu),
    luongDongBaoHiem: chuoiSo(g.luongDongBaoHiemGoiY), phuCap: g.phuCapGoiY.map(dongPhuCap),
  }
}

export function formTuHopDong(hd: HopDongChiTietFieldsFragment): FormHopDong {
  return {
    nhanVienId: hd.nhanVien.id, loai: hd.loai, hopDongTruocId: hd.hopDongTruoc?.id ?? null, ngayKy: hd.ngayKy,
    ngayHieuLuc: hd.ngayHieuLuc, ngayHetHan: hd.ngayHetHan ?? '', chucDanhId: hd.chucDanh.id, boPhanId: hd.boPhan.id,
    nhomLaoDong: hd.nhomLaoDong, hinhThucTraLuong: hd.hinhThucTraLuong,
    luongCoBan: chuoiSo(hd.luongCoBan), luongHieuQua: chuoiSo(hd.luongHieuQua),
    tyLeLuongThuViec: chuoiSo(hd.tyLeLuongThuViec), luongCoBanChinhThuc: chuoiSo(hd.luongCoBanChinhThuc),
    luongHieuQuaChinhThuc: chuoiSo(hd.luongHieuQuaChinhThuc), luongDongBaoHiem: chuoiSo(hd.luongDongBaoHiem),
    phuCap: hd.phuCap.map(dongPhuCap),
    diaDiemLamViec: hd.diaDiemLamViec ?? '', thoiGioLamViec: hd.thoiGioLamViec ?? '', ghiChu: hd.ghiChu ?? '',
  }
}

/** Lương thực trả trên HĐ: thử việc = chính thức × tỷ lệ (làm tròn 2 số lẻ); loại khác = số đã nhập. */
export function luongApDung(f: FormHopDong): { coBan: number; hieuQua: number } {
  if (f.loai !== 'THU_VIEC') return { coBan: so(f.luongCoBan), hieuQua: so(f.luongHieuQua) }
  const tl = soLe(f.tyLeLuongThuViec)
  return { coBan: theoTyLe(so(f.luongCoBanChinhThuc), tl), hieuQua: theoTyLe(so(f.luongHieuQuaChinhThuc), tl) }
}

/** Quy phụ cấp ra tiền mỗi kỳ của loại: tỷ lệ × cơ sở tính, hoặc số tiền. */
export function tienPhuCap(f: FormHopDong, p: DongPhuCap, loai: LoaiPhuCapGon | undefined): number {
  if (loai?.donViTinh !== 'TY_LE') return so(p.giaTri)
  const l = luongApDung(f)
  const coSo = loai.coSoTinh === 'LUONG_THOA_THUAN' ? l.coBan + l.hieuQua
    : loai.coSoTinh === 'LUONG_DONG_BAO_HIEM' ? so(f.luongDongBaoHiem) : l.coBan
  return theoTyLe(coSo, soLe(p.giaTri))
}

/**
 * Tóm tắt lương cho khung "Trước khi lưu" (L1: lương thỏa thuận = cơ bản + hiệu quả). Tổng / tháng chỉ cộng phụ cấp
 * khoán tháng; phụ cấp theo ngày công / giờ / quý phụ thuộc chấm công nên đếm riêng.
 */
export function tongHopLuong(f: FormHopDong, traLoai: TraLoaiPhuCap) {
  const { coBan, hieuQua } = luongApDung(f)
  let phuCap = 0
  let phuCapTinhBh = 0
  let soPhuCapKhongCoDinh = 0
  for (const p of f.phuCap) {
    const loai = p.loaiPhuCapId === null ? undefined : traLoai(p.loaiPhuCapId)
    if (loai && loai.cachTinh !== 'THEO_THANG') { soPhuCapKhongCoDinh++; continue }
    const tien = tienPhuCap(f, p, loai)
    phuCap += tien
    if (loai?.tinhBaoHiem) phuCapTinhBh += tien
  }
  const chinhThuc = f.loai === 'THU_VIEC' ? so(f.luongCoBanChinhThuc) + so(f.luongHieuQuaChinhThuc) : null
  return {
    coBan, hieuQua, thoaThuan: coBan + hieuQua, phuCap, tong: coBan + hieuQua + phuCap, phuCapTinhBh,
    soPhuCapKhongCoDinh, chinhThuc, baoHiem: so(f.luongDongBaoHiem),
  }
}

export interface NguCanhKiemTra {
  /** Từ `goiYHopDong` của NV (null khi chưa tải). */
  goiY: GoiYHopDong | null
  /** Thời hạn thử việc tối đa của chức danh đang chọn (BR-31); null ⇒ không kiểm sớm. */
  soNgayThuViecToiDa: number | null
}

export const tyLeThuViecToiThieu = (nc: NguCanhKiemTra) => nc.goiY?.tyLeLuongThuViecToiThieu ?? NGUONG_HOP_DONG.tyLeLuongThuViec

/** Lỗi chặn lưu theo từng ô (mã thông báo). */
export function kiemTraHopDong(
  f: FormHopDong, ten: (k: string) => string, nc: NguCanhKiemTra, traLoai: TraLoaiPhuCap,
): LoiTruong<TruongHopDong> {
  const loi: LoiTruong<TruongHopDong> = {}
  const batBuoc = (k: TruongHopDong, rong: boolean) => { if (rong) loi[k] = { ma: 'E0010', thamSo: { truong: ten(k) } } }
  batBuoc('nhanVienId', f.nhanVienId === null)
  batBuoc('ngayKy', !f.ngayKy)
  batBuoc('ngayHieuLuc', !f.ngayHieuLuc)
  batBuoc('chucDanhId', f.chucDanhId === null)
  batBuoc('boPhanId', f.boPhanId === null)
  if (coNgayHetHan(f.loai)) batBuoc('ngayHetHan', !f.ngayHetHan)

  if (f.ngayHieuLuc && f.ngayHetHan && coNgayHetHan(f.loai)) {
    if (f.ngayHetHan < f.ngayHieuLuc) loi.ngayHetHan = { ma: 'E0011' }
    else if (f.loai === 'THU_VIEC' && nc.soNgayThuViecToiDa && soNgayLich(f.ngayHieuLuc, f.ngayHetHan) > nc.soNgayThuViecToiDa)
      loi.ngayHetHan = { ma: 'E6003', thamSo: { n: nc.soNgayThuViecToiDa } }
    else if (f.loai === 'XAC_DINH_THOI_HAN'
      && f.ngayHetHan > congNgay(congThang(f.ngayHieuLuc, NGUONG_HOP_DONG.xdthThoiHanToiDaThang), -1))
      loi.ngayHetHan = { ma: 'E6005' }
  }
  if (nc.goiY?.loaiBiKhoa.includes(f.loai) && f.hopDongTruocId === null)
    loi.loai = { ma: f.loai === 'THU_VIEC' ? 'E6035' : 'E6006' }

  const kiemTien = (k: TruongHopDong, s: string, duong: boolean) => {
    const v = docSoTien(s)
    if (v === null) { if (duong) batBuoc(k, true); return }
    if (Number.isNaN(v)) loi[k] = { ma: 'E5102' }
    else if (duong && v <= 0) loi[k] = { ma: 'E6033' }
  }
  if (f.loai === 'THU_VIEC') {
    kiemTien('luongCoBanChinhThuc', f.luongCoBanChinhThuc, true)
    kiemTien('luongHieuQuaChinhThuc', f.luongHieuQuaChinhThuc, false)
    const tl = docSoThapPhan(f.tyLeLuongThuViec)
    if (!f.tyLeLuongThuViec.trim()) batBuoc('tyLeLuongThuViec', true)
    else if (tl === null || tl < tyLeThuViecToiThieu(nc) || tl > 100) loi.tyLeLuongThuViec = { ma: 'E6004' }
  } else {
    kiemTien('luongCoBan', f.luongCoBan, true)
    kiemTien('luongHieuQua', f.luongHieuQua, false)
  }
  kiemTien('luongDongBaoHiem', f.luongDongBaoHiem, true)
  const toiThieu = nc.goiY ? (f.hinhThucTraLuong === 'THEO_GIO' ? nc.goiY.mucGioToiThieuVung : nc.goiY.luongToiThieuVung) : 0
  if (!loi.luongDongBaoHiem && toiThieu > 0 && so(f.luongDongBaoHiem) < toiThieu)
    loi.luongDongBaoHiem = { ma: 'E6007' }

  const dsLoai = f.phuCap.map((p) => p.loaiPhuCapId)
  const giaTriSai = (p: DongPhuCap) => {
    const tyLe = p.loaiPhuCapId !== null && traLoai(p.loaiPhuCapId)?.donViTinh === 'TY_LE'
    const v = tyLe ? docSoThapPhan(p.giaTri) : docSoTien(p.giaTri)
    return v === null || Number.isNaN(v) || v < 0 || (tyLe && v === 0) // Q11: tỷ lệ > 0, không giới hạn trên
  }
  if (dsLoai.some((id) => id === null) || new Set(dsLoai).size !== dsLoai.length || f.phuCap.some(giaTriSai))
    loi.phuCap = { ma: 'E6036' }
  return loi
}

/** Cảnh báo không chặn ở khung "Trước khi lưu" (W6002, W6008, W6009). */
export function canhBaoHopDong(
  f: FormHopDong, traLoai: TraLoaiPhuCap, nc: NguCanhKiemTra,
): { ma: string; thamSo?: Record<string, number> }[] {
  const kq: { ma: string; thamSo?: Record<string, number> }[] = []
  const l = tongHopLuong(f, traLoai)
  if (l.baoHiem > l.coBan + l.phuCapTinhBh && l.coBan > 0) kq.push({ ma: 'W6002' })
  const lanNay = (nc.goiY?.soLanXacDinhThoiHanLienTiep ?? 0) + 1
  if (f.loai === 'XAC_DINH_THOI_HAN' && f.hopDongTruocId !== null && lanNay === NGUONG_HOP_DONG.xdthSoLanToiDa)
    kq.push({ ma: 'W6008', thamSo: { lan: lanNay, toiDa: NGUONG_HOP_DONG.xdthSoLanToiDa } })
  if (nc.goiY && f.nhomLaoDong && f.nhomLaoDong !== nc.goiY.nhomLaoDongGoiY) kq.push({ ma: 'W6009' })
  return kq
}

function thongTin(f: FormHopDong, traLoai: TraLoaiPhuCap) {
  const thuViec = f.loai === 'THU_VIEC'
  const { coBan, hieuQua } = luongApDung(f)
  return {
    loai: f.loai, hopDongTruocId: f.hopDongTruocId, ngayKy: f.ngayKy, ngayHieuLuc: f.ngayHieuLuc,
    ngayHetHan: coNgayHetHan(f.loai) ? rongThanhNull(f.ngayHetHan) : null,
    chucDanhId: f.chucDanhId ?? 0, boPhanId: f.boPhanId ?? 0, nhomLaoDong: f.nhomLaoDong, hinhThucTraLuong: f.hinhThucTraLuong,
    luongCoBan: coBan, luongHieuQua: hieuQua, luongDongBaoHiem: so(f.luongDongBaoHiem),
    tyLeLuongThuViec: thuViec ? docSoThapPhan(f.tyLeLuongThuViec) : null,
    luongCoBanChinhThuc: thuViec ? docSoTien(f.luongCoBanChinhThuc) : null,
    luongHieuQuaChinhThuc: thuViec ? so(f.luongHieuQuaChinhThuc) : null,
    phuCap: f.phuCap.map((p) => {
      const tyLe = p.loaiPhuCapId !== null && traLoai(p.loaiPhuCapId)?.donViTinh === 'TY_LE'
      return { loaiPhuCapId: p.loaiPhuCapId ?? 0, soTien: tyLe ? null : so(p.giaTri), tyLe: tyLe ? soLe(p.giaTri) : null }
    }),
    diaDiemLamViec: rongThanhNull(f.diaDiemLamViec), thoiGioLamViec: rongThanhNull(f.thoiGioLamViec), ghiChu: rongThanhNull(f.ghiChu),
  }
}

export const inputTaoHopDong = (f: FormHopDong, traLoai: TraLoaiPhuCap): TaoHopDongLaoDongInput =>
  ({ ...thongTin(f, traLoai), nhanVienId: f.nhanVienId ?? 0 })
export const inputCapNhatHopDong = (f: FormHopDong, traLoai: TraLoaiPhuCap, id: number, rowVersion: string): CapNhatHopDongInput =>
  ({ ...thongTin(f, traLoai), id, rowVersion })

/** Mã lỗi backend gắn về ô form (forms-state.md). */
export const MA_LOI_THEO_TRUONG: Readonly<Record<string, TruongHopDong>> = {
  THU_VIEC_VUOT_THOI_HAN: 'ngayHetHan',
  HOP_DONG_VUOT_THOI_HAN_TOI_DA: 'ngayHetHan',
  KHOANG_NGAY_KHONG_HOP_LE: 'ngayHetHan',
  HOP_DONG_CHONG_THOI_GIAN: 'ngayHieuLuc',
  LUONG_THU_VIEC_DUOI_TY_LE: 'tyLeLuongThuViec',
  LUONG_DONG_BH_DUOI_TOI_THIEU_VUNG: 'luongDongBaoHiem',
  VUOT_SO_LAN_HD_XAC_DINH_THOI_HAN: 'loai',
  DA_THU_VIEC_CHUC_DANH: 'loai',
  PHU_CAP_SAI_DON_VI_TINH: 'phuCap',
}
