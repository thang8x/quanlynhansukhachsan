import { describe, expect, it } from 'vitest'
import {
  bangTuKeHoach, chuoiBieuDo, dongThayDoi, formMuaRong, formTuDinhMuc, khoaKeHoach, kiemTraDinhMuc, kiemTraMua, muaChua,
  muaCuaNgay, ngayTrongThang, oKeHoachSai, sangInputDinhMuc, sangInputMua, tongTyLe, vachTrucY,
} from '@/utils/dinhBienMua'
import type { MuaKinhDoanhFieldsFragment } from '@/graphql/generated/graphql'

const ten = (k: string) => k
const mua = (id: number, tuNgay: string, denNgay: string, uuTien = 1, lapHangNam = true, dangHoatDong = true): MuaKinhDoanhFieldsFragment =>
  ({ id, ma: `M${id}`, ten: 'x', tuNgay, denNgay, uuTien, lapHangNam, dangHoatDong, mauHienThi: null, rowVersion: '' })

describe('mùa kinh doanh', () => {
  it('kiểm form và chuyển input', () => {
    const f = { ...formMuaRong(2027), ma: 'cao_diem', ten: ' Cao điểm ' }
    expect(kiemTraMua(f, ten)).toEqual({})
    expect(sangInputMua(f)).toMatchObject({ ma: 'CAO_DIEM', ten: 'Cao điểm', uuTien: 1, lapHangNam: true })
    const sai = kiemTraMua({ ...f, ma: 'có dấu', ten: '', lapHangNam: false, tuNgay: '2027-05-02', denNgay: '2027-05-01', uuTien: 'x' }, ten)
    expect(Object.keys(sai).sort()).toEqual(['denNgay', 'ma', 'ten', 'uuTien'])
    expect(sai.denNgay?.ma).toBe('E0011')
  })

  it('mùa lặp vắt qua năm và mùa ưu tiên cao thắng', () => {
    const tet = mua(1, '2000-12-20', '2000-01-10')
    expect(muaChua(tet, '2027-12-31')).toBe(true)
    expect(muaChua(tet, '2028-01-05')).toBe(true)
    expect(muaChua(tet, '2027-06-01')).toBe(false)
    expect(muaChua(mua(2, '2027-07-01', '2027-07-31', 1, false), '2028-07-05')).toBe(false)
    const ds = [mua(1, '2000-06-01', '2000-08-31', 1), mua(2, '2000-07-01', '2000-07-31', 5), mua(3, '2000-07-01', '2000-07-31', 9, true, false)]
    expect(muaCuaNgay(ds, '2027-07-10')?.id).toBe(2)
    expect(muaCuaNgay(ds, '2027-06-10')?.id).toBe(1)
    expect(muaCuaNgay(ds, '2027-01-10')).toBeNull()
  })
})

describe('kế hoạch công suất', () => {
  const ds = [{ ngay: '2027-02-01', laThucTe: false, soPhongBan: 100, soKhach: 180 }, { ngay: '2027-02-01', laThucTe: true, soPhongBan: 95 }]

  it('ngày của tháng (năm nhuận) và bảng nhập', () => {
    expect(ngayTrongThang(2028, 2)).toHaveLength(29)
    expect(ngayTrongThang(2027, 2).at(-1)).toBe('2027-02-28')
    expect(bangTuKeHoach(ds)[khoaKeHoach('2027-02-01', false)]).toEqual({ soPhongBan: '100', soPhongTra: '', soKhach: '180', soSuatAn: '' })
  })

  it('chỉ gửi dòng đổi, hợp lệ, có phòng bán', () => {
    const goc = bangTuKeHoach(ds)
    const nhap = {
      ...goc,
      [khoaKeHoach('2027-02-01', false)]: { soPhongBan: '110', soPhongTra: '', soKhach: '180', soSuatAn: '' },
      [khoaKeHoach('2027-02-02', false)]: { soPhongBan: '', soPhongTra: '', soKhach: '5', soSuatAn: '' },
      [khoaKeHoach('2027-02-03', true)]: { soPhongBan: '1,5', soPhongTra: '', soKhach: '', soSuatAn: '' },
      [khoaKeHoach('2027-02-04', true)]: { soPhongBan: '90', soPhongTra: '80', soKhach: '', soSuatAn: '' },
    }
    expect(oKeHoachSai(nhap[khoaKeHoach('2027-02-02', false)]!)).toBe(true)
    expect(oKeHoachSai(nhap[khoaKeHoach('2027-02-03', true)]!)).toBe(true)
    expect(dongThayDoi(nhap, goc)).toEqual([
      { ngay: '2027-02-01', laThucTe: false, soPhongBan: 110, soPhongTra: null, soKhach: 180, soSuatAn: null },
      { ngay: '2027-02-04', laThucTe: true, soPhongBan: 90, soPhongTra: 80, soKhach: null, soSuatAn: null },
    ])
  })

  it('chuỗi biểu đồ và vạch trục', () => {
    expect(chuoiBieuDo(['2027-02-01', '2027-02-02'], ds)).toEqual([
      { ngay: '2027-02-01', keHoach: 100, thucTe: 95 }, { ngay: '2027-02-02', keHoach: null, thucTe: null }])
    expect(vachTrucY(130)).toEqual([0, 50, 100, 150])
    expect(vachTrucY(0)).toEqual([0, 1])
  })
})

describe('định mức năng suất', () => {
  it('dựng form, tổng tỉ lệ, E8061 và input bỏ ca 0', () => {
    const f = formTuDinhMuc(null, [1, 2, 3], '2027-01-01')
    expect(f.ca).toEqual([{ caId: 1, tyLe: '0', san: '0' }, { caId: 2, tyLe: '0', san: '0' }, { caId: 3, tyLe: '0', san: '0' }])
    const nhap = { ...f, nangSuat: '14', ca: [{ caId: 1, tyLe: '70', san: '0' }, { caId: 2, tyLe: '20', san: '2' }, { caId: 3, tyLe: '0', san: '0' }] }
    expect(tongTyLe(nhap)).toBe(90)
    expect(kiemTraDinhMuc(nhap, ten).tongTyLe?.ma).toBe('E8061')
    nhap.ca[1]!.tyLe = '30'
    expect(kiemTraDinhMuc(nhap, ten)).toEqual({})
    expect(kiemTraDinhMuc({ ...nhap, nangSuat: '' }, ten).nangSuat?.ma).toBe('E0010')
    expect(sangInputDinhMuc(nhap, 7).ca).toEqual([{ caId: 1, tyLePhanBo: 70, sanToiThieu: 0 }, { caId: 2, tyLePhanBo: 30, sanToiThieu: 2 }])
  })
})
