import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import { taoRouteSapCo, timMucTheoRoute } from '@/config/menu'
import { routeCaLich } from './routeCaLich'
import { routeDonTu } from './routeDonTu'
import { routeFormCauHinhHopDong, routeHopDong } from './routeHopDong'
import { routeLuong } from './routeLuong'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { duongDanQuayLai, thoaMan } from '@/utils/quyen'

/** `meta` của route ứng với một mục menu – điều kiện lấy từ registry, không khai báo lại. */
function metaTuMenu(routeName: string) {
  const muc = timMucTheoRoute(routeName)
  return { tieuDe: muc?.ten, dieuKien: muc?.dieuKien }
}

const routes: RouteRecordRaw[] = [
  {
    path: '/dang-nhap',
    name: 'dang-nhap',
    component: () => import('@/views/xac-thuc/DangNhapView.vue'),
    meta: { tieuDe: 'Đăng nhập', congKhai: true, chiKhach: true },
  },
  {
    // Một view cho cả 2 chế độ: bắt buộc (sau đăng nhập, không có menu) và tự nguyện (từ flyout tài khoản).
    path: '/doi-mat-khau',
    name: 'doi-mat-khau',
    component: () => import('@/views/xac-thuc/DoiMatKhauView.vue'),
    meta: { tieuDe: 'Đổi mật khẩu' },
  },
  {
    path: '/',
    component: () => import('@/layouts/AppLayout.vue'),
    children: [
      {
        path: '',
        name: 'tong-quan',
        component: () => import('@/views/DashboardView.vue'),
        meta: { ...metaTuMenu('tong-quan'), anTieuDe: true },
      },
      {
        path: 'he-thong/thong-tin',
        name: 'he-thong.thong-tin',
        component: () => import('@/views/he-thong/ThongTinHeThongView.vue'),
        meta: metaTuMenu('he-thong.thong-tin'),
      },
      {
        path: 'nhan-su/to-chuc',
        name: 'nhan-su.to-chuc',
        component: () => import('@/views/nhan-su/ToChucView.vue'),
        meta: metaTuMenu('nhan-su.to-chuc'),
      },
      {
        path: 'nhan-su/hop-dong/cau-hinh',
        name: 'nhan-su.hop-dong.cau-hinh',
        component: () => import('@/views/hop-dong/CauHinhHopDongView.vue'),
        meta: metaTuMenu('nhan-su.hop-dong.cau-hinh'),
      },
      ...routeFormCauHinhHopDong(),
      {
        path: 'nhan-su/hop-dong',
        name: 'nhan-su.hop-dong',
        component: () => import('@/views/hop-dong/HopDongView.vue'),
        meta: metaTuMenu('nhan-su.hop-dong'),
      },
      ...routeHopDong(),
      ...routeDonTu(metaTuMenu),
      ...routeCaLich(metaTuMenu),
      ...routeLuong(metaTuMenu),
      {
        path: 'nhan-su/nhan-vien',
        name: 'nhan-su.nhan-vien',
        component: () => import('@/views/nhan-su/NhanVienView.vue'),
        meta: metaTuMenu('nhan-su.nhan-vien'),
      },
      {
        // Đặt trước `:id` để "tao" không bị hiểu là id.
        path: 'nhan-su/nhan-vien/tao',
        name: 'nhan-su.nhan-vien.tao',
        component: () => import('@/views/nhan-su/TaoNhanVienView.vue'),
        meta: { tieuDe: 'Thêm nhân viên', dieuKien: { quyen: ['NHAN_VIEN.TAO'] } },
      },
      {
        path: 'nhan-su/nhan-vien/:id(\\d+)',
        name: 'nhan-su.nhan-vien.chi-tiet',
        component: () => import('@/views/nhan-su/ChiTietNhanVienView.vue'),
        props: (route) => ({ id: Number(route.params.id) }),
        // Phạm vi từng hồ sơ do backend kiểm (KHONG_DU_QUYEN) – guard chỉ cần quyền xem tối thiểu.
        meta: { tieuDe: 'Hồ sơ nhân viên', dieuKien: { quyen: ['NHAN_VIEN.XEM'], phamViToiThieu: 'BO_PHAN' as const } },
      },
      {
        path: 'nhan-su/quyet-dinh',
        name: 'nhan-su.quyet-dinh',
        component: () => import('@/views/nhan-su/QuyetDinhView.vue'),
        meta: metaTuMenu('nhan-su.quyet-dinh'),
      },
      {
        path: 'nhan-su/quyet-dinh/:id(\\d+)',
        name: 'nhan-su.quyet-dinh.chi-tiet',
        component: () => import('@/views/nhan-su/ChiTietQuyetDinhView.vue'),
        props: (route) => ({ id: Number(route.params.id) }),
        // Phạm vi từng quyết định do backend kiểm (KHONG_DU_QUYEN).
        meta: { tieuDe: 'Quyết định nhân sự', dieuKien: { quyen: ['QUYET_DINH.XEM'], phamViToiThieu: 'BO_PHAN' as const } },
      },
      {
        path: 'nhan-su/tuyen-dung',
        name: 'nhan-su.tuyen-dung',
        component: () => import('@/views/nhan-su/TuyenDungView.vue'),
        meta: metaTuMenu('nhan-su.tuyen-dung'),
      },
      {
        path: 'nhan-su/tuyen-dung/phieu/:id(\\d+)',
        name: 'nhan-su.tuyen-dung.phieu',
        component: () => import('@/views/nhan-su/ChiTietPhieuView.vue'),
        props: (route) => ({ id: Number(route.params.id) }),
        // Phạm vi từng phiếu do backend kiểm (KHONG_DU_QUYEN).
        meta: { tieuDe: 'Tuyển dụng', dieuKien: { quyen: ['TUYEN_DUNG.XEM'], phamViToiThieu: 'BO_PHAN' as const } },
      },
      {
        path: 'nhan-su/tuyen-dung/ho-so/tao',
        name: 'nhan-su.tuyen-dung.ho-so.tao',
        component: () => import('@/views/nhan-su/FormHoSoView.vue'),
        props: (route) => ({ phieu: /^\d+$/.test(String(route.query.phieu ?? '')) ? Number(route.query.phieu) : null }),
        meta: { tieuDe: 'Tuyển dụng', dieuKien: { quyen: ['TUYEN_DUNG.QUAN_LY'] } },
      },
      {
        path: 'nhan-su/tuyen-dung/ho-so/:id(\\d+)/sua',
        name: 'nhan-su.tuyen-dung.ho-so.sua',
        component: () => import('@/views/nhan-su/FormHoSoView.vue'),
        props: (route) => ({ id: Number(route.params.id) }),
        meta: { tieuDe: 'Tuyển dụng', dieuKien: { quyen: ['TUYEN_DUNG.QUAN_LY'] } },
      },
      {
        path: 'nhan-su/tuyen-dung/ho-so/:id(\\d+)',
        name: 'nhan-su.tuyen-dung.ho-so',
        component: () => import('@/views/nhan-su/ChiTietHoSoView.vue'),
        props: (route) => ({ id: Number(route.params.id) }),
        // Người phỏng vấn được phân công xem được dù không có quyền tuyển dụng – backend kiểm.
        meta: { tieuDe: 'Tuyển dụng' },
      },
      {
        path: 'ca-nhan/phong-van',
        name: 'ca-nhan.phong-van',
        component: () => import('@/views/ca-nhan/PhongVanCuaToiView.vue'),
        meta: metaTuMenu('ca-nhan.phong-van'),
      },
      {
        path: 'ca-nhan/hop-dong',
        name: 'ca-nhan.hop-dong',
        component: () => import('@/views/ca-nhan/HopDongCuaToiView.vue'),
        meta: metaTuMenu('ca-nhan.hop-dong'),
      },
      {
        path: 'ca-nhan/ho-so',
        name: 'ca-nhan.ho-so',
        component: () => import('@/views/ca-nhan/HoSoCuaToiView.vue'),
        meta: metaTuMenu('ca-nhan.ho-so'),
      },
      {
        path: 'he-thong/tai-khoan',
        name: 'he-thong.tai-khoan',
        component: () => import('@/views/he-thong/TaiKhoanView.vue'),
        meta: metaTuMenu('he-thong.tai-khoan'),
      },
      {
        path: 'he-thong/vai-tro',
        name: 'he-thong.vai-tro',
        component: () => import('@/views/he-thong/VaiTroView.vue'),
        meta: metaTuMenu('he-thong.vai-tro'),
      },
      {
        path: 'he-thong/danh-muc',
        name: 'he-thong.danh-muc',
        component: () => import('@/views/he-thong/DanhMucView.vue'),
        meta: metaTuMenu('he-thong.danh-muc'),
      },
      {
        path: '403',
        name: 'khong-co-quyen',
        component: () => import('@/views/KhongCoQuyenView.vue'),
        meta: { tieuDe: 'Không có quyền truy cập', anTieuDe: true },
      },
      ...taoRouteSapCo(),
    ],
  },
  {
    path: '/:duongDan(.*)*',
    name: 'khong-tim-thay',
    component: () => import('@/views/KhongTimThayView.vue'),
    meta: { tieuDe: 'Không tìm thấy trang', congKhai: true },
  },
]

