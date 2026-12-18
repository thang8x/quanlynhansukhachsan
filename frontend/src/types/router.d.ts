import 'vue-router'
import type { DieuKienTruyCap } from '@/utils/quyen'

declare module 'vue-router' {
  interface RouteMeta {
    /** Tiêu đề trang (tab trình duyệt + tiêu đề 24px trong AppLayout). */
    tieuDe?: string
    /** Route không cần đăng nhập (VD: `/dang-nhap`). */
    congKhai?: boolean
    /** Chỉ dành cho khách: đã đăng nhập thì chuyển về `quayLai`/Tổng quan. */
    chiKhach?: boolean
    /** Điều kiện quyền – route của mục menu lấy từ registry `config/menu.ts`. Bỏ trống = mọi người đã đăng nhập. */
    dieuKien?: DieuKienTruyCap
    /** Ẩn tiêu đề trang chung của AppLayout (view tự vẽ header). */
    anTieuDe?: boolean
  }
}
