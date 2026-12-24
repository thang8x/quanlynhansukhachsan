import type { RouteMeta, RouteRecordRaw } from 'vue-router'

/**
 * Đơn từ – đợt 4A (module-4/05 §3.1–§3.3): màn Cấu hình nghỉ phép + trang form loại nghỉ / ngày lễ
 * ("tao" khai báo trước `:id`) và Lịch nghỉ tuần. Trang của mục menu nhận `meta` từ registry qua `metaTuMenu`.
 */
const idTuRoute = (route: { params: Record<string, unknown> }) => ({ id: Number(route.params.id) })
const GOC = 'don-tu/cau-hinh'

export function routeDonTu(metaTuMenu: (routeName: string) => RouteMeta): RouteRecordRaw[] {
  const quanLy = { quyen: ['PHEP.QUAN_LY'] }
  const formLoai = () => import('@/views/don-tu/FormLoaiNghiView.vue')
  const formLe = () => import('@/views/don-tu/FormNgayLeView.vue')
  return [
    {
      path: GOC, name: 'don-tu.cau-hinh',
      component: () => import('@/views/don-tu/CauHinhNghiPhepView.vue'), meta: metaTuMenu('don-tu.cau-hinh'),
    },
    { path: `${GOC}/loai-nghi/tao`, name: 'don-tu.cau-hinh.loai-nghi.tao', component: formLoai,
      meta: { tieuDe: 'Thêm loại nghỉ', dieuKien: quanLy } },
    { path: `${GOC}/loai-nghi/:id(\\d+)/sua`, name: 'don-tu.cau-hinh.loai-nghi.sua', props: idTuRoute, component: formLoai,
      meta: { tieuDe: 'Sửa loại nghỉ', dieuKien: quanLy } },
    { path: `${GOC}/ngay-le/tao`, name: 'don-tu.cau-hinh.ngay-le.tao', component: formLe,
      meta: { tieuDe: 'Thêm ngày lễ', dieuKien: quanLy } },
    { path: `${GOC}/ngay-le/:id(\\d+)/sua`, name: 'don-tu.cau-hinh.ngay-le.sua', props: idTuRoute, component: formLe,
      meta: { tieuDe: 'Sửa ngày lễ', dieuKien: quanLy } },
    {
      path: 'don-tu/lich-nghi-tuan', name: 'don-tu.lich-nghi-tuan',
      component: () => import('@/views/don-tu/LichNghiTuanView.vue'), meta: metaTuMenu('don-tu.lich-nghi-tuan'),
    },
  ]
}
