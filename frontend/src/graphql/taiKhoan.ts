import { graphql } from '@/graphql/generated'

/** Tài khoản & nhật ký đăng nhập – module-2/04 §8 (đợt 2C). Vai trò & ma trận quyền: `vaiTro.ts`. */

export const TaiKhoanFields = graphql(`
  fragment TaiKhoanFields on TaiKhoan {
    id
    tenDangNhap
    hoTen
    email
    nhanVienId
    dangHoatDong
    dangBiKhoaDenLuc
    batBuocDoiMatKhau
    lanDangNhapCuoi
    ngayTao
    ghiChu
    rowVersion
    vaiTro {
      id
      ma
      tenHienThi
    }
    nhanVien {
      id
      maNhanVien
      hoTen
      tenBoPhan
    }
  }
`)

export const DanhSachTaiKhoanQuery = graphql(`
  query DanhSachTaiKhoan($timKiem: String, $vaiTroId: Int, $dangHoatDong: Boolean, $first: Int, $after: String) {
    danhSachTaiKhoan(timKiem: $timKiem, vaiTroId: $vaiTroId, dangHoatDong: $dangHoatDong, first: $first, after: $after) {
      totalCount
      pageInfo {
        hasNextPage
        endCursor
      }
      nodes {
        ...TaiKhoanFields
      }
    }
  }
`)

export const NhatKyDangNhapQuery = graphql(`
  query NhatKyDangNhap(
    $nguoiDungId: Int
    $tuNgay: LocalDate
    $denNgay: LocalDate
    $thanhCong: Boolean
    $first: Int
    $after: String
  ) {
    nhatKyDangNhap(
      nguoiDungId: $nguoiDungId
      tuNgay: $tuNgay
      denNgay: $denNgay
      thanhCong: $thanhCong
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
        tenDangNhap
        thoiDiem
        thanhCong
        lyDoThatBai
        diaChiIP
        userAgent
      }
    }
  }
`)

/** Ô chọn nhân viên để liên kết tài khoản (BR-17: chỉ NV đang làm). */
export const TimNhanVienLienKetQuery = graphql(`
  query TimNhanVienLienKet($timKiem: String) {
    danhSachNhanVien(
      timKiem: $timKiem
      first: 20
      where: { trangThai: { in: [THU_VIEC, CHINH_THUC, TAM_NGHI] } }
    ) {
      nodes {
        id
        maNhanVien
        hoTen
        boPhan {
          ten
        }
      }
    }
  }
`)

export const TaoTaiKhoanMutation = graphql(`
  mutation TaoTaiKhoan($input: TaoTaiKhoanInput!) {
    taoTaiKhoan(input: $input) {
      ketQua {
        matKhauTam
        taiKhoan {
          ...TaiKhoanFields
        }
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const CapNhatTaiKhoanMutation = graphql(`
  mutation CapNhatTaiKhoan($input: CapNhatTaiKhoanInput!) {
    capNhatTaiKhoan(input: $input) {
      ketQua {
        ...TaiKhoanFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const GanVaiTroMutation = graphql(`
  mutation GanVaiTro($input: GanVaiTroInput!) {
    ganVaiTro(input: $input) {
      ketQua {
        ...TaiKhoanFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const KhoaTaiKhoanMutation = graphql(`
  mutation KhoaTaiKhoan($input: KhoaTaiKhoanInput!) {
    khoaTaiKhoan(input: $input) {
      ketQua {
        ...TaiKhoanFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const MoKhoaTaiKhoanMutation = graphql(`
  mutation MoKhoaTaiKhoan($input: MoKhoaTaiKhoanInput!) {
    moKhoaTaiKhoan(input: $input) {
      ketQua {
        ...TaiKhoanFields
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const DatLaiMatKhauMutation = graphql(`
  mutation DatLaiMatKhau($input: DatLaiMatKhauInput!) {
    datLaiMatKhau(input: $input) {
      ketQua {
        matKhauTam
        taiKhoan {
          ...TaiKhoanFields
        }
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)
