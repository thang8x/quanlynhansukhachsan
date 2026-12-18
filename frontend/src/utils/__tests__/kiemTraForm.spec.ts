import { describe, expect, it } from 'vitest'
import { docSoThapPhan, loiBatBuoc, loiSoNguyen, xoaLoi } from '@/utils/kiemTraForm'

describe('docSoThapPhan', () => {
  it.each([
    ['1500000', 1500000],
    ['1.500.000', 1500000],
    ['1.500.000,5', 1500000.5],
    ['0,85', 0.85],
    ['0.85', 0.85],
    [' 12 ', 12],
  ])('"%s" → %d', (vao, ra) => expect(docSoThapPhan(vao)).toBe(ra))

  it.each(['', '-1', 'abc', '1,5,2'])('"%s" → null', (vao) => expect(docSoThapPhan(vao)).toBeNull())
})

describe('loiBatBuoc / loiSoNguyen', () => {
  it('bắt buộc và độ dài', () => {
    expect(loiBatBuoc('  ', 5, 'mã')).toBe('Vui lòng nhập mã.')
    expect(loiBatBuoc('ABCDEF', 5)).toBe('Tối đa 5 ký tự.')
    expect(loiBatBuoc(' FO ', 5)).toBeUndefined()
  })

  it('số nguyên không âm', () => {
    expect(loiSoNguyen('12')).toBeUndefined()
    expect(loiSoNguyen('')).toBeDefined()
    expect(loiSoNguyen('', false)).toBeUndefined()
    expect(loiSoNguyen('1.5')).toBeDefined()
  })

  it('xoaLoi xóa mọi khóa', () => {
    const loi: Record<string, string | undefined> = { ma: 'x', ten: 'y' }
    xoaLoi(loi)
    expect(Object.keys(loi)).toEqual([])
  })
})
