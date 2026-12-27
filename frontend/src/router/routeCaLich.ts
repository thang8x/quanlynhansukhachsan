import type { RouteMeta, RouteRecordRaw } from 'vue-router'

/**
 * Ca & lịch – đợt 5A (module-5/05 §2): màn "Ca & mẫu xoay vòng" + trang form ca / mẫu / kíp ("tao" khai báo trước
 * `:id`). Trang tự vẽ tiêu đề đã dịch ⇒ `anTieuDe` (tránh tiêu đề cứng của layout – TIEN_DO M4 §5e #16).
 */
const idTuRoute = (route: { params: Record<string, unknown> }) => ({ id: Number(route.params.id) })
const GOC = 'ca-lich'

export function routeCaLich(metaTuMenu: (routeName: string) => RouteMeta): RouteRecordRaw[] {
  const quanLy = { quyen: ['CA.QUAN_LY'] }
  const meta = (tieuDe: string): RouteMeta => ({ tieuDe, dieuKien: quanLy, anTieuDe: true })
  const formCa = () => import('@/views/ca-lich/FormCaView.vue')
  const formMau = () => import('@/views/ca-lich/FormMauXoayVongView.vue')
  const formKip = () => import('@/views/ca-lich/FormKipView.vue')
  return [
    {
      path: `${GOC}/ca`, name: 'ca-lich.ca',
      component: () => import('@/views/ca-lich/CaMauXoayVongView.vue'), meta: { ...metaTuMenu('ca-lich.ca'), anTieuDe: true },
    },
    { path: `${GOC}/ca/tao`, name: 'ca-lich.ca.tao', component: formCa, meta: meta('Thêm ca') },
    { path: `${GOC}/ca/:id(\\d+)/sua`, name: 'ca-lich.ca.sua', props: idTuRoute, component: formCa, meta: meta('Sửa ca') },
    { path: `${GOC}/mau/tao`, name: 'ca-lich.mau.tao', component: formMau, meta: meta('Thêm mẫu xoay vòng') },
    { path: `${GOC}/mau/:id(\\d+)/sua`, name: 'ca-lich.mau.sua', props: idTuRoute, component: formMau, meta: meta('Sửa mẫu xoay vòng') },
    { path: `${GOC}/kip/tao`, name: 'ca-lich.kip.tao', component: formKip, meta: meta('Thêm kíp') },
    { path: `${GOC}/kip/:id(\\d+)/sua`, name: 'ca-lich.kip.sua', props: idTuRoute, component: formKip, meta: meta('Sửa kíp') },
    // Đợt 5B – lịch của tôi + đổi ca (05 §3.6)
    {
      path: 'ca-nhan/lich', name: 'ca-nhan.lich',
      component: () => import('@/views/ca-nhan/LichCuaToiView.vue'), meta: { ...metaTuMenu('ca-nhan.lich'), anTieuDe: true },
    },
    {
      path: 'ca-nhan/lich/doi-ca/tao', name: 'ca-nhan.lich.doi-ca', component: () => import('@/views/ca-nhan/FormDoiCaView.vue'),
      meta: { tieuDe: 'Đổi ca', dieuKien: { quyen: ['DON.TAO'], canNhanVien: true }, anTieuDe: true },
    },
    // Đợt 5F.1 – kế hoạch công suất (M5-AN-05)
    {
      path: `${GOC}/ke-hoach-cong-suat`, name: 'ca-lich.ke-hoach-cong-suat',
      component: () => import('@/views/ca-lich/KeHoachCongSuatView.vue'), meta: { ...metaTuMenu('ca-lich.ke-hoach-cong-suat'), anTieuDe: true },
    },
    // Đợt 5B – lưới lịch (05 §3.5)
    {
      path: `${GOC}/lich`, name: 'ca-lich.lich',
      component: () => import('@/views/ca-lich/LichPhanCaView.vue'), meta: { ...metaTuMenu('ca-lich.lich'), anTieuDe: true },
    },
    // Đợt 5C – chấm công ngày, import, công của tôi (05 §3.7–§3.9)
    {
      path: 'cham-cong', name: 'cham-cong.ngay',
      component: () => import('@/views/cham-cong/BangChamCongNgayView.vue'), meta: { ...metaTuMenu('cham-cong.ngay'), anTieuDe: true },
    },
    {
      path: 'cham-cong/import', name: 'cham-cong.import', component: () => import('@/views/cham-cong/ImportChamCongView.vue'),
      meta: { tieuDe: 'Import chấm công', dieuKien: { quyen: ['CHAM_CONG.IMPORT'] }, anTieuDe: true },
    },
    // Đợt 5D – bảng công tháng (05 §3.10)
    {
      path: 'cham-cong/bang-cong', name: 'cham-cong.bang-cong',
      component: () => import('@/views/cham-cong/BangCongThangView.vue'), meta: { ...metaTuMenu('cham-cong.bang-cong'), anTieuDe: true },
    },
    {
      path: 'ca-nhan/cham-cong', name: 'ca-nhan.cham-cong',
      component: () => import('@/views/ca-nhan/CongCuaToiView.vue'), meta: { ...metaTuMenu('ca-nhan.cham-cong'), anTieuDe: true },
    },
  ]
}
