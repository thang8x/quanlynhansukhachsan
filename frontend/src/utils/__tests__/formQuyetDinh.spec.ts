import { describe, expect, it } from 'vitest'
import { docSoTien, formRong, kiemTraForm, nhomTruong, sangInputTao, type FormQuyetDinh } from '@/utils/formQuyetDinh'

const nhan = (k: string) => k
const form = (ghi: Partial<FormQuyetDinh>): FormQuyetDinh => ({ ...formRong(), nhanVienId: 7, ngayHieuLuc: '2026-12-20', ...ghi })

describe('formQuyetDinh', () => {
  it('nhóm trường theo loại', () => {
    expect(nhomTruong('DIEU_CHUYEN')).toBe('congTac')
    expect(nhomTruong('TIEP_NHAN')).toBe('congTac')
    expect(nhomTruong('MIEN_NHIEM')).toBe('chucVu')
    expect(nhomTruong('THOI_VIEC')).toBe('thoiViec')
    expect(nhomTruong('KY_LUAT')).toBe('tien')
    expect(nhomTruong(null)).toBe('khac')
  })

  it('docSoTien chấp nhận dấu phân cách, báo NaN khi sai', () => {
    expect(docSoTien('')).toBeNull()
    expect(docSoTien('1.500.000')).toBe(1500000)
    expect(docSoTien('2 000')).toBe(2000)
    expect(docSoTien('-5')).toBeNaN()
    expect(docSoTien('abc')).toBeNaN()
  })

  it('bắt buộc trường theo loại (E0010) và khoảng ngày (E0011)', () => {
    const loi = kiemTraForm(form({ loai: 'DIEU_CHUYEN', ngayHetHieuLuc: '2026-12-01' }), nhan)
    expect(Object.keys(loi).sort()).toEqual(['boPhanMoiId', 'chucDanhMoiId', 'ngayHetHieuLuc'])
    expect(loi.boPhanMoiId).toEqual({ ma: 'E0010', thamSo: { truong: 'boPhanMoi' } })
    expect(loi.ngayHetHieuLuc?.ma).toBe('E0011')

    expect(Object.keys(kiemTraForm(form({ loai: 'BO_NHIEM' }), nhan)).sort()).toEqual(['boPhanChucVuId', 'chucVuId'])
    expect(Object.keys(kiemTraForm(form({ loai: 'THOI_VIEC' }), nhan))).toEqual(['lyDoNghiViecId'])
    expect(Object.keys(kiemTraForm(form({ loai: 'KHEN_THUONG', soTien: 'x' }), nhan)).sort()).toEqual(['noiDung', 'soTien'])
    expect(kiemTraForm(form({ loai: 'KHEN_THUONG', noiDung: 'Nhân viên xuất sắc' }), nhan)).toEqual({})
  })

  it('sangInputTao chỉ gửi trường đúng nhóm, chuỗi rỗng ⇒ null', () => {
    const input = sangInputTao(form({
      loai: 'KY_LUAT', noiDung: ' Đi muộn ', soTien: '200.000', boPhanMoiId: 3, chucVuId: 2, laKiemNhiem: true,
    }))
    expect(input).toMatchObject({
      loai: 'KY_LUAT', nhanVienId: 7, noiDung: 'Đi muộn', soTien: 200000, soQuyetDinh: null, ngayHetHieuLuc: null,
      boPhanMoiId: null, chucVuId: null, laKiemNhiem: false,
    })
  })
})
