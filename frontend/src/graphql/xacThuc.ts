import { graphql } from '@/graphql/generated'

/** Thông tin người dùng dùng chung cho `toi` và kết quả đăng nhập. */
export const ThongTinNguoiDungFragment = graphql(`
  fragment ThongTinNguoiDungFields on ThongTinNguoiDung {
    id
    tenDangNhap
    hoTen
    vaiTro
    vaiTroHienThi
    nhomGiaoDien
    batBuocDoiMatKhau
    nhanVienId
    tenBoPhan
    quyen {
      ma
      phamVi
    }
  }
`)

export const KetQuaDangNhapFragment = graphql(`
  fragment KetQuaDangNhapFields on KetQuaDangNhap {
    accessToken
    accessTokenHetHanLuc
    refreshToken
    refreshTokenHetHanLuc
    nguoiDung {
      ...ThongTinNguoiDungFields
    }
  }
`)

export const DangNhapMutation = graphql(`
  mutation DangNhap($input: DangNhapInput!) {
    dangNhap(input: $input) {
      ketQua {
        ...KetQuaDangNhapFields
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

export const LamMoiTokenMutation = graphql(`
  mutation LamMoiToken($input: LamMoiTokenInput!) {
    lamMoiToken(input: $input) {
      ketQua {
        ...KetQuaDangNhapFields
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

/** Đổi mật khẩu của chính mình – thành công trả cặp token mới (các phiên khác bị thu hồi). */
export const DoiMatKhauMutation = graphql(`
  mutation DoiMatKhau($input: DoiMatKhauInput!) {
    doiMatKhau(input: $input) {
      ketQua {
        ...KetQuaDangNhapFields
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

export const DangXuatMutation = graphql(`
  mutation DangXuat($input: DangXuatInput!) {
    dangXuat(input: $input) {
      ketQua
    }
  }
`)

export const ToiQuery = graphql(`
  query Toi {
    toi {
      ...ThongTinNguoiDungFields
    }
  }
`)
