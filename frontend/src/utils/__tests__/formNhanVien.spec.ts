import { describe, expect, it } from 'vitest'
import {
  formTrong,
  kiemTraForm,
  sangGiayTo,
  sangLienHe,
  tabCuaTruong,
  tinhTuoi,
  type FormNhanVien,
} from '@/utils/formNhanVien'

const VN = 1
const ctx = { homNay: '2026-12-18', quocTichVietNamId: VN }

function hopLe(): FormNhanVien {
  return {
    ...formTrong(),
    hoTen: 'Trần Thị Bình',
    gioiTinh: 'NU',
    ngaySinh: '1999-03-04',
    danTocId: 10,
    noiSinhTinhThanhId: 20,
    soCCCD: '001099000111',
    ngayCapCCCD: '2021-05-01',
    noiCapCCCD: 'Cục CS QLHC về TTXH',
    soDienThoai: '0901 234 567',
    boPhanId: 3,
    chucDanhId: 4,
    ngayVaoLam: '2026-12-01',
  }
}
const TAT_CA = ['dinhDanh', 'nhanThan', 'giayTo', 'baoHiemThue', 'lienHe', 'nganHang', 'congViec'] as const

describe('tinhTuoi', () => {
  it('tính tuổi tròn theo ngày', () => {
    expect(tinhTuoi('2011-12-19', '2026-12-18')).toBe(14)
    expect(tinhTuoi('2011-12-18', '2026-12-18')).toBe(15)
    expect(tinhTuoi('', '2026-12-18')).toBe(0)
  })
})

describe('kiemTraForm', () => {
  it('form hợp lệ không có lỗi', () => {
    expect(kiemTraForm(hopLe(), TAT_CA, ctx)).toEqual({})
  })

  it('chỉ kiểm tra các tab được chọn', () => {
    const f = { ...hopLe(), hoTen: '', soDienThoai: '' }
    expect(Object.keys(kiemTraForm(f, ['lienHe'], ctx))).toEqual(['soDienThoai'])
  })

  it('người Việt bắt buộc CCCD, dân tộc, tỉnh nơi sinh (BR-08)', () => {
    const f = { ...hopLe(), soCCCD: '', danTocId: null, noiSinhTinhThanhId: null }
    const loi = kiemTraForm(f, TAT_CA, ctx)
    expect(loi.soCCCD).toBeTruthy()
    expect(loi.danTocId).toBeTruthy()
    expect(loi.noiSinhTinhThanhId).toBeTruthy()
  })

  it('người nước ngoài: không bắt buộc CCCD, cần nơi sinh chi tiết khi không chọn tỉnh', () => {
    const f = { ...hopLe(), quocTichId: 99, soCCCD: '', ngayCapCCCD: '', noiCapCCCD: '', danTocId: null, noiSinhTinhThanhId: null }
    const loi = kiemTraForm(f, TAT_CA, ctx)
    expect(loi.soCCCD).toBeUndefined()
    expect(loi.danTocId).toBeUndefined()
    expect(loi.noiSinhChiTiet).toBeTruthy()
  })

  it('định dạng CCCD / MST / BHXH / SĐT / email', () => {
    const f = { ...hopLe(), soCCCD: '12345', maSoThue: '123', maSoBHXH: '12', soDienThoai: '12345', email: 'abc' }
    const loi = kiemTraForm(f, TAT_CA, ctx)
    expect(Object.keys(loi).sort()).toEqual(['email', 'maSoBHXH', 'maSoThue', 'soCCCD', 'soDienThoai'])
  })

  it('chưa đủ 15 tuổi tại ngày vào làm', () => {
    expect(kiemTraForm({ ...hopLe(), ngaySinh: '2012-01-01' }, ['dinhDanh'], ctx).ngaySinh).toContain('15 tuổi')
  })

  it('ngày vào làm không quá 60 ngày sau hôm nay', () => {
    expect(kiemTraForm({ ...hopLe(), ngayVaoLam: '2027-02-16' }, ['congViec'], ctx).ngayVaoLam).toBeUndefined()
    expect(kiemTraForm({ ...hopLe(), ngayVaoLam: '2027-02-17' }, ['congViec'], ctx).ngayVaoLam).toBeTruthy()
  })

  it('có số tài khoản thì phải chọn ngân hàng', () => {
    expect(kiemTraForm({ ...hopLe(), soTaiKhoan: '0123456789' }, ['nganHang'], ctx).nganHangId).toBeTruthy()
  })
})

describe('chuyển form → input', () => {
  it('bỏ khoảng trắng trong số và rỗng thành null', () => {
    expect(sangLienHe(hopLe())).toMatchObject({ soDienThoai: '0901234567', email: null, diaChiTamTru: null })
    expect(sangGiayTo({ ...hopLe(), soCCCD: '001 099 000 111', maSoThue: '' })).toMatchObject({
      soCCCD: '001099000111',
      maSoThue: null,
    })
  })

  it('tabCuaTruong', () => {
    expect(tabCuaTruong('soCCCD')).toBe('giayTo')
    expect(tabCuaTruong('chucDanhId')).toBe('congViec')
    expect(tabCuaTruong('noiSinhTinhThanhId')).toBe('nhanThan')
  })
})
