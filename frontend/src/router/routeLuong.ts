import type { RouteMeta, RouteRecordRaw } from 'vue-router'

/**
 * Lương – đợt 6A (module-6/05 §2): danh sách kỳ, không gian kỳ (tab Biến động / Quỹ SVC & hệ số HQ), cấu hình lương.
 * Trang của mục menu nhận `meta` từ registry qua `metaTuMenu`.
 */
export function routeLuong(metaTuMenu: (routeName: string) => RouteMeta): RouteRecordRaw[] {
  return [
    {
      path: 'luong/bang-luong', name: 'luong.bang-luong',
      component: () => import('@/views/luong/DanhSachKyLuong.vue'), meta: metaTuMenu('luong.bang-luong'),
    },
    {
      path: 'luong/bang-luong/:kyLuongId(\\d+)', name: 'luong.bang-luong.ky',
      props: (r) => ({ kyLuongId: Number(r.params.kyLuongId) }),
      component: () => import('@/views/luong/KyLuongView.vue'),
      meta: { ...metaTuMenu('luong.bang-luong'), anTieuDe: true },
    },
    {
      path: 'luong/cau-hinh', name: 'luong.cau-hinh',
      component: () => import('@/views/luong/CauHinhLuongView.vue'), meta: metaTuMenu('luong.cau-hinh'),
    },
  ]
}
