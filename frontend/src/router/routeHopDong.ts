import type { RouteRecordRaw } from 'vue-router'

/**
 * Trang form của màn "Cấu hình hợp đồng" (F3A.1 – D11: form thêm / sửa là trang riêng).
 * `dieuKien` theo quyền GHI tương ứng (module-3/04 §2, §5); "tao" khai báo trước `:id`.
 */
const idTuRoute = (route: { params: Record<string, unknown> }) => ({ id: Number(route.params.id) })
const GOC = 'nhan-su/hop-dong/cau-hinh'

export function routeFormCauHinhHopDong(): RouteRecordRaw[] {
  const phuCap = { quyen: ['HOP_DONG.QUAN_LY'] }
  const nguoiKy = { quyen: ['MAU_VAN_BAN.QUAN_LY'] }
  const lttv = { quyen: ['CAU_HINH.SUA_LUONG'] }
  return [
    {
      path: `${GOC}/phu-cap/tao`, name: 'nhan-su.hop-dong.cau-hinh.phu-cap.tao',
      component: () => import('@/views/hop-dong/FormLoaiPhuCapView.vue'), meta: { tieuDe: 'Thêm loại phụ cấp', dieuKien: phuCap },
    },
    {
      path: `${GOC}/phu-cap/:id(\\d+)/sua`, name: 'nhan-su.hop-dong.cau-hinh.phu-cap.sua', props: idTuRoute,
      component: () => import('@/views/hop-dong/FormLoaiPhuCapView.vue'), meta: { tieuDe: 'Sửa loại phụ cấp', dieuKien: phuCap },
    },
    {
      path: `${GOC}/nguoi-ky/tao`, name: 'nhan-su.hop-dong.cau-hinh.nguoi-ky.tao',
      component: () => import('@/views/hop-dong/FormNguoiKyView.vue'), meta: { tieuDe: 'Thêm người ký đại diện', dieuKien: nguoiKy },
    },
    {
      path: `${GOC}/nguoi-ky/:id(\\d+)/sua`, name: 'nhan-su.hop-dong.cau-hinh.nguoi-ky.sua', props: idTuRoute,
      component: () => import('@/views/hop-dong/FormNguoiKyView.vue'), meta: { tieuDe: 'Sửa người ký đại diện', dieuKien: nguoiKy },
    },
    {
      path: `${GOC}/mau-van-ban/tao`, name: 'nhan-su.hop-dong.mau-van-ban.tao',
      component: () => import('@/views/hop-dong/FormMauVanBanView.vue'), meta: { tieuDe: 'Tải mẫu văn bản', dieuKien: nguoiKy },
    },
    {
      path: `${GOC}/mau-van-ban/:id(\\d+)`, name: 'nhan-su.hop-dong.mau-van-ban.chi-tiet', props: idTuRoute,
      component: () => import('@/views/hop-dong/ChiTietMauVanBanView.vue'), meta: { tieuDe: 'Mẫu văn bản', dieuKien: nguoiKy },
    },
    {
      path: `${GOC}/don-vi/sua`, name: 'nhan-su.hop-dong.cau-hinh.don-vi.sua',
      component: () => import('@/views/hop-dong/FormThongTinDonViView.vue'),
      meta: { tieuDe: 'Sửa thông tin đơn vị', dieuKien: { quyen: ['CAU_HINH.SUA_HE_THONG'] } },
    },
    {
      path: `${GOC}/luong-toi-thieu/tao`, name: 'nhan-su.hop-dong.cau-hinh.luong-toi-thieu.tao',
      component: () => import('@/views/hop-dong/FormLuongToiThieuVungView.vue'), meta: { tieuDe: 'Thêm lương tối thiểu vùng', dieuKien: lttv },
    },
    {
      path: `${GOC}/luong-toi-thieu/:id(\\d+)/sua`, name: 'nhan-su.hop-dong.cau-hinh.luong-toi-thieu.sua', props: idTuRoute,
      component: () => import('@/views/hop-dong/FormLuongToiThieuVungView.vue'), meta: { tieuDe: 'Sửa lương tối thiểu vùng', dieuKien: lttv },
    },
  ]
}

