import type {
  BaoHiemThueNhanVienInput,
  CongViecNhanVienInput,
  DinhDanhNhanVienInput,
  GiayToNhanVienInput,
  GioiTinh,
  LienHeNhanVienInput,
  LoaiHinhLamViec,
  NganHangNhanVienInput,
  NhanThanNhanVienInput,
  NhanVienChiTietFieldsFragment,
  NhomLaoDong,
  TinhTrangCuTru,
  TinhTrangHonNhan,
} from '@/graphql/generated/graphql'

/**
 * Form hồ sơ NV dùng chung cho drawer sửa theo tab (F2B.2) và wizard tạo (F2B.3).
 * Kiểm tra phía client khớp `DinhDangNhanVien` / `ApDungTabNhanVien` ở backend (backend vẫn kiểm lại).
 */
export type TabHoSo = 'dinhDanh' | 'nhanThan' | 'giayTo' | 'baoHiemThue' | 'lienHe' | 'nganHang' | 'congViec'

export interface FormNhanVien {
  hoTen: string
  gioiTinh: GioiTinh | null
  ngaySinh: string
  quocTichId: number | null
  danTocId: number | null
  tonGiaoId: number | null
  trinhDoHocVanId: number | null
  tinhTrangHonNhan: TinhTrangHonNhan | null
  noiSinhTinhThanhId: number | null
  noiSinhChiTiet: string
  queQuanTinhThanhId: number | null
  queQuanChiTiet: string
  soCCCD: string
  ngayCapCCCD: string
  noiCapCCCD: string
  maSoThue: string
  maSoBHXH: string
  noiKCBMa: string
  noiKCBTen: string
  ngayThamGiaBHXH: string
  tinhTrangCuTru: TinhTrangCuTru
  laDoanVienCongDoan: boolean
  soDienThoai: string
  email: string
  diaChiThuongTru: string
  diaChiTamTru: string
  lienHeKhanCapTen: string
  lienHeKhanCapSdt: string
  nganHangId: number | null
  chiNhanhNganHang: string
  soTaiKhoan: string
  chuTaiKhoan: string
  boPhanId: number | null
  chucDanhId: number | null
  capBacId: number | null
  nhomLaoDong: NhomLaoDong | null
  ngayVaoLam: string
  loaiHinhLamViec: LoaiHinhLamViec | null
  quanLyTrucTiepId: number | null
}

export type LoiForm = Partial<Record<keyof FormNhanVien, string>>

export const DO_DAI = { hoTen: 150, chiTiet: 200, diaChi: 500, email: 256, soTaiKhoan: 30, noiKcbMa: 10, lyDo: 500 } as const
export const TUOI_TOI_THIEU = 15
export const SO_NGAY_VAO_LAM_TOI_DA = 60

export function formTrong(): FormNhanVien {
  return {
    hoTen: '', gioiTinh: null, ngaySinh: '',
    quocTichId: null, danTocId: null, tonGiaoId: null, trinhDoHocVanId: null, tinhTrangHonNhan: null,
    noiSinhTinhThanhId: null, noiSinhChiTiet: '', queQuanTinhThanhId: null, queQuanChiTiet: '',
    soCCCD: '', ngayCapCCCD: '', noiCapCCCD: '', maSoThue: '',
    maSoBHXH: '', noiKCBMa: '', noiKCBTen: '', ngayThamGiaBHXH: '', tinhTrangCuTru: 'CU_TRU', laDoanVienCongDoan: false,
    soDienThoai: '', email: '', diaChiThuongTru: '', diaChiTamTru: '', lienHeKhanCapTen: '', lienHeKhanCapSdt: '',
    nganHangId: null, chiNhanhNganHang: '', soTaiKhoan: '', chuTaiKhoan: '',
    boPhanId: null, chucDanhId: null, capBacId: null, nhomLaoDong: null, ngayVaoLam: '', loaiHinhLamViec: 'TOAN_THOI_GIAN',
    quanLyTrucTiepId: null,
  }
}

