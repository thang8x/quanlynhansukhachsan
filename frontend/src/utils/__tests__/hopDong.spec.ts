import { describe, expect, it } from 'vitest'
import {
  DS_TRANG_THAI_HOP_DONG, kieuBadgeHopDong, laKetThuc, locTheoTab, mucDangApDung, nguoiKyConHieuLuc, nhanHanCanhBao, soNgayConLai, soTheoTab,
  tienTrinhHopDong,
} from '@/utils/hopDong'

describe('badge trạng thái hợp đồng', () => {
  it('mọi trạng thái có kiểu hiển thị; hủy gạch chữ; hiệu lực xanh', () => {
    for (const tt of DS_TRANG_THAI_HOP_DONG) expect(kieuBadgeHopDong(tt)).toBeDefined()
    expect(kieuBadgeHopDong('DA_HUY').gachChu).toBe(true)
    expect(kieuBadgeHopDong('HIEU_LUC').variant).toBe('success')
    expect(kieuBadgeHopDong('CHO_KY').variant).toBe('warning')
  })

  it('trạng thái kết thúc', () => {
    expect(DS_TRANG_THAI_HOP_DONG.filter(laKetThuc)).toEqual(['HET_HAN', 'CHAM_DUT', 'DA_HUY'])
  })
})

describe('nguoiKyConHieuLuc (FR-KY-02)', () => {
  const nk = { dangHoatDong: true, hieuLucTu: '2026-01-01', hieuLucDen: '2026-11-30' }
  it('trong khoảng tính cả hai đầu', () => {
    expect(nguoiKyConHieuLuc(nk, '2026-01-01')).toBe(true)
    expect(nguoiKyConHieuLuc(nk, '2026-11-30')).toBe(true)
  })
  it('hết hiệu lực / chưa tới / đã ngừng', () => {
    expect(nguoiKyConHieuLuc(nk, '2026-12-01')).toBe(false)
    expect(nguoiKyConHieuLuc(nk, '2025-12-31')).toBe(false)
    expect(nguoiKyConHieuLuc({ ...nk, dangHoatDong: false }, '2026-06-01')).toBe(false)
    expect(nguoiKyConHieuLuc({ ...nk, hieuLucDen: null }, '2030-01-01')).toBe(true)
  })
})

describe('mucDangApDung', () => {
  const ds = [
    { vung: 'I', ngayHieuLuc: '2024-07-01', mucThang: 4_960_000 },
    { vung: 'I', ngayHieuLuc: '2026-01-01', mucThang: 5_310_000 },
    { vung: 'II', ngayHieuLuc: '2026-01-01', mucThang: 4_730_000 },
  ]
  it('lấy mức mới nhất ≤ ngày theo vùng', () => {
    expect(mucDangApDung(ds, 'I', '2025-12-31')?.mucThang).toBe(4_960_000)
    expect(mucDangApDung(ds, 'I', '2026-12-21')?.mucThang).toBe(5_310_000)
    expect(mucDangApDung(ds, 'II', '2025-01-01')).toBeNull()
  })
})

describe('tab danh sách hợp đồng (05 §3.1)', () => {
  it('bộ lọc gửi backend theo tab', () => {
    expect(locTheoTab('tat-ca', 30)).toEqual({ trangThai: null, sapHetHanTrongNgay: null })
    expect(locTheoTab('CHO_DUYET', 30)).toEqual({ trangThai: ['CHO_DUYET'], sapHetHanTrongNgay: null })
    expect(locTheoTab('sap-het-han', 45)).toEqual({ trangThai: null, sapHetHanTrongNgay: 45 })
    expect(locTheoTab('da-ket-thuc', 30).trangThai).toEqual(['HET_HAN', 'CHAM_DUT', 'DA_HUY'])
  })

  it('số đếm theo tab', () => {
    const dem = { NHAP: 2, CHO_DUYET: 1, HIEU_LUC: 10, HET_HAN: 3, DA_HUY: 1 }
    expect(soTheoTab('tat-ca', dem, 4)).toBe(17)
    expect(soTheoTab('da-ket-thuc', dem, 4)).toBe(4)
    expect(soTheoTab('sap-het-han', dem, 4)).toBe(4)
    expect(soTheoTab('CHO_KY', dem, 4)).toBe(0)
  })

  it('số ngày còn lại', () => {
    expect(soNgayConLai('2027-01-31', '2027-01-01')).toBe(30)
    expect(soNgayConLai('2026-12-30', '2027-01-01')).toBe(-2)
    expect(soNgayConLai(null, '2027-01-01')).toBeNull()
  })
})

describe('tienTrinhHopDong (05 §3.2)', () => {
  const lichSu = [
    { hanhDong: 'TRINH_DUYET', thoiDiem: '2026-12-01T02:00:00Z', nguoiThucHien: 'HR' },
    { hanhDong: 'TRA_LAI', thoiDiem: '2026-12-02T02:00:00Z', nguoiThucHien: 'GM' },
    { hanhDong: 'TRINH_DUYET', thoiDiem: '2026-12-03T02:00:00Z', nguoiThucHien: 'HR 2' },
    { hanhDong: 'DUYET', thoiDiem: '2026-12-04T02:00:00Z', nguoiThucHien: 'GM' },
  ]
  it('chờ ký: lập + duyệt xong (lần trình gần nhất), ký là bước hiện tại', () => {
    const b = tienTrinhHopDong('CHO_KY', lichSu)
    expect(b.map((x) => x.tinhTrang)).toEqual(['xong', 'xong', 'hienTai', 'cho'])
    expect(b[0]).toMatchObject({ nguoi: 'HR 2', thoiDiem: '2026-12-03T02:00:00Z' })
    expect(b[1]?.nguoi).toBe('GM')
  })
  it('nháp / hiệu lực / đã hủy', () => {
    expect(tienTrinhHopDong('NHAP').map((x) => x.tinhTrang)).toEqual(['hienTai', 'cho', 'cho', 'cho'])
    expect(tienTrinhHopDong('HIEU_LUC').every((x) => x.tinhTrang === 'xong')).toBe(true)
    expect(tienTrinhHopDong('DA_HUY', lichSu).every((x) => x.tinhTrang === 'cho')).toBe(true)
  })
})

describe('nhãn hạn trên khối cảnh báo (3E)', () => {
  it('còn / quá / hôm nay', () => {
    expect(nhanHanCanhBao('2027-01-11', '2027-01-01')).toEqual({ khoa: 'conNgay', n: 10 })
    expect(nhanHanCanhBao('2026-12-25', '2027-01-01')).toEqual({ khoa: 'quaNgay', n: 7 })
    expect(nhanHanCanhBao('2027-01-01', '2027-01-01')).toEqual({ khoa: 'homNay', n: 0 })
  })
})
