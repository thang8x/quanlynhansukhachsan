import { describe, expect, it } from 'vitest'
import {
  buocTuQuery, docLoiNhap, docSoLuong, formDieuChinhRong, inputDieuChinh, kiemTraDieuChinh, laButToanGiam, loiHanTon,
  soDuTruocSau, thaoTacKyPhep,
} from '@/utils/formSoDu'
import type { SoDuNghiFieldsFragment } from '@/graphql/generated/graphql'

const ten = (k: string) => k

describe('form điều chỉnh số dư (FR-PN-05)', () => {
  it('bắt buộc NV, số lượng, lý do (E7026)', () => {
    const loi = kiemTraDieuChinh(formDieuChinhRong('2026-12-24'), ten)
    expect(loi.nhanVienId?.ma).toBe('E0010')
    expect(loi.soLuong?.ma).toBe('E0010')
    expect(loi.lyDo?.ma).toBe('E7026')
    expect(loi.namPhep).toBeUndefined()
  })

  it('số lượng khác 0, tối đa 2 chữ số thập phân, cho phép âm', () => {
    expect(docSoLuong('-1.5')).toBe(-1.5)
    expect(docSoLuong('0')).toBeNull()
    expect(docSoLuong('1.234')).toBeNull()
    expect(docSoLuong('abc')).toBeNull()
    const f = { ...formDieuChinhRong('2026-12-24', 3), soLuong: '0', lyDo: 'x' }
    expect(kiemTraDieuChinh(f, ten).soLuong?.ma).toBe('E5102')
  })

  it('năm phép bắt buộc với phép năm; hạn nghỉ bù không trước ngày hiệu lực', () => {
    const phep = { ...formDieuChinhRong('2026-12-24', 3), soLuong: '2', lyDo: 'x', namPhep: '' }
    expect(kiemTraDieuChinh(phep, ten).namPhep?.ma).toBe('E0010')
    const bu = { ...phep, loaiQuy: 'NGHI_BU' as const, ngayHetHan: '2026-12-01' }
    const loi = kiemTraDieuChinh(bu, ten)
    expect(loi.namPhep).toBeUndefined()
    expect(loi.ngayHetHan?.ma).toBe('E0011')
    expect(kiemTraDieuChinh({ ...bu, ngayHetHan: '' }, ten)).toEqual({})
  })

  it('dựng input: phép năm gửi năm, nghỉ bù gửi hạn', () => {
    const f = { ...formDieuChinhRong('2026-12-24', 7), soLuong: '-1.5', lyDo: ' sai sót ', ngayHetHan: '2027-03-01' }
    expect(inputDieuChinh(f)).toEqual({
      nhanVienId: 7, loaiQuy: 'PHEP_NAM', soLuong: -1.5, namPhep: 2026, ngayHieuLuc: '2026-12-24', ngayHetHan: null, lyDo: 'sai sót',
    })
    expect(inputDieuChinh({ ...f, loaiQuy: 'NGHI_BU' })).toMatchObject({ namPhep: null, ngayHetHan: '2027-03-01' })
  })

  it('xem trước số dư sau điều chỉnh theo quỹ', () => {
    const soDu = { conLai: 5, nghiBuConLai: 8 } as SoDuNghiFieldsFragment
    const f = { ...formDieuChinhRong('2026-12-24', 1), soLuong: '-1.25' }
    expect(soDuTruocSau(soDu, f)).toEqual({ truoc: 5, sau: 3.75 })
    expect(soDuTruocSau(soDu, { ...f, loaiQuy: 'NGHI_BU', soLuong: '' })).toEqual({ truoc: 8, sau: null })
    expect(soDuTruocSau(null, f)).toBeNull()
  })
})

describe('nhập số dư đầu kỳ (E7024)', () => {
  it('đọc "dòng: MÃ", bỏ mục sai dạng', () => {
    expect(docLoiNhap(['3: MA_NV_KHONG_TON_TAI', '0: TEP_RONG', 'linh tinh'])).toEqual([
      { dong: 3, ma: 'MA_NV_KHONG_TON_TAI' }, { dong: 0, ma: 'TEP_RONG' },
    ])
  })
})

describe('kỳ phép năm (v0.13)', () => {
  const ky = { nam: 2026, hanTon: '2027-03-31' }

  it('chốt năm chỉ sau 31/12/N khi Mở', () => {
    expect(thaoTacKyPhep({ ...ky, trangThai: 'MO' }, '2026-12-31').chotNam).toBe(false)
    expect(thaoTacKyPhep({ ...ky, trangThai: 'MO' }, '2027-01-01')).toEqual({
      chotNam: true, chotTon: false, moLai: false, suaHanTon: true,
    })
  })

  it('chốt tồn sau hạn tồn khi Đã chốt năm; đã chốt tồn thì không sửa hạn', () => {
    expect(thaoTacKyPhep({ ...ky, trangThai: 'DA_CHOT_NAM' }, '2027-03-31').chotTon).toBe(false)
    expect(thaoTacKyPhep({ ...ky, trangThai: 'DA_CHOT_NAM' }, '2027-04-01').chotTon).toBe(true)
    expect(thaoTacKyPhep({ ...ky, trangThai: 'DA_CHOT_TON' }, '2027-05-01')).toEqual({
      chotNam: false, chotTon: false, moLai: true, suaHanTon: false,
    })
  })

  it('hạn tồn phải sau 31/12/N', () => {
    expect(loiHanTon(2026, '')).toBe('E0010')
    expect(loiHanTon(2026, '2026-12-31')).toBe('E7033')
    expect(loiHanTon(2026, '2027-06-30')).toBeUndefined()
  })

  it('bước chốt từ query và bút toán giảm', () => {
    expect(buocTuQuery('chot-ton')).toBe('CHOT_TON')
    expect(buocTuQuery(undefined)).toBe('CHOT_NAM')
    expect(laButToanGiam('TAM_GIU', 1)).toBe(true)
    expect(laButToanGiam('CAP_PHEP', 12)).toBe(false)
    expect(laButToanGiam('DIEU_CHINH', -2)).toBe(true)
  })
})
