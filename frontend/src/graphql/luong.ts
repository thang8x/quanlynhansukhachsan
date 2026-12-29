import { graphql } from '@/graphql/generated'

/** Lương – đợt 6A: cấu hình lương, kỳ lương, biến động, quỹ SVC, hệ số hiệu quả (module-6/04 §2–§3). */

export const KhoanLuongFields = graphql(`
  fragment KhoanLuongFields on KhoanLuong {
    id ma ten loai chiuThue tinhBaoHiem thuTuHienThi laHeThong nhapTay dangHoatDong daSuDung rowVersion
  }
`)

export const PhienBanBieuThueFields = graphql(`
  fragment PhienBanBieuThueFields on PhienBanBieuThue {
    ngayHieuLuc daSuDung bac { bac thuNhapTu thuNhapDen thueSuat }
  }
`)

export const ThamSoLuongFields = graphql(`
  fragment ThamSoLuongFields on ThamSoLuong {
    ma ten kieu giaTriToiThieu giaTriToiDa luaChon giaTriHienHanh ngayHieuLuc
    lichSu { id giaTri ngayHieuLuc daSuDung }
  }
`)

export const KyLuongLuongFields = graphql(`
  fragment KyLuongLuongFields on KyLuongLuongTomTat {
    id nam thang tuNgay denNgay trangThai quyServiceCharge hinhThucChiSVC choPhepNhapLieu rowVersion
    bangLuong { id trangThai canTinhLai tongThucLinh soNhanVien }
  }
`)

export const BienDongLuongFields = graphql(`
  fragment BienDongLuongFields on BienDongLuong {
    id nhanVienId maNhanVien hoTen tenBoPhan khoanLuongId maKhoan tenKhoan loaiKhoan soTien kyGocId kyGoc
    nguon ghiChu nguoiTao thoiDiemTao rowVersion
  }
`)

export const DanhSachKhoanLuongQuery = graphql(`
  query DanhSachKhoanLuong($baoGomNgung: Boolean) {
    danhSachKhoanLuong(baoGomNgung: $baoGomNgung) { ...KhoanLuongFields }
  }
`)

export const BieuThueTNCNQuery = graphql(`
  query BieuThueTNCN { bieuThueTNCN { ...PhienBanBieuThueFields } }
`)

export const ThamSoLuongQuery = graphql(`
  query ThamSoLuong { thamSoLuong { ...ThamSoLuongFields } }
`)

export const DanhSachKyLuongQuery = graphql(`
  query DanhSachKyLuong($nam: Int, $trangThai: TrangThaiKyLuong) {
    danhSachKyLuong(nam: $nam, trangThai: $trangThai) { ...KyLuongLuongFields }
  }
`)

export const ChiTietKyLuongQuery = graphql(`
  query ChiTietKyLuong($id: Int!) { chiTietKyLuong(id: $id) { ...KyLuongLuongFields } }
`)

export const BienDongLuongQuery = graphql(`
  query BienDongLuong($kyLuongId: Int!, $boPhanId: Int, $khoanLuongId: Int, $nguon: NguonBienDong, $timKiem: String,
    $first: Int, $after: String) {
    bienDongLuong(kyLuongId: $kyLuongId, boPhanId: $boPhanId, khoanLuongId: $khoanLuongId, nguon: $nguon, timKiem: $timKiem,
      first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { ...BienDongLuongFields }
    }
  }
`)

export const TongBienDongTheoKhoanQuery = graphql(`
  query TongBienDongTheoKhoan($kyLuongId: Int!) {
    tongBienDongTheoKhoan(kyLuongId: $kyLuongId) { khoanLuongId maKhoan tenKhoan loaiKhoan soDong tongTien }
  }
`)

export const HeSoHieuQuaThangQuery = graphql(`
  query HeSoHieuQuaThang($kyLuongId: Int!, $boPhanId: Int) {
    heSoHieuQuaThang(kyLuongId: $kyLuongId, boPhanId: $boPhanId) {
      nhanVienId maNhanVien hoTen tenBoPhan luongHieuQua heSo laMacDinh ghiChu
    }
  }
`)

export const TepMauBienDongLuongQuery = graphql(`
  query TepMauBienDongLuong { tepMauBienDongLuong { duongDanTai tenFile } }
`)

export const TaoKhoanLuongMutation = graphql(`
  mutation TaoKhoanLuong($input: TaoKhoanLuongInput!) {
    taoKhoanLuong(input: $input) { ketQua { ...KhoanLuongFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const CapNhatKhoanLuongMutation = graphql(`
  mutation CapNhatKhoanLuong($input: CapNhatKhoanLuongInput!) {
    capNhatKhoanLuong(input: $input) { ketQua { ...KhoanLuongFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const CapNhatBieuThueMutation = graphql(`
  mutation CapNhatBieuThue($input: CapNhatBieuThueInput!) {
    capNhatBieuThue(input: $input) { ketQua { ...PhienBanBieuThueFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const CapNhatThamSoLuongMutation = graphql(`
  mutation CapNhatThamSoLuong($input: CapNhatThamSoLuongInput!) {
    capNhatThamSoLuong(input: $input) { ketQua { ...ThamSoLuongFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const NhapBienDongLuongMutation = graphql(`
  mutation NhapBienDongLuong($input: NhapBienDongLuongInput!) {
    nhapBienDongLuong(input: $input) { ketQua { ...BienDongLuongFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const XoaBienDongLuongMutation = graphql(`
  mutation XoaBienDongLuong($input: XoaBienDongLuongInput!) {
    xoaBienDongLuong(input: $input) { ketQua loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const ImportBienDongLuongMutation = graphql(`
  mutation ImportBienDongLuong($input: ImportBienDongLuongInput!) {
    importBienDongLuong(input: $input) {
      ketQua { soDong soDongHopLe daGhi loi { dong cot ma } canhBao { dong cot ma } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const CapNhatQuyServiceChargeMutation = graphql(`
  mutation CapNhatQuyServiceCharge($input: CapNhatQuyServiceChargeInput!) {
    capNhatQuyServiceCharge(input: $input) { ketQua { ...KyLuongLuongFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const CapNhatHeSoHieuQuaMutation = graphql(`
  mutation CapNhatHeSoHieuQua($input: CapNhatHeSoHieuQuaInput!) {
    capNhatHeSoHieuQua(input: $input) { ketQua loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

