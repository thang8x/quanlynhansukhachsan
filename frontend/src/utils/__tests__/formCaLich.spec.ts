import { describe, expect, it } from 'vitest'
import {
  doiChuKy, formCaRong, formKipRong, formMauRong, formTuCa, inputCa, inputMau, kiemTraCa, kiemTraKip, kiemTraMau,
  soNgayGiua, xemTruocKip,
} from '@/utils/formCaLich'
import type { CaFieldsFragment } from '@/graphql/generated/graphql'

/** TC-FE-02/03 (module-5/07 §2.6) – form ca, trình soạn mẫu, kíp. */
const ten = (k: string) => k

describe('form ca', () => {
  it('form mới hợp lệ và chuyển đổi sang input (LocalTime HH:mm:ss, mã in hoa)', () => {
    const f = { ...formCaRong(5), ma: 'sx', ten: 'Ca sáng' }
    expect(kiemTraCa(f, ten, false)).toEqual({})
    const input = inputCa(f)
    expect(input.ma).toBe('SX')
    expect(input.boPhanId).toBe(5)
    expect(input.doanGio).toEqual([{ gioBatDau: '06:00:00', gioKetThuc: '14:00:00' }])
  })

  it('bắt buộc mã / tên, mã sai định dạng, đoạn chồng', () => {
    const f = { ...formCaRong(), doanGio: [{ gioBatDau: '06:00', gioKetThuc: '10:00' }, { gioBatDau: '09:00', gioKetThuc: '12:00' }] }
    const loi = kiemTraCa(f, ten, false)
    expect(loi.ma?.ma).toBe('E0010')
    expect(loi.ten?.ma).toBe('E0010')
    expect(loi.doanGio?.ma).toBe('E8002')
    expect(kiemTraCa({ ...formCaRong(), ma: 'QUÁ DÀI 11', ten: 'x' }, ten, false).ma?.ma).toBe('E8028')
  })

  it('ca nghỉ gửi không đoạn, phút nghỉ 0', () => {
    const f = { ...formCaRong(), ma: 'OFF2', ten: 'Nghỉ', laCaNghi: true, soCongQuyDoi: '0', phutNghiGiuaCa: '30' }
    expect(kiemTraCa(f, ten, false)).toEqual({})
    expect(inputCa(f)).toMatchObject({ doanGio: [], phutNghiGiuaCa: 0 })
  })

  it('formTuCa đổi LocalTime về HH:mm', () => {
    const ca = {
      id: 1, ma: 'D', ten: 'Đêm', boPhanId: null, tenBoPhan: null, laCaNghi: false, laCaHanhChinh: true, soCongQuyDoi: 1, phutNghiGiuaCa: 0,
      nghiGiuaCaTinhCong: true, dungSaiDiMuonPhut: 5, dungSaiVeSomPhut: 5, mauHienThi: '#0067C0', dangHoatDong: true,
      doanGio: [{ thuTu: 1, gioBatDau: '22:00:00', gioKetThuc: '06:00:00', quaNuaDem: true }],
      gioChuan: 8, gioDemChuan: 8, daSuDung: false, rowVersion: 'AA==',
    } as CaFieldsFragment
    expect(formTuCa(ca).doanGio).toEqual([{ gioBatDau: '22:00', gioKetThuc: '06:00' }])
    expect(formTuCa(ca).laCaHanhChinh).toBe(true)
    expect(inputCa({ ...formTuCa(ca), laCaNghi: true }).laCaHanhChinh).toBe(false)
  })
})

describe('trình soạn mẫu', () => {
  it('đổi chu kỳ giữ ca ngày đầu, thêm ô trống', () => {
    expect(doiChuKy([1, 2, 3], 5)).toEqual([1, 2, 3, null, null])
    expect(doiChuKy([1, 2, 3], 2)).toEqual([1, 2])
    expect(doiChuKy([1, 2], 0)).toEqual([1, 2])
  })

  it('ô trống báo E8005; chu kỳ ngoài khoảng báo E8029', () => {
    const f = { ...formMauRong(), ma: 'LT-4K', ten: 'Lễ tân', soNgayChuKy: '2', chiTiet: [1, null] }
    expect(kiemTraMau(f, ten, false).chiTiet?.ma).toBe('E8005')
    expect(kiemTraMau({ ...f, soNgayChuKy: '99' }, ten, false).soNgayChuKy?.ma).toBe('E8029')
    expect(inputMau({ ...f, chiTiet: [1, 2] }).chiTiet).toEqual([{ ngayThu: 1, caId: 1 }, { ngayThu: 2, caId: 2 }])
  })

  it('xem trước kíp lệch pha theo công thức mod', () => {
    const mau = ['S', 'S', 'C', 'C', 'D', 'D', 'OFF', 'OFF']
    expect(xemTruocKip(mau, 0, 3)).toEqual(['S', 'S', 'C'])
    expect(xemTruocKip(mau, 2, 3)).toEqual(['C', 'C', 'D'])
    expect(xemTruocKip(mau, -1, 2)).toEqual(['OFF', 'S'])
  })

  it('số ngày giữa hai LocalDate không lệch múi giờ', () => {
    expect(soNgayGiua('2027-01-01', '2027-01-31')).toBe(30)
    expect(soNgayGiua('2027-03-01', '2027-02-28')).toBe(-1)
    expect(soNgayGiua('sai', '2027-01-01')).toBe(0)
  })
})

describe('form kíp', () => {
  it('bắt buộc bộ phận, mẫu, ngày bắt đầu khi tạo', () => {
    const loi = kiemTraKip({ ...formKipRong(), ma: 'A', ten: 'Kíp A' }, ten, false)
    expect(Object.keys(loi).sort()).toEqual(['boPhanId', 'mauXoayVongId', 'ngayBatDauChuKy'])
    expect(kiemTraKip({ ...formKipRong(3, '2027-01-01'), ma: 'A', ten: 'Kíp A', mauXoayVongId: 7 }, ten, false)).toEqual({})
  })
})
