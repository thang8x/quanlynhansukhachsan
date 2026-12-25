import { describe, expect, it } from 'vitest'
import {
  cacNgay, congNgay, cuoiThang, dauTuan, doiKhoang, khoangNgay, khoangTheoKieu, laCanhBaoDon, nhomTheoTuan, thuCuaNgay,
} from '@/utils/donNghi'
import {
  buoiChoPhep, chuanHoaBuoi, docSoGio, duDeXemTruoc, formDonNghiRong, kiemTraDonNghi, sangInputGui,
} from '@/utils/formDonNghi'
import { cungKhoang, dichChuyen, phimSangKeo, pxSangBuoc, sangViTri, tuViTri, type KhoangDon } from '@/utils/keoThaDon'

const ten = (k: string) => k

describe('ngày (UTC, không lệch múi giờ)', () => {
  it('cộng ngày qua tháng / năm và đếm khoảng', () => {
    expect(congNgay('2027-02-27', 3)).toBe('2027-03-02')
    expect(congNgay('2026-12-31', 1)).toBe('2027-01-01')
    expect(khoangNgay('2027-03-01', '2027-03-08')).toBe(7)
    expect(cacNgay('2027-03-08', '2027-03-10')).toEqual(['2027-03-08', '2027-03-09', '2027-03-10'])
    expect(cacNgay('2027-03-10', '2027-03-08')).toEqual([])
  })
  it('thứ, đầu tuần (thứ Hai), cuối tháng', () => {
    expect(thuCuaNgay('2027-03-08')).toBe(1)
    expect(dauTuan('2027-03-14')).toBe('2027-03-08')
    expect(dauTuan('2027-03-08')).toBe('2027-03-08')
    expect(cuoiThang('2028-02-10')).toBe('2028-02-29')
  })
  it('khoảng tuần / tháng / quý và dời kỳ', () => {
    expect(khoangTheoKieu('2027-03-10', 'tuan')).toEqual({ tu: '2027-03-08', den: '2027-03-14' })
    expect(khoangTheoKieu('2027-03-10', 'thang')).toEqual({ tu: '2027-03-01', den: '2027-03-31' })
    expect(khoangTheoKieu('2027-05-10', 'quy')).toEqual({ tu: '2027-04-01', den: '2027-06-30' })
    expect(doiKhoang('2027-01-15', 'thang', -1)).toBe('2026-12-01')
    expect(doiKhoang('2027-11-01', 'quy', 1)).toBe('2028-02-01')
    expect(doiKhoang('2027-03-10', 'tuan', 1)).toBe('2027-03-17')
  })
  it('nhóm theo tuần của ngày bắt đầu, sắp theo ngày rồi tên', () => {
    const ds = [{ tu: '2027-03-16', ten: 'B' }, { tu: '2027-03-09', ten: 'C' }, { tu: '2027-03-09', ten: 'A' }]
    const nhom = nhomTheoTuan(ds, (x) => x.tu, (x) => x.ten)
    expect(nhom.map((n) => n.tuan)).toEqual(['2027-03-08', '2027-03-15'])
    expect(nhom[0]!.muc.map((x) => x.ten)).toEqual(['A', 'C'])
  })
  it('chỉ nhận mã cảnh báo có bản dịch', () => {
    expect(laCanhBaoDon('W7005')).toBe(true)
    expect(laCanhBaoDon('W9999')).toBe(false)
  })
})

