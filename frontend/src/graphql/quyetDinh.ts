import { graphql } from '@/graphql/generated'

/** Quyết định nhân sự & nhiệm kỳ chức vụ – module-2/04 §7, §13 (đợt 2D). */

export const QuyetDinhFields = graphql(`
  fragment QuyetDinhFields on QuyetDinh {
    id
    soQuyetDinh
    loai
    trangThai
    ngayKy
    ngayHieuLuc
    ngayHetHieuLuc
    nguoiKy
    chucVuNguoiKy
    noiDung
    nhanVienId
    boPhanMoiId
    chucDanhMoiId
    capBacMoiId
    nhomLaoDongMoi
    chucVuId
    boPhanChucVuId
    laKiemNhiem
    lyDoNghiViecId
    soTien
    lyDoHuy
    loiApDung
    thoiDiemApDung
    tenFileBanScan
    banScanUrl
    ngayTao
    nguoiTao
    rowVersion
    anLuong
    luongCoBanMoi
    luongHieuQuaMoi
    luongDongBaoHiemMoi
    phuCap {
      loaiPhuCapId
      tenLoaiPhuCap
      soTienMoi
      tyLeMoi
      donViTinh
      coSoTinh
    }
    phuLucHopDong {
      id
      soPhuLuc
      trangThai
    }
    hanhDongDuocPhep
    nhanVien {
      id
      maNhanVien
      hoTen
      tenBoPhan
    }
  }
`)

export const DanhSachQuyetDinhQuery = graphql(`
  query DanhSachQuyetDinh(
    $timKiem: String
    $loai: [LoaiQuyetDinh!]
    $trangThai: [TrangThaiQuyetDinh!]
    $nhanVienId: Int
    $tuNgay: LocalDate
    $denNgay: LocalDate
    $first: Int
    $after: String
  ) {
    danhSachQuyetDinh(
      timKiem: $timKiem
      loai: $loai
      trangThai: $trangThai
      nhanVienId: $nhanVienId
      tuNgay: $tuNgay
      denNgay: $denNgay
      first: $first
      after: $after
    ) {
      totalCount
      pageInfo {
        hasNextPage
        endCursor
      }
      nodes {
        id
        soQuyetDinh
        loai
        trangThai
        ngayHieuLuc
        nhanVien {
          id
          maNhanVien
          hoTen
          tenBoPhan
        }
      }
    }
    soLuongQuyetDinh(timKiem: $timKiem, loai: $loai, nhanVienId: $nhanVienId, tuNgay: $tuNgay, denNgay: $denNgay) {
      trangThai
      soLuong
    }
  }
`)

export const ChiTietQuyetDinhQuery = graphql(`
  query ChiTietQuyetDinh($id: Int!) {
    chiTietQuyetDinh(id: $id) {
      ...QuyetDinhFields
      boPhanMoi { id ten }
      boPhanChucVu { id ten }
      chucDanhMoi { id ten }
      capBacMoi { id ten }
      chucVu { id ten }
      lyDoNghiViec { id ten }
      giaTriCu { tenBoPhan tenChucDanh tenCapBac nhomLaoDong }
      goiYGanVaiTro { taiKhoanId tenDangNhap vaiTroId tenVaiTro vaiTroHienTaiIds }
    }
  }
`)

export const NhiemKyChucVuQuery = graphql(`
  query NhiemKyChucVu($nhanVienId: Int, $boPhanId: Int, $dangMo: Boolean) {
    nhiemKyChucVu(nhanVienId: $nhanVienId, boPhanId: $boPhanId, dangMo: $dangMo) {
      id
      chucVuId
      tenChucVu
      boPhanId
      tenBoPhan
      tuNgay
      denNgay
      laKiemNhiem
      dangMo
      quyetDinhBoNhiemId
      soQuyetDinhBoNhiem
      quyetDinhMienNhiemId
      soQuyetDinhMienNhiem
    }
  }
`)

export const TaoQuyetDinhMutation = graphql(`
  mutation TaoQuyetDinh($input: TaoQuyetDinhInput!) {
    taoQuyetDinh(input: $input) {
      ketQua { ...QuyetDinhFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatQuyetDinhMutation = graphql(`
  mutation CapNhatQuyetDinh($input: CapNhatQuyetDinhInput!) {
    capNhatQuyetDinh(input: $input) {
      ketQua { ...QuyetDinhFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const KyQuyetDinhMutation = graphql(`
  mutation KyQuyetDinh($input: KyQuyetDinhInput!) {
    kyQuyetDinh(input: $input) {
      ketQua { ...QuyetDinhFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const ApDungQuyetDinhMutation = graphql(`
  mutation ApDungQuyetDinh($input: ApDungQuyetDinhInput!) {
    apDungQuyetDinh(input: $input) {
      ketQua { ...QuyetDinhFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const HuyQuyetDinhMutation = graphql(`
  mutation HuyQuyetDinh($input: HuyQuyetDinhInput!) {
    huyQuyetDinh(input: $input) {
      ketQua { ...QuyetDinhFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const DieuChuyenNhanVienMutation = graphql(`
  mutation DieuChuyenNhanVien($input: DieuChuyenNhanVienInput!) {
    dieuChuyenNhanVien(input: $input) {
      ketQua { id soQuyetDinh trangThai }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const ChoNghiViecMutation = graphql(`
  mutation ChoNghiViec($input: ChoNghiViecInput!) {
    choNghiViec(input: $input) {
      ketQua { id soQuyetDinh trangThai }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const TaiLenBanScanQuyetDinhMutation = graphql(`
  mutation TaiLenBanScanQuyetDinh($input: TaiLenBanScanQuyetDinhInput!) {
    taiLenBanScanQuyetDinh(input: $input) {
      ketQua { ...QuyetDinhFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)
