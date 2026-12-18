import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { InfoSeverity } from '@/types/ui'

export interface ThongBao {
  id: number
  severity: InfoSeverity
  title: string
  message?: string
}

const THOI_GIAN_HIEN_MAC_DINH_MS = 5000

/** Thông báo dạng toast (hiển thị bởi `WinToastHost` trong App.vue). */
export const useThongBaoStore = defineStore('thongBao', () => {
  const danhSach = ref<ThongBao[]>([])
  let idTiepTheo = 1

  function dong(id: number): void {
    danhSach.value = danhSach.value.filter((tb) => tb.id !== id)
  }

  function hien(severity: InfoSeverity, title: string, message?: string, thoiGianMs = THOI_GIAN_HIEN_MAC_DINH_MS): number {
    const id = idTiepTheo++
    danhSach.value.push({ id, severity, title, message })
    if (thoiGianMs > 0) window.setTimeout(() => dong(id), thoiGianMs)
    return id
  }

  return {
    danhSach,
    dong,
    thanhCong: (title: string, message?: string) => hien('success', title, message),
    thongTin: (title: string, message?: string) => hien('info', title, message),
    canhBao: (title: string, message?: string) => hien('warning', title, message),
    loi: (title: string, message?: string) => hien('error', title, message, 8000),
  }
})