const s = (v: string | null | undefined): string => v ?? ''

export function formTuChiTiet(nv: NhanVienChiTietFieldsFragment): FormNhanVien {
  return {
    hoTen: nv.hoTen, gioiTinh: nv.gioiTinh, ngaySinh: nv.ngaySinh,
    quocTichId: nv.quocTichId ?? null, danTocId: nv.danTocId ?? null, tonGiaoId: nv.tonGiaoId ?? null,
    trinhDoHocVanId: nv.trinhDoHocVanId ?? null, tinhTrangHonNhan: nv.tinhTrangHonNhan ?? null,
    noiSinhTinhThanhId: nv.noiSinhTinhThanhId ?? null, noiSinhChiTiet: s(nv.noiSinhChiTiet),
    queQuanTinhThanhId: nv.queQuanTinhThanhId ?? null, queQuanChiTiet: s(nv.queQuanChiTiet),
    soCCCD: s(nv.soCCCD), ngayCapCCCD: s(nv.ngayCapCCCD), noiCapCCCD: s(nv.noiCapCCCD), maSoThue: s(nv.maSoThue),
    maSoBHXH: s(nv.maSoBHXH), noiKCBMa: s(nv.noiKCBMa), noiKCBTen: s(nv.noiKCBTen), ngayThamGiaBHXH: s(nv.ngayThamGiaBHXH),
    tinhTrangCuTru: nv.tinhTrangCuTru, laDoanVienCongDoan: nv.laDoanVienCongDoan,
    soDienThoai: s(nv.soDienThoai), email: s(nv.email), diaChiThuongTru: s(nv.diaChiThuongTru), diaChiTamTru: s(nv.diaChiTamTru),
    lienHeKhanCapTen: s(nv.lienHeKhanCapTen), lienHeKhanCapSdt: s(nv.lienHeKhanCapSdt),
    nganHangId: nv.nganHangId ?? null, chiNhanhNganHang: s(nv.chiNhanhNganHang), soTaiKhoan: s(nv.soTaiKhoan),
    chuTaiKhoan: s(nv.chuTaiKhoan),
    boPhanId: nv.boPhanId, chucDanhId: nv.chucDanhId, capBacId: nv.capBacId ?? null, nhomLaoDong: nv.nhomLaoDong,
    ngayVaoLam: nv.ngayVaoLam, loaiHinhLamViec: nv.loaiHinhLamViec, quanLyTrucTiepId: nv.quanLyTrucTiepId ?? null,
  }
}

// ── Kiểm tra định dạng (khớp regex backend) ──
const MAU = {
  cccd: /^\d{12}$/,
  mst: /^(\d{10}|\d{12})$/,
  bhxh: /^\d{10}$/,
  sdt: /^(0\d{9,10}|\+84\d{9,10})$/,
  email: /^[^@\s]+@[^@\s]+\.[^@\s]+$/,
} as const
const boKhoangTrang = (v: string): string => v.replace(/[\s.-]/g, '')

/** Tuổi tròn tại `ngay` (chuỗi yyyy-MM-dd). */
export function tinhTuoi(ngaySinh: string, ngay: string): number {
  const [y1, m1, d1] = ngaySinh.split('-').map(Number)
  const [y2, m2, d2] = ngay.split('-').map(Number)
  if (!y1 || !m1 || !d1 || !y2 || !m2 || !d2) return 0
  return y2 - y1 - (m2 < m1 || (m2 === m1 && d2 < d1) ? 1 : 0)
}

function congNgay(ngay: string, soNgay: number): string {
  const d = new Date(`${ngay}T00:00:00Z`)
  d.setUTCDate(d.getUTCDate() + soNgay)
  return d.toISOString().slice(0, 10)
}

export interface NguCanhKiemTra {
  /** Ngày hôm nay yyyy-MM-dd. */
  homNay: string
  /** Id danh mục quốc tịch "VN" – null khi chưa tải được (bỏ qua luật riêng cho người Việt). */
  quocTichVietNamId: number | null
}

