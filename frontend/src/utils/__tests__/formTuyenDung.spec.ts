import { describe, expect, it } from 'vitest'
import { formPhieuRong, kiemTraPhieu, sangInputPhieu } from '@/utils/formPhieuNhuCau'
import { formHoSoRong, kiemTraDeNghi, kiemTraHoSo, kiemTraNhanViec, tuoi, type FormDeNghi, type FormNhanViec } from '@/utils/formHoSoTuyenDung'

const nhan = (k: string) => k
const HOM_NAY = '2026-12-21'

describe('kiemTraPhieu (BR-19)', () => {
  const hopLe = () => ({ ...formPhieuRong(), boPhanId: 1, chucDanhId: 2, nhomLaoDong: 'XOAY_CA' as const, lyDo: 'BO_SUNG_NHAN_LUC' as const, moTaCongViec: 'x', ngayCanCo: '2027-01-10' })
  it('hợp lệ ⇒ không lỗi; input bỏ trường không thuộc lý do', () => {
    const f = { ...hopLe(), nhanVienThayTheId: 9, luongDuKienTu: '7.000.000' }
    expect(kiemTraPhieu(f, nhan, HOM_NAY)).toEqual({})
    expect(sangInputPhieu(f)).toMatchObject({ nhanVienThayTheId: null, luongDuKienTu: 7_000_000, soLuong: 1 })
  })
  it('số lượng ngoài 1–50, thay thế thiếu NV, thời vụ ngược, lương từ > đến, cần có trước ngày lập', () => {
    const loi = kiemTraPhieu({ ...hopLe(), soLuong: '51', lyDo: 'THAY_THE', luongDuKienTu: '9000000', luongDuKienDen: '8000000', ngayCanCo: '2026-12-01' }, nhan, HOM_NAY)
    expect(Object.keys(loi).sort()).toEqual(['luongDuKien', 'ngayCanCo', 'nhanVienThayTheId', 'soLuong'])
    expect(kiemTraPhieu({ ...hopLe(), lyDo: 'THOI_VU', thoiVuTuNgay: '2027-02-01', thoiVuDenNgay: '2027-01-01' }, nhan, HOM_NAY).thoiVu?.ma).toBe('E0011')
  })
})

describe('kiemTraHoSo (BR-21)', () => {
  const hopLe = () => ({ ...formHoSoRong(HOM_NAY), phieuNhuCauTuyenDungId: 1, nguonUngTuyenId: 2, hoTen: 'An', ngaySinh: '2000-01-01', soDienThoai: '0912 345 678', dongYXuLyDuLieu: true })
  it('hợp lệ', () => expect(kiemTraHoSo(hopLe(), nhan, HOM_NAY, false)).toEqual({}))
  it('chưa đồng ý dữ liệu, dưới 15 tuổi, SĐT sai, giới thiệu nội bộ thiếu người giới thiệu', () => {
    const loi = kiemTraHoSo({ ...hopLe(), dongYXuLyDuLieu: false, ngaySinh: '2013-01-01', soDienThoai: '12345' }, nhan, HOM_NAY, true)
    expect(loi.dongYXuLyDuLieu?.ma).toBe('E5007')
    expect(loi.ngaySinh?.ma).toBe('E5106')
    expect(loi.soDienThoai?.ma).toBe('E5107')
    expect(loi.nguoiGioiThieuId?.ma).toBe('E0010')
  })
  it('tính tuổi theo ngày', () => {
    expect(tuoi('2011-12-22', HOM_NAY)).toBe(14)
    expect(tuoi('2011-12-21', HOM_NAY)).toBe(15)
  })
})

describe('kiemTraDeNghi (BR-23)', () => {
  const f = (): FormDeNghi => ({
    boPhanId: 1, chucDanhId: 2, capBacId: null, loaiHinhLamViec: 'TOAN_THOI_GIAN', nhomLaoDong: 'XOAY_CA',
    luongThuViec: '6.800.000', luongChinhThuc: '8.000.000', soNgayThuViec: '6', ngayVaoLamDuKien: '2027-01-05', hanPhanHoi: '2026-12-28', ghiChu: '',
  })
  it('hợp lệ', () => expect(kiemTraDeNghi(f(), nhan, HOM_NAY, 6)).toEqual({}))
  it('thử việc vượt hạn chức danh, lương thử việc dưới 85%', () => {
    expect(kiemTraDeNghi({ ...f(), soNgayThuViec: '30' }, nhan, HOM_NAY, 6).soNgayThuViec?.ma).toBe('E5010')
    expect(kiemTraDeNghi({ ...f(), luongThuViec: '6.000.000' }, nhan, HOM_NAY, 6).luongThuViec?.ma).toBe('E5011')
    expect(kiemTraDeNghi({ ...f(), luongThuViec: '6.000.000', soNgayThuViec: '0' }, nhan, HOM_NAY, 6)).toEqual({})
  })
})

describe('kiemTraNhanViec', () => {
  const rong: FormNhanViec = {
    soCCCD: '', ngayCapCCCD: '', noiCapCCCD: '', danTocId: null, tonGiaoId: null, tinhTrangHonNhan: null, diaChiThuongTru: '',
    diaChiTamTru: '', maSoThue: '', maSoBHXH: '', nganHangId: null, chiNhanhNganHang: '', soTaiKhoan: '', chuTaiKhoan: '',
    lienHeKhanCapTen: '', lienHeKhanCapSdt: '',
  }
  it('CCCD 12 số, MST 10/12 số, có số TK thì phải chọn ngân hàng', () => {
    const loi = kiemTraNhanViec({ ...rong, soCCCD: '123', maSoThue: '123', soTaiKhoan: '0123' }, HOM_NAY)
    expect([loi.soCCCD?.ma, loi.maSoThue?.ma, loi.nganHangId?.ma]).toEqual(['E5109', 'E5111', 'E5113'])
  })
})
