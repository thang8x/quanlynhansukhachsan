import { graphql } from '@/graphql/generated'

/** Danh mục dùng chung & tỉnh thành – module-2/04 §3. */

export const DanhMucFields = graphql(`
  fragment DanhMucFields on DanhMuc {
    id
    loaiDanhMucId
    ma
    ten
    tenVietTat
    thuTu
    dangHoatDong
    moTa
    rowVersion
  }
`)

export const TinhThanhFields = graphql(`
  fragment TinhThanhFields on TinhThanh {
    id
    ma
    ten
    loaiDonVi
    conHieuLuc
    ngayHetHieuLuc
    thuTu
    rowVersion
    sapNhapVao {
      id
      ten
    }
  }
`)

export const DanhSachLoaiDanhMucQuery = graphql(`
  query DanhSachLoaiDanhMuc {
    danhSachLoaiDanhMuc {
      id
      ma
      ten
      choPhepThem
      soMuc
    }
  }
`)

export const DanhMucTheoLoaiQuery = graphql(`
  query DanhMucTheoLoai($maLoai: String!, $chiDangHoatDong: Boolean! = true) {
    danhMucTheoLoai(maLoai: $maLoai, chiDangHoatDong: $chiDangHoatDong) {
      ...DanhMucFields
    }
  }
`)

export const DanhSachTinhThanhQuery = graphql(`
  query DanhSachTinhThanh($baoGomDaSapNhap: Boolean! = false) {
    danhSachTinhThanh(baoGomDaSapNhap: $baoGomDaSapNhap) {
      ...TinhThanhFields
    }
  }
`)

export const TaoDanhMucMutation = graphql(`
  mutation TaoDanhMuc($input: TaoDanhMucInput!) {
    taoDanhMuc(input: $input) {
      ketQua {
        ...DanhMucFields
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

export const CapNhatDanhMucMutation = graphql(`
  mutation CapNhatDanhMuc($input: CapNhatDanhMucInput!) {
    capNhatDanhMuc(input: $input) {
      ketQua {
        ...DanhMucFields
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

export const NgungDanhMucMutation = graphql(`
  mutation NgungDanhMuc($input: NgungDanhMucInput!) {
    ngungDanhMuc(input: $input) {
      ketQua {
        ...DanhMucFields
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

export const CapNhatTinhThanhMutation = graphql(`
  mutation CapNhatTinhThanh($input: CapNhatTinhThanhInput!) {
    capNhatTinhThanh(input: $input) {
      ketQua {
        ...TinhThanhFields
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
