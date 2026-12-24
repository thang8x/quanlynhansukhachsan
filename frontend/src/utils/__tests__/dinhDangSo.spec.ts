import { describe, expect, it } from 'vitest'
import { dinhDangChuoiSo, docChuoiSoNhap, kyHieuSo, lamTronSo } from '@/utils/dinhDang'

const vi = kyHieuSo('vi')
const en = kyHieuSo('en')
const nguyen = { soLe: 0, choAm: false }
const haiLe = { soLe: 2, choAm: false }

describe('kyHieuSo', () => {
  it('lấy dấu nhóm / thập phân theo ngôn ngữ', () => {
    expect(vi).toEqual({ nhom: '.', thapPhan: ',' })
    expect(en).toEqual({ nhom: ',', thapPhan: '.' })
    expect(kyHieuSo('fr').thapPhan).toBe(',')
  })
})

describe('docChuoiSoNhap', () => {
  it('bỏ dấu nhóm nghìn và ký tự lạ', () => {
    expect(docChuoiSoNhap('15.000.000', vi, nguyen)).toBe('15000000')
    expect(docChuoiSoNhap('15,000,000', en, nguyen)).toBe('15000000')
    expect(docChuoiSoNhap('1a2b3 ₫', vi, nguyen)).toBe('123')
  })

  it('số nguyên bỏ phần thập phân, bỏ số 0 đầu', () => {
    expect(docChuoiSoNhap('12,5', vi, nguyen)).toBe('125')
    expect(docChuoiSoNhap('007', vi, nguyen)).toBe('7')
    expect(docChuoiSoNhap('0', vi, nguyen)).toBe('0')
  })

  it('số thập phân: giữ dấu đầu tiên, cắt số lẻ, giữ trạng thái gõ dở', () => {
    expect(docChuoiSoNhap('1,25', vi, haiLe)).toBe('1.25')
    expect(docChuoiSoNhap('1,256', vi, haiLe)).toBe('1.25')
    expect(docChuoiSoNhap('1,2,3', vi, haiLe)).toBe('1.23')
    expect(docChuoiSoNhap('12,', vi, haiLe)).toBe('12.')
    expect(docChuoiSoNhap(',5', vi, haiLe)).toBe('0.5')
  })

  it('chỉ nhận dấu âm khi cho phép', () => {
    expect(docChuoiSoNhap('-5', vi, nguyen)).toBe('5')
    expect(docChuoiSoNhap('-5', vi, { soLe: 0, choAm: true })).toBe('-5')
  })

  it('giới hạn 15 chữ số phần nguyên', () => {
    expect(docChuoiSoNhap('1234567890123456789', vi, nguyen)).toHaveLength(15)
  })
})

describe('dinhDangChuoiSo', () => {
  it('nhóm nghìn theo ngôn ngữ', () => {
    expect(dinhDangChuoiSo('15000000', vi)).toBe('15.000.000')
    expect(dinhDangChuoiSo('15000000', en)).toBe('15,000,000')
    expect(dinhDangChuoiSo('1234.5', vi)).toBe('1.234,5')
    expect(dinhDangChuoiSo('12.', vi)).toBe('12,')
    expect(dinhDangChuoiSo('-1000', vi)).toBe('-1.000')
    expect(dinhDangChuoiSo('', vi)).toBe('')
  })

  it('đọc rồi định dạng lại là ổn định', () => {
    const hienThi = dinhDangChuoiSo(docChuoiSoNhap('1.500.000', vi, nguyen), vi)
    expect(dinhDangChuoiSo(docChuoiSoNhap(hienThi, vi, nguyen), vi)).toBe('1.500.000')
  })
})

describe('lamTronSo', () => {
  it('tránh sai số dấu phẩy động', () => {
    expect(lamTronSo(0.1 + 0.2, 2)).toBe(0.3)
    expect(lamTronSo(1.005 * 1000, 0)).toBe(1005)
  })
})