function batBuoc(loi: LoiForm, k: keyof FormNhanVien, v: unknown, ten: string): void {
  if (v === null || v === '' || (typeof v === 'string' && !v.trim())) loi[k] = `Vui lòng nhập ${ten}.`
}
function doDai(loi: LoiForm, k: keyof FormNhanVien, v: string, toiDa: number): void {
  if (!loi[k] && v.trim().length > toiDa) loi[k] = `Tối đa ${toiDa} ký tự.`
}
function dinhDang(loi: LoiForm, k: keyof FormNhanVien, v: string, mau: RegExp, thongDiep: string, chuanHoa = true): void {
  const x = chuanHoa ? boKhoangTrang(v) : v.trim()
  if (!loi[k] && x && !mau.test(x)) loi[k] = thongDiep
}

/** Kiểm tra các tab được chọn; trả object lỗi theo trường (rỗng = hợp lệ). */
export function kiemTraForm(f: FormNhanVien, tabs: readonly TabHoSo[], ctx: NguCanhKiemTra): LoiForm {
  const loi: LoiForm = {}
  const co = (t: TabHoSo) => tabs.includes(t)
  const laVN = ctx.quocTichVietNamId !== null && (f.quocTichId ?? ctx.quocTichVietNamId) === ctx.quocTichVietNamId

  if (co('dinhDanh')) {
    batBuoc(loi, 'hoTen', f.hoTen, 'họ tên')
    doDai(loi, 'hoTen', f.hoTen, DO_DAI.hoTen)
    if (!f.gioiTinh) loi.gioiTinh = 'Vui lòng chọn giới tính.'
    batBuoc(loi, 'ngaySinh', f.ngaySinh, 'ngày sinh')
    if (!loi.ngaySinh && f.ngaySinh > ctx.homNay) loi.ngaySinh = 'Ngày sinh không được ở tương lai.'
    const moc = f.ngayVaoLam || ctx.homNay
    if (!loi.ngaySinh && tinhTuoi(f.ngaySinh, moc) < TUOI_TOI_THIEU)
      loi.ngaySinh = `Người lao động phải đủ ${TUOI_TOI_THIEU} tuổi.`
  }
  if (co('nhanThan')) {
    if (laVN && !f.danTocId) loi.danTocId = 'Vui lòng chọn dân tộc.'
    if (laVN && !f.noiSinhTinhThanhId) loi.noiSinhTinhThanhId = 'Vui lòng chọn tỉnh/thành nơi sinh.'
    if (!laVN && !f.noiSinhTinhThanhId && !f.noiSinhChiTiet.trim()) loi.noiSinhChiTiet = 'Vui lòng nhập nơi sinh.'
    doDai(loi, 'noiSinhChiTiet', f.noiSinhChiTiet, DO_DAI.chiTiet)
    doDai(loi, 'queQuanChiTiet', f.queQuanChiTiet, DO_DAI.chiTiet)
  }
  if (co('giayTo')) {
    if (laVN) batBuoc(loi, 'soCCCD', f.soCCCD, 'số CCCD')
    dinhDang(loi, 'soCCCD', f.soCCCD, MAU.cccd, 'CCCD gồm 12 chữ số.')
    if (f.soCCCD.trim()) {
      batBuoc(loi, 'ngayCapCCCD', f.ngayCapCCCD, 'ngày cấp')
      batBuoc(loi, 'noiCapCCCD', f.noiCapCCCD, 'nơi cấp')
    }
    if (!loi.ngayCapCCCD && f.ngayCapCCCD > ctx.homNay) loi.ngayCapCCCD = 'Ngày cấp không được ở tương lai.'
    doDai(loi, 'noiCapCCCD', f.noiCapCCCD, DO_DAI.chiTiet)
    dinhDang(loi, 'maSoThue', f.maSoThue, MAU.mst, 'Mã số thuế gồm 10 hoặc 12 chữ số.')
  }
  if (co('baoHiemThue')) {
    dinhDang(loi, 'maSoBHXH', f.maSoBHXH, MAU.bhxh, 'Mã số BHXH gồm 10 chữ số.')
    doDai(loi, 'noiKCBMa', f.noiKCBMa, DO_DAI.noiKcbMa)
    doDai(loi, 'noiKCBTen', f.noiKCBTen, DO_DAI.chiTiet)
  }
  if (co('lienHe')) {
    batBuoc(loi, 'soDienThoai', f.soDienThoai, 'số điện thoại')
    dinhDang(loi, 'soDienThoai', f.soDienThoai, MAU.sdt, 'Số điện thoại không hợp lệ.')
    dinhDang(loi, 'email', f.email, MAU.email, 'Email không hợp lệ.', false)
    doDai(loi, 'email', f.email, DO_DAI.email)
    doDai(loi, 'diaChiThuongTru', f.diaChiThuongTru, DO_DAI.diaChi)
    doDai(loi, 'diaChiTamTru', f.diaChiTamTru, DO_DAI.diaChi)
    doDai(loi, 'lienHeKhanCapTen', f.lienHeKhanCapTen, DO_DAI.hoTen)
    dinhDang(loi, 'lienHeKhanCapSdt', f.lienHeKhanCapSdt, MAU.sdt, 'Số điện thoại không hợp lệ.')
  }
  if (co('nganHang')) {
    doDai(loi, 'soTaiKhoan', f.soTaiKhoan, DO_DAI.soTaiKhoan)
    if (f.soTaiKhoan.trim() && !f.nganHangId) loi.nganHangId = 'Vui lòng chọn ngân hàng.'
  }
  if (co('congViec')) {
    if (!f.boPhanId) loi.boPhanId = 'Vui lòng chọn bộ phận.'
    if (!f.chucDanhId) loi.chucDanhId = 'Vui lòng chọn chức danh.'
    if (!f.loaiHinhLamViec) loi.loaiHinhLamViec = 'Vui lòng chọn loại hình.'
    batBuoc(loi, 'ngayVaoLam', f.ngayVaoLam, 'ngày vào làm')
    if (!loi.ngayVaoLam && f.ngayVaoLam > congNgay(ctx.homNay, SO_NGAY_VAO_LAM_TOI_DA))
      loi.ngayVaoLam = `Ngày vào làm không được sau hôm nay quá ${SO_NGAY_VAO_LAM_TOI_DA} ngày.`
  }
  return loi
}

