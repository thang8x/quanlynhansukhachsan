import { describe, expect, it } from 'vitest'
import type { TrangThaiBangCongKyFieldsFragment } from '@/graphql/generated/graphql'
import {
  canLyDoChot, dieuKienCanhBao, dieuKienChan, khoaMa, kyTuNgay, noiXuLyDieuKien, soHoacCham, tachChiTietDoiSoat,
} from '@/utils/bangCong'

const ky = (hanXacNhan: string | null, daXacNhan: boolean[]): TrangThaiBangCongKyFieldsFragment => ({
  nam: 2027, thang: 1, trangThaiKy: 'MO', hanXacNhan, thoiDiemTongHop: null,
  boPhan: daXacNhan.map((d, i) => ({
    boPhan: { id: i + 1, ma: `BP${i}`, ten: `BP ${i}` }, soNhanVien: 3, daXacNhan: d, nguoiXacNhan: null,
    thoiDiemXacNhan: null, ghiChu: null, soCanhBao: 0, rowVersion: null,
  })),
  dieuKienChot: [],
})

describe('bangCong utils (TC-FE-07)', () => {
  it('số 0 hiện chấm', () => {
    expect(soHoacCham(0)).toBe('·')
    expect(soHoacCham(2)).not.toBe('·')
  })

  it('phân loại điều kiện chặn / cảnh báo', () => {
    const ds = [
      { ma: 'E7021', dat: true, chan: true, soLuong: 0 },
      { ma: 'E8050', dat: false, chan: true, soLuong: 2 },
      { ma: 'DS-05', dat: false, chan: false, soLuong: 1 },
    ]
    expect(dieuKienChan(ds).map((x) => x.ma)).toEqual(['E8050'])
    expect(dieuKienCanhBao(ds).map((x) => x.ma)).toEqual(['DS-05'])
  })

  it('lý do bắt buộc chỉ khi quá hạn và còn bộ phận chưa xác nhận', () => {
    expect(canLyDoChot(ky('2027-02-02', [true, false]), '2027-02-02')).toBe(false)
    expect(canLyDoChot(ky('2027-02-02', [true, false]), '2027-02-03')).toBe(true)
    expect(canLyDoChot(ky('2027-02-02', [true, true]), '2027-02-03')).toBe(false)
    expect(canLyDoChot(ky(null, [false]), '2027-03-01')).toBe(false)
    expect(canLyDoChot(null, '2027-03-01')).toBe(false)
  })

  it('mã đối soát, chi tiết E8054, nơi xử lý, kỳ từ ngày', () => {
    expect(khoaMa('DS-03')).toBe('DS03')
    expect(tachChiTietDoiSoat('DS-02:4')).toEqual({ ma: 'DS-02', soLuong: 4 })
    expect(tachChiTietDoiSoat('x')).toBeNull()
    expect(noiXuLyDieuKien('DS-01')).toBe('doi-soat')
    expect(noiXuLyDieuKien('E8051')).toBeNull()
    expect(noiXuLyDieuKien('E7021')).toEqual({ name: 'don-tu.duyet' })
    expect(kyTuNgay('2027-01-31T00:00:00Z')).toEqual({ nam: 2027, thang: 1 })
    expect(kyTuNgay('')).toBeNull()
  })
})