/**
 * Hợp đồng lao động – đợt 3B (05 §3.1–§3.5). Danh sách + "của tôi" lấy meta từ menu (khai báo ở index.ts);
 * tạo / sửa / chi tiết khai báo ở đây ("tao" trước `:id`). Phạm vi từng HĐ do backend kiểm (KHONG_DU_QUYEN).
 */
export function routeHopDong(): RouteRecordRaw[] {
  const xem = { quyen: ['HOP_DONG.XEM'], phamViToiThieu: 'BO_PHAN' as const }
  const quanLy = { quyen: ['HOP_DONG.QUAN_LY'] }
  return [
    {
      path: 'nhan-su/hop-dong/tao', name: 'nhan-su.hop-dong.tao',
      component: () => import('@/views/hop-dong/FormHopDongView.vue'), meta: { tieuDe: 'Lập hợp đồng', dieuKien: quanLy },
    },
    {
      path: 'nhan-su/hop-dong/:id(\\d+)/sua', name: 'nhan-su.hop-dong.sua', props: idTuRoute,
      component: () => import('@/views/hop-dong/FormHopDongView.vue'), meta: { tieuDe: 'Sửa hợp đồng', dieuKien: quanLy },
    },
    {
      path: 'nhan-su/hop-dong/:id(\\d+)/in', name: 'nhan-su.hop-dong.in', props: idTuRoute,
      component: () => import('@/views/hop-dong/InHopDongView.vue'), meta: { tieuDe: 'In trình ký hợp đồng', dieuKien: quanLy },
    },
    {
      path: 'nhan-su/hop-dong/:id(\\d+)/cham-dut', name: 'nhan-su.hop-dong.cham-dut', props: idTuRoute,
      component: () => import('@/views/hop-dong/ChamDutHopDongView.vue'), meta: { tieuDe: 'Chấm dứt hợp đồng', dieuKien: quanLy },
    },
    // Phụ lục (đợt 3D – 05 §3.11): lập trên HĐ; chi tiết / sửa / in theo id phụ lục.
    {
      path: 'nhan-su/hop-dong/:id(\\d+)/phu-luc/tao', name: 'nhan-su.hop-dong.phu-luc.tao',
      props: (route) => ({ hopDongId: Number(route.params.id) }),
      component: () => import('@/views/hop-dong/FormPhuLucView.vue'), meta: { tieuDe: 'Lập phụ lục', dieuKien: quanLy },
    },
    {
      path: 'nhan-su/hop-dong/phu-luc/:id(\\d+)/sua', name: 'nhan-su.hop-dong.phu-luc.sua', props: idTuRoute,
      component: () => import('@/views/hop-dong/FormPhuLucView.vue'), meta: { tieuDe: 'Sửa phụ lục', dieuKien: quanLy },
    },
    {
      path: 'nhan-su/hop-dong/phu-luc/:id(\\d+)/in', name: 'nhan-su.hop-dong.phu-luc.in', props: idTuRoute,
      component: () => import('@/views/hop-dong/InPhuLucView.vue'), meta: { tieuDe: 'In trình ký phụ lục', dieuKien: quanLy },
    },
    {
      path: 'nhan-su/hop-dong/phu-luc/:id(\\d+)', name: 'nhan-su.hop-dong.phu-luc.chi-tiet', props: idTuRoute,
      component: () => import('@/views/hop-dong/ChiTietPhuLucView.vue'), meta: { tieuDe: 'Chi tiết phụ lục', dieuKien: xem },
    },
    {
      path: 'nhan-su/hop-dong/:id(\\d+)', name: 'nhan-su.hop-dong.chi-tiet', props: idTuRoute,
      component: () => import('@/views/hop-dong/ChiTietHopDongView.vue'), meta: { tieuDe: 'Chi tiết hợp đồng', dieuKien: xem },
    },
  ]
}