const n = (v: string): string | null => (v.trim() ? v.trim() : null)
const so = (v: string): string | null => (v.trim() ? boKhoangTrang(v) : null)

export const sangDinhDanh = (f: FormNhanVien): DinhDanhNhanVienInput => ({
  hoTen: f.hoTen.trim(), gioiTinh: f.gioiTinh ?? 'NAM', ngaySinh: f.ngaySinh,
})
export const sangNhanThan = (f: FormNhanVien): NhanThanNhanVienInput => ({
  quocTichId: f.quocTichId, danTocId: f.danTocId, tonGiaoId: f.tonGiaoId, trinhDoHocVanId: f.trinhDoHocVanId,
  tinhTrangHonNhan: f.tinhTrangHonNhan, noiSinhTinhThanhId: f.noiSinhTinhThanhId, noiSinhChiTiet: n(f.noiSinhChiTiet),
  queQuanTinhThanhId: f.queQuanTinhThanhId, queQuanChiTiet: n(f.queQuanChiTiet),
})
export const sangGiayTo = (f: FormNhanVien): GiayToNhanVienInput => ({
  soCCCD: so(f.soCCCD), ngayCapCCCD: f.ngayCapCCCD || null, noiCapCCCD: n(f.noiCapCCCD), maSoThue: so(f.maSoThue),
})
export const sangBaoHiemThue = (f: FormNhanVien): BaoHiemThueNhanVienInput => ({
  maSoBHXH: so(f.maSoBHXH), noiKCBMa: n(f.noiKCBMa), noiKCBTen: n(f.noiKCBTen), ngayThamGiaBHXH: f.ngayThamGiaBHXH || null,
  tinhTrangCuTru: f.tinhTrangCuTru, laDoanVienCongDoan: f.laDoanVienCongDoan,
})
export const sangLienHe = (f: FormNhanVien): LienHeNhanVienInput => ({
  soDienThoai: boKhoangTrang(f.soDienThoai), email: n(f.email), diaChiThuongTru: n(f.diaChiThuongTru),
  diaChiTamTru: n(f.diaChiTamTru), lienHeKhanCapTen: n(f.lienHeKhanCapTen), lienHeKhanCapSdt: so(f.lienHeKhanCapSdt),
})
export const sangNganHang = (f: FormNhanVien): NganHangNhanVienInput => ({
  nganHangId: f.nganHangId, chiNhanhNganHang: n(f.chiNhanhNganHang), soTaiKhoan: so(f.soTaiKhoan), chuTaiKhoan: n(f.chuTaiKhoan),
})
export const sangCongViec = (f: FormNhanVien): CongViecNhanVienInput => ({
  boPhanId: f.boPhanId ?? 0, chucDanhId: f.chucDanhId ?? 0, capBacId: f.capBacId, nhomLaoDong: f.nhomLaoDong,
  ngayVaoLam: f.ngayVaoLam, loaiHinhLamViec: f.loaiHinhLamViec ?? 'TOAN_THOI_GIAN', quanLyTrucTiepId: f.quanLyTrucTiepId,
})

