import { describe, expect, it } from 'vitest'
import { duongDanApi } from '@/utils/duongDanApi'

describe('duongDanApi', () => {
  it('không có tiền tố ⇒ giữ nguyên', () => {
    expect(duongDanApi('/tep/tai-lieu/1', '')).toBe('/tep/tai-lieu/1')
  })

  it('gắn tiền tố cho đường dẫn tương đối', () => {
    expect(duongDanApi('/tep/tai-lieu/1', '/api')).toBe('/api/tep/tai-lieu/1')
  })

  it('bỏ dấu / thừa cuối tiền tố', () => {
    expect(duongDanApi('/tep/xuat/abc', '/api/')).toBe('/api/tep/xuat/abc')
  })

  it('không gắn lặp khi đã có tiền tố', () => {
    expect(duongDanApi('/api/tep/tai-lieu/1', '/api')).toBe('/api/tep/tai-lieu/1')
  })

  it('không đụng tới URL tuyệt đối hoặc blob', () => {
    expect(duongDanApi('https://x.example/tep/1', '/api')).toBe('https://x.example/tep/1')
    expect(duongDanApi('blob:abc', '/api')).toBe('blob:abc')
  })

  it('tiền tố là origin tuyệt đối (phương án dự phòng tách origin)', () => {
    expect(duongDanApi('/tep/tai-lieu/1', 'https://api.example')).toBe('https://api.example/tep/tai-lieu/1')
  })
})
