import { graphql } from '@/graphql/generated'

/** Cấu hình nền tảng hợp đồng – đợt 3A (module-3/04 §2, §5). */

export const LoaiPhuCapFields = graphql(`
  fragment LoaiPhuCapFields on LoaiPhuCap {
    id
    ma
    ten
    chiuThue
    tinhBaoHiem
    cachTinh
    donViTinh
    coSoTinh
    mucMienThue
    dangHoatDong
    rowVersion
  }
`)

export const NguoiKyDaiDienFields = graphql(`
  fragment NguoiKyDaiDienFields on NguoiKyDaiDien {
    id
    hoTen
    chucVu
    laDaiDienPhapLuat
    soGiayUyQuyen
    ngayUyQuyen
    hieuLucTu
    hieuLucDen
    laMacDinh
    dangHoatDong
    rowVersion
    nhanVien {
      id
      maNhanVien
      hoTen
    }
  }
`)

export const ThongTinDonViFields = graphql(`
  fragment ThongTinDonViFields on ThongTinDonVi {
    tenPhapNhan
    tenVietTat
    maSoThue
    diaChi
    dienThoai
    email
    soTaiKhoan
    nganHang
    vung
    diaDiemLamViecMacDinh
    thoiGioLamViecBo
    thoiGioLamViecXoayCa
    rowVersion
  }
`)

export const LuongToiThieuVungFields = graphql(`
  fragment LuongToiThieuVungFields on LuongToiThieuVung {
    id
    vung
    mucThang
    mucGio
    ngayHieuLuc
    canCu
    rowVersion
  }
`)

export const DanhSachLoaiPhuCapQuery = graphql(`
  query DanhSachLoaiPhuCap($dangHoatDong: Boolean) {
    danhSachLoaiPhuCap(dangHoatDong: $dangHoatDong) {
      ...LoaiPhuCapFields
    }
  }
`)

export const DanhSachNguoiKyDaiDienQuery = graphql(`
  query DanhSachNguoiKyDaiDien($conHieuLucNgay: LocalDate) {
    danhSachNguoiKyDaiDien(conHieuLucNgay: $conHieuLucNgay) {
      ...NguoiKyDaiDienFields
    }
  }
`)

export const ThongTinDonViQuery = graphql(`
  query ThongTinDonVi {
    thongTinDonVi {
      ...ThongTinDonViFields
    }
  }
`)

export const DanhSachLuongToiThieuVungQuery = graphql(`
  query DanhSachLuongToiThieuVung {
    danhSachLuongToiThieuVung {
      ...LuongToiThieuVungFields
    }
  }
`)

export const TaoLoaiPhuCapMutation = graphql(`
  mutation TaoLoaiPhuCap($input: TaoLoaiPhuCapInput!) {
    taoLoaiPhuCap(input: $input) {
      ketQua { ...LoaiPhuCapFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatLoaiPhuCapMutation = graphql(`
  mutation CapNhatLoaiPhuCap($input: CapNhatLoaiPhuCapInput!) {
    capNhatLoaiPhuCap(input: $input) {
      ketQua { ...LoaiPhuCapFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const DoiTrangThaiLoaiPhuCapMutation = graphql(`
  mutation DoiTrangThaiLoaiPhuCap($input: DoiTrangThaiLoaiPhuCapInput!) {
    doiTrangThaiLoaiPhuCap(input: $input) {
      ketQua { ...LoaiPhuCapFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const TaoNguoiKyDaiDienMutation = graphql(`
  mutation TaoNguoiKyDaiDien($input: TaoNguoiKyDaiDienInput!) {
    taoNguoiKyDaiDien(input: $input) {
      ketQua { ...NguoiKyDaiDienFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatNguoiKyDaiDienMutation = graphql(`
  mutation CapNhatNguoiKyDaiDien($input: CapNhatNguoiKyDaiDienInput!) {
    capNhatNguoiKyDaiDien(input: $input) {
      ketQua { ...NguoiKyDaiDienFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const DatNguoiKyMacDinhMutation = graphql(`
  mutation DatNguoiKyMacDinh($input: DatNguoiKyMacDinhInput!) {
    datNguoiKyMacDinh(input: $input) {
      ketQua { ...NguoiKyDaiDienFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const DoiTrangThaiNguoiKyMutation = graphql(`
  mutation DoiTrangThaiNguoiKy($input: DoiTrangThaiNguoiKyInput!) {
    doiTrangThaiNguoiKy(input: $input) {
      ketQua { ...NguoiKyDaiDienFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatThongTinDonViMutation = graphql(`
  mutation CapNhatThongTinDonVi($input: CapNhatThongTinDonViInput!) {
    capNhatThongTinDonVi(input: $input) {
      ketQua { ...ThongTinDonViFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const ThemLuongToiThieuVungMutation = graphql(`
  mutation ThemLuongToiThieuVung($input: ThemLuongToiThieuVungInput!) {
    themLuongToiThieuVung(input: $input) {
      ketQua { ...LuongToiThieuVungFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const CapNhatLuongToiThieuVungMutation = graphql(`
  mutation CapNhatLuongToiThieuVung($input: CapNhatLuongToiThieuVungInput!) {
    capNhatLuongToiThieuVung(input: $input) {
      ketQua { ...LuongToiThieuVungFields }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)
