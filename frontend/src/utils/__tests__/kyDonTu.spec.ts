import { describe, expect, it } from 'vitest'
import type { DongTongHopThangFieldsFragment } from '@/graphql/generated/graphql'
import { conViecDo, cotNghi, cotOT, gioOT, kyKe, kyTuQuery, soNgayNghi, tongGioQuyDoi } from '../kyDonTu'

const dong = (p: Partial<DongTongHopThangFieldsFragment>): DongTongHopThangFieldsFragment => ({
  nhanVien: { id: 1, maNhanVien: 'NV1', hoTen: 'A', tenBoPhan: 'FO' },
  ngayNghiTheoLoai: [], gioOT: [], gioNghiBuQuyDoi: 0, gioPhanChenh: 0, gioHetHanChuyenTien: 0,
  ngayPhepThanhToan: 0, gioBuThanhToan: 0, ngayPhepTonQuyDoi: 0, thieuGiayTo: 0, ...p,
})

describe('kyDonTu', () => {
  it('kyKe qua năm hai chiều', () => {
    expect(kyKe({ nam: 2027, thang: 1 }, -1)).toEqual({ nam: 2026, thang: 12 })
    expect(kyKe({ nam: 2026, thang: 12 }, 1)).toEqual({ nam: 2027, thang: 1 })
    expect(kyKe({ nam: 2027, thang: 5 }, 0)).toEqual({ nam: 2027, thang: 5 })
  })

  it('kyTuQuery hợp lệ dùng query, sai ⇒ tháng trước hôm nay', () => {
    expect(kyTuQuery('2027', '3', '2027-06-10')).toEqual({ nam: 2027, thang: 3 })
    expect(kyTuQuery('2027', '13', '2027-06-10')).toEqual({ nam: 2027, thang: 5 })
    expect(kyTuQuery(undefined, undefined, '2027-01-04')).toEqual({ nam: 2026, thang: 12 })
  })

  it('cột nghỉ và OT động, sắp ổn định', () => {
    const ds = [
      dong({ ngayNghiTheoLoai: [{ ma: 'PHEP_NAM', soLuong: 2 }], gioOT: [{ loaiNgay: 'NGAY_LE', laDem: false, soGio: 2, gioQuyDoi: 6 }] }),
      dong({ ngayNghiTheoLoai: [{ ma: 'NGHI_BU', soLuong: 1 }],
        gioOT: [{ loaiNgay: 'NGAY_THUONG', laDem: true, soGio: 1, gioQuyDoi: 2.1 }, { loaiNgay: 'NGAY_THUONG', laDem: false, soGio: 3, gioQuyDoi: 4.5 }] }),
    ]
    expect(cotNghi(ds)).toEqual(['NGHI_BU', 'PHEP_NAM'])
    expect(cotOT(ds).map((c) => c.khoa)).toEqual(['NGAY_THUONG:ngay', 'NGAY_THUONG:dem', 'NGAY_LE:ngay'])
    expect(soNgayNghi(ds[0]!, 'PHEP_NAM')).toBe(2)
    expect(soNgayNghi(ds[0]!, 'NGHI_BU')).toBe(0)
    expect(gioOT(ds[1]!, cotOT(ds)[1]!)).toBe(1)
    expect(tongGioQuyDoi(ds[1]!)).toBe(6.6)
  })

  it('conViecDo', () => {
    expect(conViecDo({ donChoDuyet: 0, phieuChuaXacNhan: 0 })).toBe(false)
    expect(conViecDo({ donChoDuyet: 0, phieuChuaXacNhan: 2 })).toBe(true)
  })
})
