import {
  Banknote,
  CalendarCheck,
  CalendarDays,
  CalendarRange,
  ChartColumn,
  Clock,
  FilePen,
  FileSignature,
  Fingerprint,
  Hourglass,
  FolderArchive,
  Inbox,
  Info,
  KeyRound,
  LayoutDashboard,
  ListTree,
  Network,
  Receipt,
  Repeat,
  TrendingUp,
  Sheet,
  Timer,
  ShieldCheck,
  SlidersHorizontal,
  Stamp,
  UserCog,
  UserPlus,
  UserRound,
  Users,
  Wallet,
} from 'lucide-vue-next'
import type { RouteRecordRaw } from 'vue-router'
import type { IconComponent } from '@/types/ui'
import { thoaMan, type DieuKienTruyCap, type NguoiDungPhanQuyen } from '@/utils/quyen'
import { chuanHoaTimKiem } from '@/composables/useDataTable'

export type { DieuKienTruyCap } from '@/utils/quyen'
export type MocTrienKhai = 'M2' | 'M3' | 'M4' | 'M5' | 'M6' | 'M7'

/**
 * MỘT NGUỒN SỰ THẬT cho sidebar, ô tìm kiếm, khối Lối tắt và `meta.dieuKien` của route
 * (docs/module-0/02-cau-truc-menu.md). Thêm phân hệ: đổi `trangThai` → 'san-sang' + trỏ `routeName` tới view thật.
 */
export interface MucMenu {
  ma: string
  ten: string
  icon: IconComponent
  routeName: string
  duongDan: string
  dieuKien: DieuKienTruyCap
  trangThai: 'san-sang' | 'sap-co'
  moc?: MocTrienKhai
  moTa?: string
  loiTat?: boolean
  tuKhoa?: readonly string[]
}

export interface NhomMenu {
  ma: string
  ten?: string
  viTri: 'tren' | 'chan'
  muc: MucMenu[]
}

type MucSapCo = Omit<MucMenu, 'trangThai' | 'moc'> & { moc: MocTrienKhai }
const sapCo = (muc: MucSapCo): MucMenu => ({ ...muc, trangThai: 'sap-co' })

