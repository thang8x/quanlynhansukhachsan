import { describe, expect, it } from 'vitest'
import { boDau, khoaTimKiem, khopTuKhoa } from '@/utils/chuoi'
import { docNgayNhap } from '@/utils/dinhDang'

describe('chuỗi tiếng Việt', () => {
  it('bỏ dấu, đ → d', () => {
    expect(boDau('Nguyễn Thị Đào')).toBe('Nguyen Thi Dao')
    expect(boDau(null)).toBe('')
  })

  it('khóa tìm kiếm gộp khoảng trắng, chữ thường', () => {
    expect(khoaTimKiem('  Lê  Thị Hà ')).toBe('le thi ha')
  })

  it('khớp không dấu; từ khóa rỗng luôn khớp', () => {
    expect(khopTuKhoa('Hồ Chí Minh', 'ho chi')).toBe(true)
    expect(khopTuKhoa('Hà Nội', 'hue')).toBe(false)
    expect(khopTuKhoa('bất kỳ', '  ')).toBe(true)
  })
})

describe('docNgayNhap', () => {
  it.each([
    ['5/3/2026', '2026-03-05'],
    ['05.03.2026', '2026-03-05'],
    ['29-02-2028', '2028-02-29'],
  ])('"%s" → %s', (vao, ra) => expect(docNgayNhap(vao)).toBe(ra))

  it.each(['31/02/2026', '2026-03-05', 'abc'])('"%s" → null', (vao) => expect(docNgayNhap(vao)).toBeNull())
})
