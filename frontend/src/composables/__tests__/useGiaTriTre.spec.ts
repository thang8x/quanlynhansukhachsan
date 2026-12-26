import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { effectScope, nextTick, ref } from 'vue'
import { useGiaTriTre } from '../useGiaTriTre'

describe('useGiaTriTre', () => {
  beforeEach(() => { vi.useFakeTimers() })
  afterEach(() => { vi.useRealTimers() })

  it('chỉ cập nhật một lần sau khoảng trễ khi gõ liên tiếp', async () => {
    const scope = effectScope()
    const nguon = ref('')
    const tre = scope.run(() => useGiaTriTre(nguon, 300))!
    for (const v of ['a', 'an', 'anh']) {
      nguon.value = v
      await nextTick()
      vi.advanceTimersByTime(100)
    }
    expect(tre.value).toBe('')
    vi.advanceTimersByTime(300)
    expect(tre.value).toBe('anh')
    scope.stop()
  })

  it('hủy hẹn giờ khi scope dừng', async () => {
    const scope = effectScope()
    const nguon = ref('x')
    const tre = scope.run(() => useGiaTriTre(nguon, 300))!
    nguon.value = 'y'
    await nextTick()
    scope.stop()
    vi.advanceTimersByTime(500)
    expect(tre.value).toBe('x')
  })
})
