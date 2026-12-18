import { graphql } from '@/graphql/generated'

/** Hồ sơ nhân viên – ghi (module-2/04 §5). Mọi mutation trả payload `{ ketQua, loi }` – mở bằng `moPayload`. */

export const TaoNhanVienMutation = graphql(`
  mutation TaoNhanVien($input: TaoNhanVienInput!) {
    taoNhanVien(input: $input) {
      ketQua {
        ...NhanVienChiTietFields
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

export const CapNhatNhanVienMutation = graphql(`
  mutation CapNhatNhanVien($input: CapNhatNhanVienInput!) {
    capNhatNhanVien(input: $input) {
      ketQua {
        ...NhanVienChiTietFields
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

export const CapNhatHoSoCuaToiMutation = graphql(`
  mutation CapNhatHoSoCuaToi($input: CapNhatHoSoCuaToiInput!) {
    capNhatHoSoCuaToi(input: $input) {
      ketQua {
        ...NhanVienChiTietFields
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

export const TaiLenAnhDaiDienMutation = graphql(`
  mutation TaiLenAnhDaiDien($input: TaiLenAnhDaiDienInput!) {
    taiLenAnhDaiDien(input: $input) {
      ketQua {
        id anhDaiDienUrl rowVersion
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

export const ThemNguoiPhuThuocMutation = graphql(`
  mutation ThemNguoiPhuThuoc($input: ThemNguoiPhuThuocInput!) {
    themNguoiPhuThuoc(input: $input) {
      ketQua {
        ...NguoiPhuThuocFields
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

export const CapNhatNguoiPhuThuocMutation = graphql(`
  mutation CapNhatNguoiPhuThuoc($input: CapNhatNguoiPhuThuocInput!) {
    capNhatNguoiPhuThuoc(input: $input) {
      ketQua {
        ...NguoiPhuThuocFields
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

export const KetThucGiamTruNguoiPhuThuocMutation = graphql(`
  mutation KetThucGiamTruNguoiPhuThuoc($input: KetThucGiamTruNguoiPhuThuocInput!) {
    ketThucGiamTruNguoiPhuThuoc(input: $input) {
      ketQua {
        ...NguoiPhuThuocFields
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

export const XoaNguoiPhuThuocMutation = graphql(`
  mutation XoaNguoiPhuThuoc($input: XoaNguoiPhuThuocInput!) {
    xoaNguoiPhuThuoc(input: $input) {
      ketQua
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const ThemChungChiMutation = graphql(`
  mutation ThemChungChi($input: ThemChungChiInput!) {
    themChungChi(input: $input) {
      ketQua {
        ...ChungChiFields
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

export const CapNhatChungChiMutation = graphql(`
  mutation CapNhatChungChi($input: CapNhatChungChiInput!) {
    capNhatChungChi(input: $input) {
      ketQua {
        ...ChungChiFields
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

export const XoaChungChiMutation = graphql(`
  mutation XoaChungChi($input: XoaChungChiInput!) {
    xoaChungChi(input: $input) {
      ketQua
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)

export const TaiLenTaiLieuNhanVienMutation = graphql(`
  mutation TaiLenTaiLieuNhanVien($input: TaiLenTaiLieuNhanVienInput!) {
    taiLenTaiLieuNhanVien(input: $input) {
      ketQua {
        ...TaiLieuFields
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

export const XoaTaiLieuNhanVienMutation = graphql(`
  mutation XoaTaiLieuNhanVien($input: XoaTaiLieuNhanVienInput!) {
    xoaTaiLieuNhanVien(input: $input) {
      ketQua
      loi {
        ... on LoiNghiepVu {
          ma
          message
        }
      }
    }
  }
`)