describe('form đơn nghỉ', () => {
  it('buổi hợp lệ theo đơn vị', () => {
    expect(buoiChoPhep('NGAY', true, true)).toEqual(['CA_NGAY'])
    expect(buoiChoPhep('NUA_NGAY', true, true)).toEqual(['CA_NGAY', 'SANG', 'CHIEU'])
    expect(buoiChoPhep('NUA_NGAY', false, true)).toEqual(['CA_NGAY', 'CHIEU'])
    expect(buoiChoPhep('NUA_NGAY', false, false)).toEqual(['CA_NGAY', 'SANG'])
  })
  it('chuẩn hóa buổi: một ngày nửa buổi ⇒ cuối = đầu; đơn vị ngày ⇒ cả ngày', () => {
    const f = { ...formDonNghiRong('2027-03-08'), buoiBatDau: 'SANG' as const, buoiKetThuc: 'CA_NGAY' as const }
    expect(chuanHoaBuoi(f, 'NUA_NGAY')).toEqual({ buoiBatDau: 'SANG', buoiKetThuc: 'SANG' })
    expect(chuanHoaBuoi(f, 'NGAY')).toEqual({ buoiBatDau: 'CA_NGAY', buoiKetThuc: 'CA_NGAY' })
    const nhieu = { ...f, denNgay: '2027-03-10', buoiBatDau: 'SANG' as const, buoiKetThuc: 'SANG' as const }
    expect(chuanHoaBuoi(nhieu, 'NUA_NGAY')).toEqual({ buoiBatDau: 'CA_NGAY', buoiKetThuc: 'SANG' })
  })
  it('số giờ bội 0,5', () => {
    expect(docSoGio('4.5')).toBe(4.5)
    expect(docSoGio('0')).toBeNull()
    expect(docSoGio('4.3')).toBeNull()
    expect(docSoGio('abc')).toBeNull()
  })
  it('kiểm tra: bắt buộc, khoảng ngày, giờ, lý do hồi tố', () => {
    const f = { ...formDonNghiRong('2027-03-01'), denNgay: '2027-02-28' }
    const loi = kiemTraDonNghi(f, ten, { donVi: 'GIO', canNhanVien: true, homNay: '2027-03-05' })
    expect(loi.nhanVienId?.ma).toBe('E0010')
    expect(loi.loaiNghiPhepId?.ma).toBe('E0010')
    expect(loi.denNgay?.ma).toBe('E0011')
    expect(loi.soGio?.ma).toBe('E0010')
    expect(loi.lyDo?.ma).toBe('E7026')
    const ok = { ...formDonNghiRong('2027-03-08'), loaiNghiPhepId: 1 }
    expect(kiemTraDonNghi(ok, ten, { donVi: 'NUA_NGAY', canNhanVien: false, homNay: '2027-03-01' })).toEqual({})
  })
  it('xem trước khi đủ dữ liệu; input gửi bỏ donTuId, giờ chỉ với đơn vị giờ', () => {
    const f = { ...formDonNghiRong('2027-03-08'), loaiNghiPhepId: 2, soGio: '4' }
    expect(duDeXemTruoc(f, 'GIO')).toBe(true)
    expect(duDeXemTruoc({ ...f, soGio: '' }, 'GIO')).toBe(false)
    const input = sangInputGui({ ...f, lyDo: '  ' }, 'NGAY', null)
    expect(input).not.toHaveProperty('donTuId')
    expect(input.soGio).toBeNull()
    expect(input.lyDo).toBeNull()
  })
})

describe('kéo thả thẻ đơn', () => {
  const goc = '2027-03-01'
  const don: KhoangDon = { tuNgay: '2027-03-02', denNgay: '2027-03-04', buoiBatDau: 'CHIEU', buoiKetThuc: 'SANG' }

  it('quy đổi khoảng ↔ vị trí nửa ngày', () => {
    const v = sangViTri(don, goc)
    expect(v).toEqual({ batDau: 3, ketThuc: 6 })
    expect(tuViTri(v, goc)).toEqual(don)
    expect(tuViTri({ batDau: 5, ketThuc: 5 }, goc)).toEqual({
      tuNgay: '2027-03-03', denNgay: '2027-03-03', buoiBatDau: 'CHIEU', buoiKetThuc: 'CHIEU',
    })
  })
  it('bắt dính px theo đơn vị', () => {
    expect(pxSangBuoc(50, 40, 'NUA_NGAY')).toBe(3) // 50px = 2,5 nửa ⇒ 3 nửa
    expect(pxSangBuoc(50, 40, 'NGAY')).toBe(1)
    expect(pxSangBuoc(-90, 40, 'NGAY')).toBe(-2)
  })
  it('kéo thân giữ độ dài; kéo mép không đảo chiều; nghỉ bù không kéo mép', () => {
    const v = { batDau: 2, ketThuc: 5 }
    expect(dichChuyen(v, 'than', 1, 'NGAY')).toEqual({ batDau: 4, ketThuc: 7 })
    expect(dichChuyen(v, 'trai', 5, 'NGAY')).toEqual({ batDau: 4, ketThuc: 5 })
    expect(dichChuyen(v, 'phai', -5, 'NUA_NGAY')).toEqual({ batDau: 2, ketThuc: 2 })
    expect(dichChuyen(v, 'phai', 1, 'GIO')).toBeNull()
  })
  it('phím tắt và so sánh khoảng', () => {
    expect(phimSangKeo('ArrowRight', false, false)).toEqual({ kieu: 'than', soBuoc: 1 })
    expect(phimSangKeo('ArrowLeft', true, false)).toEqual({ kieu: 'phai', soBuoc: -1 })
    expect(phimSangKeo('ArrowLeft', false, true)).toEqual({ kieu: 'trai', soBuoc: -1 })
    expect(phimSangKeo('Enter', false, false)).toBeNull()
    expect(cungKhoang(don, { ...don })).toBe(true)
  })
})