export const MENU: readonly NhomMenu[] = [
  {
    ma: 'tong-quan',
    viTri: 'tren',
    muc: [
      {
        ma: 'tong-quan', ten: 'Tổng quan', icon: LayoutDashboard, routeName: 'tong-quan', duongDan: '/',
        dieuKien: { quyen: ['DASHBOARD.XEM'] }, trangThai: 'san-sang', tuKhoa: ['dashboard', 'trang chu'],
      },
    ],
  },
  {
    ma: 'ca-nhan',
    ten: 'Cá nhân',
    viTri: 'tren',
    muc: [
      {
        ma: 'ca-nhan.ho-so', ten: 'Hồ sơ của tôi', icon: UserRound, routeName: 'ca-nhan.ho-so', duongDan: '/ca-nhan/ho-so',
        dieuKien: { quyen: ['NHAN_VIEN.XEM'], canNhanVien: true }, trangThai: 'san-sang', moTa: 'Xem và cập nhật thông tin cá nhân, giấy tờ, người phụ thuộc.',
      },
      {
        // Mọi NV liên kết tài khoản có thể được phân công phỏng vấn (không cần quyền tuyển dụng).
        ma: 'ca-nhan.phong-van', ten: 'Lịch phỏng vấn', icon: CalendarCheck, routeName: 'ca-nhan.phong-van', duongDan: '/ca-nhan/phong-van',
        dieuKien: { canNhanVien: true }, trangThai: 'san-sang', tuKhoa: ['phong van', 'ung vien'], moTa: 'Các buổi phỏng vấn bạn được phân công.',
      },
      {
        ma: 'ca-nhan.hop-dong', ten: 'Hợp đồng của tôi', icon: FileSignature, routeName: 'ca-nhan.hop-dong', duongDan: '/ca-nhan/hop-dong',
        dieuKien: { quyen: ['HOP_DONG.XEM'], canNhanVien: true }, trangThai: 'san-sang', moTa: 'Hợp đồng lao động đã duyệt của bạn.',
      },
      {
        ma: 'ca-nhan.lich', ten: 'Lịch của tôi', icon: CalendarDays, routeName: 'ca-nhan.lich', duongDan: '/ca-nhan/lich',
        dieuKien: { quyen: ['LICH.XEM'], canNhanVien: true }, trangThai: 'san-sang', loiTat: true, tuKhoa: ['doi ca', 'nhuong ca'],
        moTa: 'Lịch ca làm việc theo tháng, đổi / nhường ca.',
      },
      {
        ma: 'ca-nhan.cham-cong', ten: 'Công của tôi', icon: Clock, routeName: 'ca-nhan.cham-cong', duongDan: '/ca-nhan/cham-cong',
        dieuKien: { quyen: ['CHAM_CONG.XEM'], canNhanVien: true }, trangThai: 'san-sang', tuKhoa: ['giai trinh', 'cong'],
        moTa: 'Giờ vào/ra, công, tăng ca của bạn.',
      },
      {
        // Đợt 4B: tab "Số dư"; tab đơn nghỉ phép / tăng ca thêm ở 4C / 4D.
        ma: 'ca-nhan.don', ten: 'Đơn của tôi', icon: FilePen, routeName: 'ca-nhan.don', duongDan: '/ca-nhan/don',
        dieuKien: { quyen: ['DON.TAO'], canNhanVien: true }, trangThai: 'san-sang', loiTat: true,
        tuKhoa: ['nghi phep', 'gui don', 'so du phep', 'nghi bu'], moTa: 'Gửi đơn nghỉ phép, tăng ca, đổi ca; xem số dư phép và nghỉ bù.',
      },
      sapCo({ ma: 'ca-nhan.phieu-luong', ten: 'Phiếu lương', icon: Wallet, routeName: 'ca-nhan.phieu-luong', duongDan: '/ca-nhan/phieu-luong',
        dieuKien: { quyen: ['PHIEU_LUONG.XEM'], canNhanVien: true }, moc: 'M6', loiTat: true, moTa: 'Phiếu lương hằng tháng của bạn.' }),
    ],
  },
  {
    ma: 'nhan-su',
    ten: 'Nhân sự',
    viTri: 'tren',
    muc: [
      {
        ma: 'nhan-su.nhan-vien', ten: 'Nhân viên', icon: Users, routeName: 'nhan-su.nhan-vien', duongDan: '/nhan-su/nhan-vien',
        dieuKien: { quyen: ['NHAN_VIEN.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang', loiTat: true, tuKhoa: ['ho so'],
        moTa: 'Danh sách và hồ sơ nhân viên theo phạm vi của bạn.',
      },
      {
        ma: 'nhan-su.tuyen-dung', ten: 'Tuyển dụng', icon: UserPlus, routeName: 'nhan-su.tuyen-dung', duongDan: '/nhan-su/tuyen-dung',
        dieuKien: { quyen: ['TUYEN_DUNG.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang', loiTat: true,
        tuKhoa: ['ung vien', 'phong van', 'nhu cau'], moTa: 'Phiếu nhu cầu, hồ sơ ứng viên, phỏng vấn, đề nghị và tiếp nhận.',
      },
      {
        ma: 'nhan-su.to-chuc', ten: 'Tổ chức', icon: Network, routeName: 'nhan-su.to-chuc', duongDan: '/nhan-su/to-chuc',
        dieuKien: { quyen: ['TO_CHUC.XEM'] }, trangThai: 'san-sang', tuKhoa: ['bo phan', 'chuc danh', 'cap bac', 'chuc vu'],
        moTa: 'Sơ đồ bộ phận, chức danh, cấp bậc, chức vụ.',
      },
      {
        ma: 'nhan-su.quyet-dinh', ten: 'Quyết định nhân sự', icon: Stamp, routeName: 'nhan-su.quyet-dinh', duongDan: '/nhan-su/quyet-dinh',
        dieuKien: { quyen: ['QUYET_DINH.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang', tuKhoa: ['bo nhiem', 'dieu chuyen', 'thoi viec'],
        moTa: 'Bổ nhiệm, điều chuyển, khen thưởng, kỷ luật, thôi việc.',
      },
      {
        ma: 'nhan-su.hop-dong.cau-hinh', ten: 'Cấu hình hợp đồng', icon: SlidersHorizontal, routeName: 'nhan-su.hop-dong.cau-hinh',
        duongDan: '/nhan-su/hop-dong/cau-hinh', dieuKien: { quyen: ['HOP_DONG.QUAN_LY', 'MAU_VAN_BAN.QUAN_LY', 'CAU_HINH.XEM'] },
        trangThai: 'san-sang', tuKhoa: ['nguoi ky', 'phu cap', 'thong tin don vi', 'luong toi thieu vung'],
        moTa: 'Người ký đại diện, loại phụ cấp, thông tin đơn vị, lương tối thiểu vùng.',
      },
      {
        ma: 'nhan-su.hop-dong', ten: 'Hợp đồng', icon: FileSignature, routeName: 'nhan-su.hop-dong', duongDan: '/nhan-su/hop-dong',
        dieuKien: { quyen: ['HOP_DONG.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang', loiTat: true,
        tuKhoa: ['hop dong lao dong', 'tai ky', 'het han'], moTa: 'Hợp đồng lao động: lập, trình duyệt, theo dõi hạn.',
      },
    ],
  },
  {
    ma: 'ca-cham-cong',
    ten: 'Ca & chấm công',
    viTri: 'tren',
    muc: [
      {
        ma: 'ca-lich.ca', ten: 'Ca & mẫu xoay vòng', icon: Repeat, routeName: 'ca-lich.ca', duongDan: '/ca-lich/ca',
        dieuKien: { quyen: ['CA.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang', tuKhoa: ['ca lam viec', 'xoay ca', 'kip'],
        moTa: 'Định nghĩa ca làm việc, mẫu xoay ca, kíp và định biên.',
      },
      {
        ma: 'ca-lich.ke-hoach-cong-suat', ten: 'Kế hoạch công suất', icon: TrendingUp, routeName: 'ca-lich.ke-hoach-cong-suat',
        duongDan: '/ca-lich/ke-hoach-cong-suat', dieuKien: { quyen: ['CA.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang',
        tuKhoa: ['cong suat', 'phong ban', 'dinh bien mua'], moTa: 'Kế hoạch và thực tế phòng bán theo ngày cho định biên đề xuất.',
      },
      {
        ma: 'ca-lich.lich', ten: 'Lịch phân ca', icon: CalendarRange, routeName: 'ca-lich.lich', duongDan: '/ca-lich/lich',
        dieuKien: { quyen: ['LICH.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang', loiTat: true, tuKhoa: ['xep ca', 'phan ca'],
        moTa: 'Xếp ca cho bộ phận theo tháng, sinh theo mẫu, công bố.',
      },
      {
        ma: 'cham-cong.ngay', ten: 'Chấm công', icon: Fingerprint, routeName: 'cham-cong.ngay', duongDan: '/cham-cong',
        dieuKien: { quyen: ['CHAM_CONG.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang', tuKhoa: ['van tay', 'import'],
        moTa: 'Dữ liệu vào/ra, đối soát với lịch ca.',
      },
      {
        ma: 'cham-cong.bang-cong', ten: 'Bảng công', icon: Sheet, routeName: 'cham-cong.bang-cong', duongDan: '/cham-cong/bang-cong',
        dieuKien: { quyen: ['BANG_CONG.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang', tuKhoa: ['bang cong', 'chot cong', 'doi soat'],
        moTa: 'Tổng hợp, xác nhận và chốt công tháng.',
      },
    ],
  },
  {
    ma: 'don-tu',
    ten: 'Đơn từ',
    viTri: 'tren',
    muc: [
      {
        ma: 'don-tu.duyet', ten: 'Duyệt đơn', icon: Inbox, routeName: 'don-tu.duyet', duongDan: '/don-tu/duyet',
        dieuKien: { quyen: ['DON.DUYET', 'DON.DUYET_CAP2'] }, trangThai: 'san-sang', loiTat: true,
        tuKhoa: ['duyet don', 'hop duyet'], moTa: 'Duyệt đơn nghỉ phép và phiếu tăng ca (đổi ca ở các đợt sau).',
      },
      {
        ma: 'don-tu.lich-nghi', ten: 'Lịch nghỉ phép', icon: CalendarRange, routeName: 'don-tu.lich-nghi', duongDan: '/don-tu/lich-nghi',
        dieuKien: { quyen: ['DON.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang',
        tuKhoa: ['lich nghi', 'gantt', 'ai nghi'], moTa: 'Ai nghỉ ngày nào trong bộ phận; đổi thời gian đơn chờ duyệt.',
      },
      {
        ma: 'don-tu.nghi-phep', ten: 'Đơn nghỉ', icon: FilePen, routeName: 'don-tu.nghi-phep', duongDan: '/don-tu/nghi-phep',
        dieuKien: { quyen: ['DON.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang',
        tuKhoa: ['don nghi phep', 'don ho'], moTa: 'Danh sách đơn nghỉ của nhân viên, gửi đơn hộ.',
      },
      {
        ma: 'don-tu.tang-ca', ten: 'Tăng ca', icon: Timer, routeName: 'don-tu.tang-ca', duongDan: '/don-tu/tang-ca',
        dieuKien: { quyen: ['DON.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang',
        tuKhoa: ['tang ca', 'lam them', 'ot', 'phieu ot'], moTa: 'Phiếu tăng ca: lập cho nhiều nhân viên, duyệt, xác nhận giờ thực tế.',
      },
      {
        ma: 'don-tu.so-du', ten: 'Số dư nghỉ', icon: Hourglass, routeName: 'don-tu.so-du', duongDan: '/don-tu/so-du',
        dieuKien: { quyen: ['DON.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang',
        tuKhoa: ['so du phep', 'phep ton', 'nghi bu', 'cap phep'], moTa: 'Số dư phép năm, phép tồn và giờ nghỉ bù của nhân viên.',
      },
      {
        ma: 'don-tu.lich-nghi-tuan', ten: 'Lịch nghỉ tuần', icon: CalendarDays, routeName: 'don-tu.lich-nghi-tuan',
        duongDan: '/don-tu/lich-nghi-tuan', dieuKien: { quyen: ['DON.DUYET'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang',
        tuKhoa: ['ngay off', 'nghi tuan', 'xoay ca'], moTa: 'Khai báo ngày nghỉ tuần cho nhân viên xoay ca.',
      },
      {
        ma: 'don-tu.bao-cao-ot', ten: 'Báo cáo OT', icon: ChartColumn, routeName: 'don-tu.bao-cao-ot', duongDan: '/don-tu/bao-cao-ot',
        dieuKien: { quyen: ['DON.XEM'], phamViToiThieu: 'BO_PHAN' }, trangThai: 'san-sang',
        tuKhoa: ['bao cao tang ca', 'gio ot', 'tran ot'], moTa: 'Giờ tăng ca đã duyệt theo nhân viên, so với trần tháng / năm.',
      },
      {
        ma: 'don-tu.ky', ten: 'Chốt kỳ & tổng hợp', icon: CalendarCheck, routeName: 'don-tu.ky', duongDan: '/don-tu/ky',
        dieuKien: { quyen: ['DON.XEM'], phamViToiThieu: 'TOAN_KHACH_SAN' }, trangThai: 'san-sang',
        tuKhoa: ['chot ky', 'tong hop thang', 'nghi bu'], moTa: 'Chốt kỳ đơn từ hằng tháng và tổng hợp nghỉ, tăng ca cho bảng công.',
      },
      {
        ma: 'don-tu.cau-hinh', ten: 'Cấu hình nghỉ phép', icon: SlidersHorizontal, routeName: 'don-tu.cau-hinh',
        duongDan: '/don-tu/cau-hinh', dieuKien: { quyen: ['PHEP.QUAN_LY'] }, trangThai: 'san-sang',
        tuKhoa: ['loai nghi', 'ngay le', 'dinh muc phep'], moTa: 'Loại nghỉ, ngày lễ, định mức phép năm theo chức danh.',
      },
    ],
  },
  {
    ma: 'luong',
    ten: 'Lương & phúc lợi',
    viTri: 'tren',
    muc: [
      {
        ma: 'luong.bang-luong', ten: 'Bảng lương', icon: Banknote, routeName: 'luong.bang-luong', duongDan: '/luong/bang-luong',
        dieuKien: { quyen: ['BANG_LUONG.XEM'] }, trangThai: 'san-sang', loiTat: true,
        tuKhoa: ['bang luong', 'bien dong luong', 'service charge', 'he so hieu qua'],
        moTa: 'Kỳ lương tháng: biến động, quỹ service charge, hệ số lương hiệu quả.',
      },
      {
        ma: 'luong.cau-hinh', ten: 'Cấu hình lương', icon: SlidersHorizontal, routeName: 'luong.cau-hinh', duongDan: '/luong/cau-hinh',
        dieuKien: { quyen: ['CAU_HINH.SUA_LUONG', 'BANG_LUONG.XEM'] }, trangThai: 'san-sang',
        tuKhoa: ['khoan luong', 'bieu thue', 'tham so luong', 'giam tru gia canh', 'service charge'],
        moTa: 'Khoản lương, biểu thuế TNCN, tham số BH / thuế / SVC theo ngày hiệu lực.',
      },
      sapCo({ ma: 'bao-hiem', ten: 'Bảo hiểm xã hội', icon: ShieldCheck, routeName: 'bao-hiem', duongDan: '/bao-hiem',
        dieuKien: { quyen: ['BAO_HIEM.XEM'], phamViToiThieu: 'TOAN_KHACH_SAN' }, moc: 'M7', tuKhoa: ['bhxh', 'bhyt'], moTa: 'Tăng/giảm lao động, mức đóng BHXH.' }),
      sapCo({ ma: 'thue', ten: 'Thuế TNCN', icon: Receipt, routeName: 'thue', duongDan: '/thue',
        dieuKien: { quyen: ['THUE.XEM'], phamViToiThieu: 'TOAN_KHACH_SAN' }, moc: 'M7', moTa: 'Khấu trừ, quyết toán thuế thu nhập cá nhân.' }),
      sapCo({ ma: 'ke-khai', ten: 'Hồ sơ kê khai', icon: FolderArchive, routeName: 'ke-khai', duongDan: '/ke-khai',
        dieuKien: { quyen: ['BAO_HIEM.QUAN_LY', 'THUE.QUAN_LY'] }, moc: 'M7', moTa: 'Lập và theo dõi hồ sơ kê khai BHXH, thuế.' }),
    ],
  },
  {
    ma: 'he-thong',
    ten: 'Hệ thống',
    viTri: 'chan',
    muc: [
      {
        ma: 'he-thong.tai-khoan', ten: 'Tài khoản người dùng', icon: UserCog, routeName: 'he-thong.tai-khoan', duongDan: '/he-thong/tai-khoan',
        dieuKien: { quyen: ['TAI_KHOAN.XEM'] }, trangThai: 'san-sang', tuKhoa: ['nhat ky dang nhap', 'mat khau'],
        moTa: 'Tạo, khóa tài khoản, đặt lại mật khẩu, gán vai trò.',
      },
      {
        ma: 'he-thong.vai-tro', ten: 'Vai trò & phân quyền', icon: KeyRound, routeName: 'he-thong.vai-tro', duongDan: '/he-thong/vai-tro',
        dieuKien: { quyen: ['VAI_TRO.QUAN_LY'] }, trangThai: 'san-sang', tuKhoa: ['quyen'], moTa: 'Ma trận quyền theo vai trò và phạm vi dữ liệu.',
      },
      {
        ma: 'he-thong.danh-muc', ten: 'Danh mục dùng chung', icon: ListTree, routeName: 'he-thong.danh-muc', duongDan: '/he-thong/danh-muc',
        dieuKien: { quyen: ['DANH_MUC.QUAN_LY'] }, trangThai: 'san-sang', tuKhoa: ['tinh thanh', 'dan toc', 'ngan hang'],
        moTa: 'Dân tộc, tôn giáo, ngân hàng, nơi cấp, tỉnh thành…',
      },
      sapCo({ ma: 'he-thong.cau-hinh', ten: 'Cấu hình tham số', icon: SlidersHorizontal, routeName: 'he-thong.cau-hinh', duongDan: '/he-thong/cau-hinh',
        dieuKien: { quyen: ['CAU_HINH.XEM'] }, moc: 'M6', tuKhoa: ['tham so'], moTa: 'Tỷ lệ BHXH, giảm trừ gia cảnh, giờ công chuẩn theo ngày hiệu lực.' }),
      {
        ma: 'he-thong.thong-tin', ten: 'Thông tin hệ thống', icon: Info, routeName: 'he-thong.thong-tin', duongDan: '/he-thong/thong-tin',
        dieuKien: { nhom: ['QUAN_TRI'] }, trangThai: 'san-sang', tuKhoa: ['phien ban'],
      },
    ],
  },
]

const AN_MUC_SAP_CO = import.meta.env.VITE_AN_MUC_SAP_CO === 'true'

export const TAT_CA_MUC: readonly MucMenu[] = MENU.flatMap((nhom) => nhom.muc)

/** Tra mục menu theo tên route (route guard đọc `dieuKien` ở đây, không khai báo lại). */
export function timMucTheoRoute(routeName: string): MucMenu | undefined {
  return TAT_CA_MUC.find((muc) => muc.routeName === routeName)
}

/** Menu sau khi lọc theo quyền; nhóm rỗng bị bỏ. */
export function layMenuHienThi(nguoiDung: NguoiDungPhanQuyen | null): NhomMenu[] {
  return MENU.map((nhom) => ({
    ...nhom,
    muc: nhom.muc.filter((muc) => (!AN_MUC_SAP_CO || muc.trangThai === 'san-sang') && thoaMan(muc.dieuKien, nguoiDung)),
  })).filter((nhom) => nhom.muc.length > 0)
}

/** Tìm không dấu theo tên + từ khóa – kết quả phẳng. */
export function timMucMenu(menu: readonly NhomMenu[], tuKhoa: string): MucMenu[] {
  const q = chuanHoaTimKiem(tuKhoa)
  if (!q) return []
  return menu
    .flatMap((nhom) => nhom.muc)
    .filter((muc) => [muc.ten, ...(muc.tuKhoa ?? [])].some((s) => chuanHoaTimKiem(s).includes(q)))
}

/** Route con của AppLayout cho mọi mục "Sắp có" – trỏ chung `SapCoView`. */
export function taoRouteSapCo(): RouteRecordRaw[] {
  return TAT_CA_MUC.filter((muc) => muc.trangThai === 'sap-co').map((muc) => ({
    path: muc.duongDan.replace(/^\//, ''),
    name: muc.routeName,
    component: () => import('@/views/SapCoView.vue'),
    props: { maMuc: muc.ma },
    meta: { tieuDe: muc.ten, dieuKien: muc.dieuKien },
  }))
}
