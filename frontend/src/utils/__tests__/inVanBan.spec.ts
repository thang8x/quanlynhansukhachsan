import { describe, expect, it } from 'vitest'
import { i18n } from '@/i18n'
import vi from '@/i18n/locales/vi'
import {
  cuPhapTruong, khoangNgayKy, lanInMacDinh, mauApDungCho, nhomTruongTron, thongBaoSauKy,
} from '@/utils/inVanBan'
import { LoiUngDung, moPayload } from '@/utils/loi'

describe('nhomTruongTron', () => {
  it('gom theo nhóm, giữ thứ tự nhóm chuẩn, nhóm lạ xếp cuối', () => {
    const kq = nhomTruongTron([
      { ma: 'HD.So', nhom: 'HD' }, { ma: 'X.Y', nhom: 'Khac' }, { ma: 'DonVi.TenPhapNhan', nhom: 'DonVi' }, { ma: 'HD.Loai', nhom: 'HD' },
    ])
    expect(kq.map((g) => g.nhom)).toEqual(['DonVi', 'HD', 'Khac'])
    expect(kq[1]?.truong.map((x) => x.ma)).toEqual(['HD.So', 'HD.Loai'])
  })
})

describe('cuPhapTruong', () => {
  it('trường thường giữ nguyên mã, trường trong vòng lặp dùng tên ngắn', () => {
    expect(cuPhapTruong({ ma: 'HD.So' })).toBe('{{HD.So}}')
    expect(cuPhapTruong({ ma: 'PhuCap.Ten', vongLap: 'PhuCap' })).toBe('{{Ten}}')
  })
})

describe('lanInMacDinh', () => {
  it('chọn lần in mới nhất còn hiệu lực; không có ⇒ null', () => {
    const ds = [
      { id: 1, lanIn: 1, conHieuLuc: true }, { id: 3, lanIn: 3, conHieuLuc: false }, { id: 2, lanIn: 2, conHieuLuc: true },
    ]
    expect(lanInMacDinh(ds)?.id).toBe(2)
    expect(lanInMacDinh([{ id: 1, lanIn: 1, conHieuLuc: false }])).toBeNull()
  })
})

describe('khoangNgayKy', () => {
  it('từ ngày duyệt (giờ máy) tới hôm nay; chưa duyệt ⇒ không có min', () => {
    const duyet = new Date(2026, 11, 18, 9, 30).toISOString()
    expect(khoangNgayKy(duyet, '2026-12-23')).toEqual({ min: '2026-12-18', max: '2026-12-23' })
    expect(khoangNgayKy(null, '2026-12-23')).toEqual({ min: undefined, max: '2026-12-23' })
  })
})

describe('thongBaoSauKy', () => {
  it('đã kích hoạt ⇒ N6008; hiệu lực tương lai ⇒ N6009', () => {
    expect(thongBaoSauKy({ daKichHoat: true, canhBao: [] }, '2026-12-17', '2026-12-17').ma).toBe('N6008')
    expect(thongBaoSauKy({ daKichHoat: false, canhBao: [] }, '2027-01-01', '2026-12-17').ma).toBe('N6009')
  })

  it('tới ngày hiệu lực mà kích hoạt lỗi ⇒ W6011 kèm mã lỗi; cảnh báo ký trễ không bị coi là lỗi', () => {
    const kq = thongBaoSauKy({ daKichHoat: false, canhBao: ['KY_SAU_NGAY_HIEU_LUC', 'HOP_DONG_HIEU_LUC_DA_TON_TAI'] }, '2026-12-17', '2026-12-20')
    expect(kq).toEqual({ kieu: 'loiKichHoat', ma: 'W6011', maLoi: 'HOP_DONG_HIEU_LUC_DA_TON_TAI' })
  })
})

describe('mauApDungCho', () => {
  it('mẫu chung dùng cho mọi loại, mẫu riêng chỉ đúng loại', () => {
    expect(mauApDungCho({ loaiHopDong: null }, 'THU_VIEC')).toBe(true)
    expect(mauApDungCho({ loaiHopDong: 'THU_VIEC' }, 'THU_VIEC')).toBe(true)
    expect(mauApDungCho({ loaiHopDong: 'THU_VIEC' }, 'THOI_VU')).toBe(false)
  })
})

describe('THIEU_DU_LIEU_IN', () => {
  it('moPayload giữ chiTiet và dịch E6027 kèm danh sách trường', () => {
    i18n.global.locale.value = 'vi'
    let loi: unknown
    try {
      moPayload({ loi: [{ ma: 'THIEU_DU_LIEU_IN', message: 'x', chiTiet: ['NLD.SoCCCD', 'DonVi.MaSoThue'] }] })
    } catch (e) {
      loi = e
    }
    expect(loi).toBeInstanceOf(LoiUngDung)
    const l = loi as LoiUngDung
    expect(l.maThongBao).toBe('E6027')
    expect(l.chiTiet).toEqual(['NLD.SoCCCD', 'DonVi.MaSoThue'])
    expect(l.message).toBe(vi.thongBao.E6027.replace('{chiTiet}', 'NLD.SoCCCD, DonVi.MaSoThue'))
  })
})
