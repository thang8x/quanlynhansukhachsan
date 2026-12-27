import type { Component } from 'vue'

/** Biểu tượng truyền vào component Win* (component của lucide-vue-next). */
export type IconComponent = Component

export type SortDirection = 'asc' | 'desc'

export interface SortState {
  key: string
  direction: SortDirection
}

/** Định nghĩa cột cho `WinDataTable`. */
export interface TableColumn<T> {
  /** Khóa cột – cũng là tên slot `cell-<key>` để tùy biến ô. */
  key: string
  label: string
  /** Lấy giá trị hiển thị/sắp xếp; mặc định `row[key]`. */
  value?: (row: T) => unknown
  /** Định dạng giá trị thành chuỗi (VD: `dinhDangTien`). */
  format?: (value: unknown, row: T) => string
  sortable?: boolean
  align?: 'left' | 'center' | 'right'
  /** Độ rộng CSS, VD `'160px'`. */
  width?: string
  /** Nhãn nhóm cột: các cột liền nhau cùng nhóm có chung một tiêu đề nhóm phía trên. */
  group?: string
}

export type StatusVariant = 'neutral' | 'accent' | 'success' | 'warning' | 'danger' | 'info' | 'brass'
export type InfoSeverity = 'info' | 'success' | 'warning' | 'error'

/** Một lựa chọn của `WinComboBox`. */
export interface LuaChon<T extends string | number = string | number> {
  value: T
  label: string
  /** Dòng phụ nhỏ dưới nhãn (VD: mã, bộ phận). */
  moTa?: string
  disabled?: boolean
}

/** Một tab của `WinTabs` – nội dung đặt ở slot `panel-<key>`. */
export interface TheTab {
  key: string
  label: string
  icon?: IconComponent
  /** Số đếm nhỏ cạnh nhãn. */
  badge?: string | number
  disabled?: boolean
}

/** Một nút của `WinTreeView`. */
export interface NutCay {
  id: number | string
  label: string
  /** Chữ phụ bên phải (VD: số nhân viên). */
  phu?: string | number
  /** Hiển thị mờ (VD: bộ phận đã ngừng). */
  mo?: boolean
  children?: NutCay[]
}
