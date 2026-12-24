import { describe, expect, it } from 'vitest'
import {
  congNgay, dauTuan, donViChoPhep, formLoaiNghiRong, formNgayLeRong, formTuLoaiNghi, inputLoaiNghi, kiemTraLoaiNghi,
  kiemTraNgayLe, quyTheoNhom, thuCuaNgay,
} from '@/utils/formNghiPhep'
import type { LoaiNghiPhepFieldsFragment } from '@/graphql/generated/graphql'

const ten = (k: string) => k

describe('form loại nghỉ (FR-NP-01)', () => {
  it('bắt buộc mã, tên khi tạo; mã sai định dạng ⇒ E7027', () => {
    const rong = kiemTraLoaiNghi(formLoaiNghiRong(), ten, false)
    expect(rong.ma?.ma).toBe('E0010')
    expect(rong.ten?.ma).toBe('E0010')
    expect(kiemTraLoaiNghi({ ...formLoaiNghiRong(), ma: 'co-gach', ten: 'X' }, ten, false).ma?.ma).toBe('E7027')
    expect(kiemTraLoaiNghi({ ...formLoaiNghiRong(), ma: '', ten: 'X' }, ten, true).ma).toBeUndefined()
  })

  it('số ngày phải > 0 và bội số 0,5', () => {
    const f = { ...formLoaiNghiRong(), ma: 'HIEU_HY', ten: 'X', gioiHanNgay: '1.25', nguongCap2Ngay: '0' }
    const loi = kiemTraLoaiNghi(f, ten, false)
    expect(loi.gioiHanNgay?.ma).toBe('E5102')
    expect(loi.nguongCap2Ngay?.ma).toBe('E6033')
    expect(kiemTraLoaiNghi({ ...f, gioiHanNgay: '2.5', nguongCap2Ngay: '' }, ten, false)).toEqual({})
  })

  it('đơn vị giờ chỉ với nhóm nghỉ bù có trừ quỹ', () => {
    expect(donViChoPhep(true, 'NGHI_BU')).toContain('GIO')
    expect(donViChoPhep(false, 'NGHI_BU')).not.toContain('GIO')
    expect(donViChoPhep(true, 'PHEP_NAM')).not.toContain('GIO')
    const f = { ...formLoaiNghiRong(), ma: 'X_1', ten: 'X', nhom: 'OM_DAU' as const, donViToiThieu: 'GIO' as const }
    expect(kiemTraLoaiNghi(f, ten, false).donViToiThieu?.ma).toBe('E7028')
  })

  it('quỹ trừ theo nhóm; nhóm khác không gửi quỹ dù đánh dấu', () => {
    expect(quyTheoNhom('PHEP_NAM')).toBe('PHEP_NAM')
    expect(quyTheoNhom('OM_DAU')).toBeNull()
    const input = inputLoaiNghi({ ...formLoaiNghiRong(), ma: ' hieu_hy ', ten: ' Hiếu hỷ ', truQuy: true, gioiHanNgay: '2.5' })
    expect(input).toMatchObject({ ma: 'HIEU_HY', ten: 'Hiếu hỷ', quyTru: null, gioiHanNgay: 2.5, nguongCap2Ngay: null, thuTu: 100 })
  })

  it('dựng form từ bản ghi giữ số thập phân dạng chuỗi chuẩn', () => {
    const x: LoaiNghiPhepFieldsFragment = {
      id: 1, ma: 'PHEP_NAM', ten: 'Phép năm', nhom: 'PHEP_NAM', traLuong: 'DOANH_NGHIEP',
      quyTru: 'PHEP_NAM', donViToiThieu: 'NUA_NGAY', gioiHanNgay: null, cachDemNgay: 'NGAY_LAM_VIEC', canGiayTo: false,
      nguongCap2Ngay: 5.5, thuTu: 10, dangSuDung: true, daSuDung: false, rowVersion: 'AA==',
    }
    expect(formTuLoaiNghi(x)).toMatchObject({ truQuy: true, gioiHanNgay: '', nguongCap2Ngay: '5.5', thuTu: '10' })
  })
})

describe('form ngày lễ (FR-CH-01)', () => {
  it('bắt buộc ngày và tên', () => {
    const loi = kiemTraNgayLe(formNgayLeRong(), ten)
    expect(loi.ngay?.ma).toBe('E0010')
    expect(loi.ten?.ma).toBe('E0010')
    expect(kiemTraNgayLe({ ngay: '2027-01-01', ten: 'Tết', loai: 'THEO_LUAT' }, ten)).toEqual({})
  })
})

describe('tiện ích ngày', () => {
  it('thứ, cộng ngày, đầu tuần không lệch múi giờ', () => {
    expect(thuCuaNgay('2026-12-13')).toBe(0)
    expect(thuCuaNgay('2026-12-07')).toBe(1)
    expect(congNgay('2026-12-31', 1)).toBe('2027-01-01')
    expect(dauTuan('2026-12-13')).toBe('2026-12-07')
    expect(dauTuan('2026-12-07')).toBe('2026-12-07')
  })
})
