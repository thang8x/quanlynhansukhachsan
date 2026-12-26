import { describe, expect, it } from 'vitest'
import {
  datLenTruc, gioChuan, gioDem, kiemTraDoanGio, lechCongQuyDoi, manhTrenDai, phutTrongNgay, quaNuaDem, sangGio,
} from '@/utils/gioCa'

/** TC-FE-01/02 (module-5/07 §2.6) – toán giờ ca phía FE, khớp `GioCaTests` ở backend. */
const doan = (...ds: [string, string][]) => ds.map(([gioBatDau, gioKetThuc]) => ({ gioBatDau, gioKetThuc }))
const S = doan(['06:00', '14:00'])
const D = doan(['22:00', '06:00'])
const G = doan(['06:00', '10:00'], ['17:00', '21:00'])

describe('phutTrongNgay / sangGio', () => {
  it('đọc HH:mm và HH:mm:ss, từ chối sai định dạng', () => {
    expect(phutTrongNgay('06:30')).toBe(390)
    expect(phutTrongNgay('22:00:00')).toBe(1320)
    expect(phutTrongNgay('24:00')).toBeNull()
    expect(phutTrongNgay('abc')).toBeNull()
  })
  it('quấn theo ngày', () => {
    expect(sangGio(1800)).toBe('06:00')
    expect(sangGio(0)).toBe('00:00')
  })
})

describe('datLenTruc', () => {
  it('ca đêm kết thúc hôm sau', () => {
    expect(datLenTruc(D)).toEqual([{ tu: 1320, den: 1800 }])
    expect(quaNuaDem(D)).toBe(true)
    expect(quaNuaDem(S)).toBe(false)
  })
  it('đoạn 2 sau nửa đêm được đẩy sang hôm sau', () => {
    expect(datLenTruc(doan(['20:00', '23:00'], ['01:00', '05:00']))).toEqual([{ tu: 1200, den: 1380 }, { tu: 1500, den: 1740 }])
  })
})

describe('kiemTraDoanGio', () => {
  it('ca hợp lệ', () => {
    expect(kiemTraDoanGio(S, false)).toBeNull()
    expect(kiemTraDoanGio(G, false)).toBeNull()
    expect(kiemTraDoanGio([], true)).toBeNull()
  })
  it('E8002 khi chồng, quá 2 đoạn hoặc đoạn rỗng', () => {
    expect(kiemTraDoanGio(doan(['06:00', '10:00'], ['09:00', '12:00']), false)).toBe('E8002')
    expect(kiemTraDoanGio(doan(['06:00', '08:00'], ['09:00', '10:00'], ['11:00', '12:00']), false)).toBe('E8002')
    expect(kiemTraDoanGio(doan(['06:00', '06:00']), false)).toBe('E8002')
  })
  it('E8008 khi ca nghỉ có đoạn hoặc ca làm không có đoạn', () => {
    expect(kiemTraDoanGio(S, true)).toBe('E8008')
    expect(kiemTraDoanGio([], false)).toBe('E8008')
  })
})

describe('giờ chuẩn / giờ đêm', () => {
  it('trừ nghỉ giữa ca khi không tính công', () => {
    expect(gioChuan(doan(['08:00', '17:00']), 60, false)).toBe(8)
    expect(gioChuan(doan(['08:00', '17:00']), 60, true)).toBe(9)
    expect(gioChuan(G, 0, true)).toBe(8)
  })
  it('giờ đêm 22:00–06:00', () => {
    expect(gioDem(D)).toBe(8)
    expect(gioDem(S)).toBe(0)
    expect(gioDem(doan(['04:00', '12:00']))).toBe(2)
    expect(gioDem(doan(['18:00', '02:00']))).toBe(4)
  })
  it('W8001 khi công lệch giờ chuẩn / 8', () => {
    expect(lechCongQuyDoi(1, 9, false)).toBe(true)
    expect(lechCongQuyDoi(1, 8, false)).toBe(false)
    expect(lechCongQuyDoi(0, 0, true)).toBe(false)
  })
})

describe('manhTrenDai', () => {
  it('ca qua đêm tách hai mảnh, mảnh hôm sau ở đầu dải', () => {
    expect(manhTrenDai(D)).toEqual([
      { tu: 1320, den: 1440, laPhanHomSau: false },
      { tu: 0, den: 360, laPhanHomSau: true },
    ])
  })
  it('ca gãy hai mảnh trong ngày', () => {
    expect(manhTrenDai(G)).toHaveLength(2)
  })
})
