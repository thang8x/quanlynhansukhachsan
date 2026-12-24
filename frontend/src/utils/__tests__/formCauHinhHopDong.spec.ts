import { describe, expect, it } from 'vitest'
import {
  formLoaiPhuCapRong, formLuongToiThieuVungRong, formNguoiKyRong, inputLoaiPhuCap, inputLuongToiThieuVung, inputNguoiKy,
  kiemTraLoaiPhuCap, kiemTraLuongToiThieuVung, kiemTraNguoiKy, kiemTraThongTinDonVi, formTuThongTinDonVi,
} from '@/utils/formCauHinhHopDong'

const ten = (k: string) => k

describe('form loại phụ cấp', () => {
  it('bắt buộc mã, tên; mức miễn thuế phải là số', () => {
    const loi = kiemTraLoaiPhuCap({ ...formLoaiPhuCapRong(), mucMienThue: 'abc' }, ten)
    expect(loi.ma?.ma).toBe('E0010')
    expect(loi.ten?.ma).toBe('E0010')
    expect(loi.mucMienThue?.ma).toBe('E5102')
  })
  it('chuẩn hóa mã in hoa, mức miễn thuế rỗng ⇒ null', () => {
    const input = inputLoaiPhuCap({ ...formLoaiPhuCapRong(), ma: ' ca_dem ', ten: 'Ca đêm' })
    expect(input).toMatchObject({ ma: 'CA_DEM', ten: 'Ca đêm', mucMienThue: null, cachTinh: 'THEO_THANG' })
  })
  it('đơn vị tính: số tiền không gửi cơ sở tính; tỷ lệ gửi cơ sở tính đã chọn', () => {
    expect(inputLoaiPhuCap({ ...formLoaiPhuCapRong(), ma: 'X', ten: 'X' })).toMatchObject({ donViTinh: 'SO_TIEN', coSoTinh: null })
    const tyLe = { ...formLoaiPhuCapRong(), ma: 'X', ten: 'X', donViTinh: 'TY_LE' as const, coSoTinh: 'LUONG_THOA_THUAN' as const }
    expect(inputLoaiPhuCap(tyLe)).toMatchObject({ donViTinh: 'TY_LE', coSoTinh: 'LUONG_THOA_THUAN' })
  })
})

describe('form người ký (BR-41)', () => {
  it('TC-KY-03: không đại diện pháp luật thiếu giấy ủy quyền ⇒ E6029', () => {
    const f = { ...formNguoiKyRong('2026-12-21'), hoTen: 'Lê Thu Hà', chucVu: 'Phó TGĐ', laDaiDienPhapLuat: false }
    expect(kiemTraNguoiKy(f, ten).soGiayUyQuyen?.ma).toBe('E6029')
    expect(kiemTraNguoiKy({ ...f, soGiayUyQuyen: '12/2026/UQ' }, ten)).toEqual({})
  })
  it('hết hiệu lực trước ngày bắt đầu ⇒ E0011', () => {
    const f = { ...formNguoiKyRong('2026-12-21'), hoTen: 'A', chucVu: 'GM', hieuLucDen: '2026-12-01' }
    expect(kiemTraNguoiKy(f, ten).hieuLucDen?.ma).toBe('E0011')
  })
  it('đại diện pháp luật ⇒ không gửi thông tin ủy quyền', () => {
    const f = { ...formNguoiKyRong('2026-12-21'), hoTen: 'A', chucVu: 'GM', soGiayUyQuyen: 'x', ngayUyQuyen: '2026-01-01' }
    expect(inputNguoiKy(f)).toMatchObject({ soGiayUyQuyen: null, ngayUyQuyen: null, hieuLucDen: null })
  })
})

describe('form thông tin đơn vị', () => {
  it('bắt buộc tên pháp nhân, email đúng dạng', () => {
    const f = formTuThongTinDonVi({
      tenPhapNhan: '', tenVietTat: null, maSoThue: null, diaChi: null, dienThoai: null, email: 'sai', soTaiKhoan: null,
      nganHang: null, vung: 'I', diaDiemLamViecMacDinh: null, thoiGioLamViecBo: null, thoiGioLamViecXoayCa: null, rowVersion: 'x',
    })
    const loi = kiemTraThongTinDonVi(f, ten)
    expect(loi.tenPhapNhan?.ma).toBe('E0010')
    expect(loi.email?.ma).toBe('E6034')
  })
})

describe('form lương tối thiểu vùng', () => {
  it('mức phải dương; đọc đúng số thập phân của mức giờ', () => {
    const f = { ...formLuongToiThieuVungRong('I'), mucThang: '0', mucGio: '25500.5', ngayHieuLuc: '2027-01-01' }
    expect(kiemTraLuongToiThieuVung(f, ten).mucThang?.ma).toBe('E6033')
    const ok = { ...f, mucThang: '5310000' }
    expect(kiemTraLuongToiThieuVung(ok, ten)).toEqual({})
    expect(inputLuongToiThieuVung(ok)).toMatchObject({ mucThang: 5_310_000, mucGio: 25500.5, canCu: null })
  })
})
