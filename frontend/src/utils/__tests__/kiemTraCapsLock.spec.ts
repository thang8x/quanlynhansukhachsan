import { describe, expect, it } from 'vitest'
import { kiemTraCapsLock } from '@/utils/kiemTraCapsLock'

describe('kiemTraCapsLock', () => {
  it('trả false khi sự kiện không hỗ trợ getModifierState', () => {
    expect(kiemTraCapsLock(new Event('keydown'))).toBe(false)
  })

  it('đọc trạng thái Caps Lock từ sự kiện bàn phím', () => {
    const event = Object.assign(new Event('keydown'), {
      getModifierState: (modifier: string) => modifier === 'CapsLock',
    })

    expect(kiemTraCapsLock(event)).toBe(true)
  })
})
