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
  const guiDon = () => import('@/views/don-tu/GuiDonNghiView.vue')
  const taoPhieuOT = () => import('@/views/don-tu/TaoPhieuOTView.vue')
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
    // Đợt 4B – số dư nghỉ (05 §3.6), kỳ phép năm (05 §3.12), đơn của tôi (05 §3.1).
    {
      path: 'don-tu/so-du', name: 'don-tu.so-du',
      component: () => import('@/views/don-tu/SoDuNghiView.vue'), meta: metaTuMenu('don-tu.so-du'),
    },
    { path: 'don-tu/so-du/dieu-chinh', name: 'don-tu.so-du.dieu-chinh',
      component: () => import('@/views/don-tu/DieuChinhSoDuView.vue'), meta: { tieuDe: 'Điều chỉnh số dư nghỉ', dieuKien: quanLy } },
    { path: 'don-tu/so-du/nhap', name: 'don-tu.so-du.nhap',
      component: () => import('@/views/don-tu/NhapSoDuDauKyView.vue'), meta: { tieuDe: 'Nhập số dư đầu kỳ', dieuKien: quanLy } },
    { path: 'don-tu/so-du/:id(\\d+)', name: 'don-tu.so-du.chi-tiet', props: idTuRoute,
      component: () => import('@/views/don-tu/SoDuNghiChiTietView.vue'), meta: metaTuMenu('don-tu.so-du') },
    { path: `${GOC}/ky-phep/:nam(\\d{4})/chot`, name: 'don-tu.cau-hinh.ky-phep.chot',
      props: (r) => ({ nam: Number(r.params.nam) }),
      component: () => import('@/views/don-tu/ChotKyPhepView.vue'), meta: { tieuDe: 'Chốt kỳ phép năm', dieuKien: quanLy } },
    {
      path: 'ca-nhan/don', name: 'ca-nhan.don',
      component: () => import('@/views/ca-nhan/DonCuaToiView.vue'), meta: metaTuMenu('ca-nhan.don'),
    },
    // Đợt 4C – đơn nghỉ & duyệt (05 §2). "tao" khai báo trước `:id`; chi tiết chỉ cần DON.XEM (NV xem đơn của mình).
    { path: 'ca-nhan/don/nghi-phep/tao', name: 'ca-nhan.don.nghi-phep.tao', component: guiDon,
      meta: { tieuDe: 'Gửi đơn nghỉ', dieuKien: { quyen: ['DON.TAO'], canNhanVien: true } } },
    {
      path: 'don-tu/nghi-phep', name: 'don-tu.nghi-phep',
      component: () => import('@/views/don-tu/DonNghiView.vue'), meta: metaTuMenu('don-tu.nghi-phep'),
    },
    { path: 'don-tu/nghi-phep/tao', name: 'don-tu.nghi-phep.tao', component: guiDon,
      meta: { tieuDe: 'Gửi đơn nghỉ hộ', dieuKien: { quyen: ['DON.TAO'], phamViToiThieu: 'TOAN_KHACH_SAN' } } },
    { path: 'don-tu/nghi-phep/:id(\\d+)', name: 'don-tu.nghi-phep.chi-tiet', props: idTuRoute,
      component: () => import('@/views/don-tu/DonNghiChiTietView.vue'), meta: { tieuDe: 'Chi tiết đơn nghỉ', dieuKien: { quyen: ['DON.XEM'] } } },
    {
      path: 'don-tu/duyet', name: 'don-tu.duyet',
      component: () => import('@/views/don-tu/DuyetDonView.vue'), meta: metaTuMenu('don-tu.duyet'),
    },
    // Đợt 4D – tăng ca (05 §2). "tao" khai báo trước `:id`; NV tự đăng ký dùng chung form (khóa NV là chính mình).
    { path: 'ca-nhan/don/tang-ca/tao', name: 'ca-nhan.don.tang-ca.tao', component: taoPhieuOT,
      meta: { tieuDe: 'Đăng ký tăng ca', dieuKien: { quyen: ['DON.TAO'], canNhanVien: true } } },
    {
      path: 'don-tu/tang-ca', name: 'don-tu.tang-ca',
      component: () => import('@/views/don-tu/PhieuOTView.vue'), meta: metaTuMenu('don-tu.tang-ca'),
    },
    { path: 'don-tu/tang-ca/tao', name: 'don-tu.tang-ca.tao', component: taoPhieuOT,
      meta: { tieuDe: 'Lập phiếu tăng ca', dieuKien: { quyen: ['DON.TAO'], phamViToiThieu: 'BO_PHAN' } } },
    { path: 'don-tu/tang-ca/:id(\\d+)', name: 'don-tu.tang-ca.chi-tiet', props: idTuRoute,
      component: () => import('@/views/don-tu/PhieuOTChiTietView.vue'), meta: { tieuDe: 'Chi tiết phiếu tăng ca', dieuKien: { quyen: ['DON.XEM'] } } },
    {
      path: 'don-tu/bao-cao-ot', name: 'don-tu.bao-cao-ot',
      component: () => import('@/views/don-tu/BaoCaoOTView.vue'), meta: metaTuMenu('don-tu.bao-cao-ot'),
    },
    {
      path: 'don-tu/ky', name: 'don-tu.ky',
      component: () => import('@/views/don-tu/KyDonTuView.vue'), meta: metaTuMenu('don-tu.ky'),
    },
    {
      path: 'don-tu/lich-nghi', name: 'don-tu.lich-nghi',
      component: () => import('@/views/don-tu/LichNghiPhepView.vue'), meta: metaTuMenu('don-tu.lich-nghi'),
    },
    {
      path: 'don-tu/lich-nghi-tuan', name: 'don-tu.lich-nghi-tuan',
      component: () => import('@/views/don-tu/LichNghiTuanView.vue'), meta: metaTuMenu('don-tu.lich-nghi-tuan'),
    },
  ]
}
