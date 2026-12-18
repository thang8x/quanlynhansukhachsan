import { graphql } from '@/graphql/generated'

/** Tổ chức: bộ phận, chức danh, cấp bậc, chức vụ – module-2/04 §4. */

export const BoPhanFields = graphql(`
  fragment BoPhanFields on BoPhan {
    id
    ma
    ten
    boPhanChaId
    vanHanh24x7
    nhomLaoDongMacDinh
    huongServiceCharge
    dangHoatDong
    soNhanVienDangLam
    rowVersion
    truongBoPhan {
      id
      maNhanVien
      hoTen
    }
  }
`)

export const ChucDanhFields = graphql(`
  fragment ChucDanhFields on ChucDanh {
    id
    ma
    ten
    boPhanId
    trinhDoYeuCau
    soNgayThuViecToiDa
    dangHoatDong
    rowVersion
    boPhan {
      id
      ma
      ten
    }
  }
`)

export const CapBacFields = graphql(`
  fragment CapBacFields on CapBac {
    id
    ma
    ten
    bac
    luongToiThieu
    luongToiDa
    heSoDiemSVC
    daCauHinhKhung
    rowVersion
  }
`)

export const CayBoPhanQuery = graphql(`
  query CayBoPhan($chiDangHoatDong: Boolean! = true) {
    cayBoPhan(chiDangHoatDong: $chiDangHoatDong) {
      ...BoPhanFields
    }
  }
`)

export const DanhSachChucDanhQuery = graphql(`
  query DanhSachChucDanh($boPhanId: Int, $chiDangHoatDong: Boolean! = true) {
    danhSachChucDanh(boPhanId: $boPhanId, chiDangHoatDong: $chiDangHoatDong) {
      ...ChucDanhFields
    }
  }
`)

export const DanhSachCapBacQuery = graphql(`
  query DanhSachCapBac {
    danhSachCapBac {
      ...CapBacFields
    }
  }
`)

export const DanhSachChucVuQuery = graphql(`
  query DanhSachChucVu {
    danhSachChucVu {
      id
      ma
      ten
      capQuanLy
      mucPhuCapMacDinh
      dangHoatDong
    }
  }
`)


export const TaoBoPhanMutation = graphql(`
  mutation TaoBoPhan($input: TaoBoPhanInput!) {
    taoBoPhan(input: $input) {
      ketQua {
        ...BoPhanFields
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

export const CapNhatBoPhanMutation = graphql(`
  mutation CapNhatBoPhan($input: CapNhatBoPhanInput!) {
    capNhatBoPhan(input: $input) {
      ketQua {
        ...BoPhanFields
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

export const NgungBoPhanMutation = graphql(`
  mutation NgungBoPhan($input: NgungBoPhanInput!) {
    ngungBoPhan(input: $input) {
      ketQua {
        ...BoPhanFields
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

export const TaoChucDanhMutation = graphql(`
  mutation TaoChucDanh($input: TaoChucDanhInput!) {
    taoChucDanh(input: $input) {
      ketQua {
        ...ChucDanhFields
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

export const CapNhatChucDanhMutation = graphql(`
  mutation CapNhatChucDanh($input: CapNhatChucDanhInput!) {
    capNhatChucDanh(input: $input) {
      ketQua {
        ...ChucDanhFields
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

export const NgungChucDanhMutation = graphql(`
  mutation NgungChucDanh($input: NgungChucDanhInput!) {
    ngungChucDanh(input: $input) {
      ketQua {
        ...ChucDanhFields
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

export const TaoCapBacMutation = graphql(`
  mutation TaoCapBac($input: TaoCapBacInput!) {
    taoCapBac(input: $input) {
      ketQua {
        ...CapBacFields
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

export const CapNhatCapBacMutation = graphql(`
  mutation CapNhatCapBac($input: CapNhatCapBacInput!) {
    capNhatCapBac(input: $input) {
      ketQua {
        ...CapBacFields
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