// Trang xem nhanh bộ component Win* – chỉ có khi chạy dev
if (import.meta.env.DEV) {
  routes.unshift({
    path: '/thu-vien-giao-dien',
    name: 'thu-vien-giao-dien',
    component: () => import('@/views/ThuVienGiaoDienView.vue'),
    meta: { tieuDe: 'Thư viện giao diện', congKhai: true },
  })
}

export const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
  scrollBehavior: () => ({ top: 0 }),
})

/**
 * Thứ tự guard (docs/module-0/04-frontend.md F4): khôi phục phiên → công khai → chưa đăng nhập
 * → bắt buộc đổi mật khẩu → quyền → cho qua. Menu và guard dùng CHUNG `thoaMan` + registry.
 */
router.beforeEach(async (to) => {
  const xacThuc = useXacThucStore()
  await xacThuc.khoiTao()

  if (to.meta.congKhai) {
    return to.meta.chiKhach && xacThuc.daDangNhap ? duongDanQuayLai(to.query.quayLai) : true
  }
  if (!xacThuc.daDangNhap) {
    return { name: 'dang-nhap', query: to.fullPath === '/' ? {} : { quayLai: to.fullPath } }
  }
  if (xacThuc.batBuocDoiMatKhau) {
    return to.name === 'doi-mat-khau' ? true : { name: 'doi-mat-khau' }
  }
  if (!thoaMan(to.meta.dieuKien, xacThuc.nguoiDung)) {
    return { name: 'khong-co-quyen', query: { tu: to.fullPath } }
  }
  return true
})

const TEN_UNG_DUNG = import.meta.env.VITE_TEN_KHACH_SAN || 'Hotel HR'

router.afterEach((to) => {
  document.title = to.meta.tieuDe ? `${to.meta.tieuDe} · ${TEN_UNG_DUNG}` : TEN_UNG_DUNG
})