/** Mã lỗi backend → trường để hiện lỗi ngay dưới ô nhập. */
export const TRUONG_THEO_MA_LOI: Readonly<Record<string, keyof FormNhanVien>> = {
  CCCD_DA_TON_TAI: 'soCCCD',
  MA_SO_THUE_DA_TON_TAI: 'maSoThue',
  MA_SO_BHXH_DA_TON_TAI: 'maSoBHXH',
  CHUA_DU_TUOI_LAO_DONG: 'ngaySinh',
  NOI_SINH_BAT_BUOC: 'noiSinhTinhThanhId',
  CHUC_DANH_KHONG_THUOC_BO_PHAN: 'chucDanhId',
  BO_PHAN_DA_NGUNG: 'boPhanId',
}

const TRUONG_THEO_TAB: Readonly<Record<TabHoSo, readonly (keyof FormNhanVien)[]>> = {
  dinhDanh: ['hoTen', 'gioiTinh', 'ngaySinh'],
  nhanThan: ['quocTichId', 'danTocId', 'tonGiaoId', 'trinhDoHocVanId', 'tinhTrangHonNhan',
    'noiSinhTinhThanhId', 'noiSinhChiTiet', 'queQuanTinhThanhId', 'queQuanChiTiet'],
  giayTo: ['soCCCD', 'ngayCapCCCD', 'noiCapCCCD', 'maSoThue'],
  baoHiemThue: ['maSoBHXH', 'noiKCBMa', 'noiKCBTen', 'ngayThamGiaBHXH', 'tinhTrangCuTru', 'laDoanVienCongDoan'],
  lienHe: ['soDienThoai', 'email', 'diaChiThuongTru', 'diaChiTamTru', 'lienHeKhanCapTen', 'lienHeKhanCapSdt'],
  nganHang: ['nganHangId', 'chiNhanhNganHang', 'soTaiKhoan', 'chuTaiKhoan'],
  congViec: ['boPhanId', 'chucDanhId', 'capBacId', 'nhomLaoDong', 'ngayVaoLam', 'loaiHinhLamViec', 'quanLyTrucTiepId'],
}

/** Tab chứa một trường (để wizard nhảy về đúng bước khi có lỗi). */
export function tabCuaTruong(truong: keyof FormNhanVien): TabHoSo {
  return (Object.keys(TRUONG_THEO_TAB) as TabHoSo[]).find((t) => TRUONG_THEO_TAB[t].includes(truong)) ?? 'dinhDanh'
}
