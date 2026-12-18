import { graphql } from '@/graphql/generated'

/** Vai trò & ma trận quyền – module-2/04 §8 (đợt 2C). */

export const VaiTroFields = graphql(`
  fragment VaiTroFields on VaiTroChiTiet {
    id
    ma
    tenHienThi
    moTa
    laHeThong
    nhomGiaoDien
    soTaiKhoan
    rowVersion
  }
`)

export const QuyenCuaVaiTroFields = graphql(`
  fragment QuyenCuaVaiTroFields on QuyenCuaVaiTro {
    duocCap
    phamVi
    khoaKhongGo
    quyen {
      id
      ma
      ten
      phanHe
      coPhamVi
    }
  }
`)

export const DanhSachVaiTroQuery = graphql(`
  query DanhSachVaiTro {
    danhSachVaiTro {
      ...VaiTroFields
    }
  }
`)

export const MaTranQuyenQuery = graphql(`
  query MaTranQuyen($vaiTroId: Int!) {
    maTranQuyen(vaiTroId: $vaiTroId) {
      ...QuyenCuaVaiTroFields
    }
  }
`)

export const TaoVaiTroMutation = graphql(`
  mutation TaoVaiTro($input: TaoVaiTroInput!) {
    taoVaiTro(input: $input) {
      ketQua {
        ...VaiTroFields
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

export const CapNhatVaiTroMutation = graphql(`
  mutation CapNhatVaiTro($input: CapNhatVaiTroInput!) {
    capNhatVaiTro(input: $input) {
      ketQua {
        ...VaiTroFields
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

export const XoaVaiTroMutation = graphql(`
  mutation XoaVaiTro($input: XoaVaiTroInput!) {
    xoaVaiTro(input: $input) {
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

export const CapNhatQuyenVaiTroMutation = graphql(`
  mutation CapNhatQuyenVaiTro($input: CapNhatQuyenVaiTroInput!) {
    capNhatQuyenVaiTro(input: $input) {
      ketQua {
        ...QuyenCuaVaiTroFields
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
