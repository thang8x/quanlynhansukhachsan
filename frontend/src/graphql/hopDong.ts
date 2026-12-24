import { graphql } from '@/graphql/generated'

/** Hợp đồng lao động – đợt 3B (module-3/04 §1–§3, analyze/*). Lương null + phụ cấp rỗng khi `anLuong` (BR-44). */

/** Hình dạng dùng cho danh sách, drawer tóm tắt, tab hồ sơ NV, HĐ của tôi. */
export const HopDongFields = graphql(`
  fragment HopDongFields on HopDong {
    id
    soHopDong
    loai
    trangThai
    nguonTao
    ngayKy
    ngayHieuLuc
    ngayHetHan
    nhomLaoDong
    hinhThucTraLuong
    anLuong
    luongCoBan
    luongHieuQua
    luongThoaThuan
    luongDongBaoHiem
    lyDoTraLai
    rowVersion
    nhanVien {
      id
      maNhanVien
      hoTen
      tenBoPhan
      tenChucDanh
    }
  }
`)

/** Chi tiết: thêm công việc, phụ cấp, chuỗi HĐ, duyệt, lịch sử, hành động. */
export const HopDongChiTietFields = graphql(`
  fragment HopDongChiTietFields on HopDong {
    ...HopDongFields
    ngayChamDut
    lyDoChamDutLoai
    lyDoChamDut
    quyetDinhChamDutId
    luongChinhThucDuKien
    luongCoBanChinhThuc
    luongHieuQuaChinhThuc
    tyLeLuongThuViec
    diaDiemLamViec
    thoiGioLamViec
    ghiChu
    lyDoHuy
    ngayDuyet
    nguoiDuyet
    soLanXacDinhThoiHanLienTiep
    hanhDongDuocPhep
    chucDanh {
      id
      ten
    }
    boPhan {
      id
      ten
    }
    phuCap {
      loaiPhuCapId
      tenLoaiPhuCap
      soTien
      tyLe
      donViTinh
      coSoTinh
      cachTinh
      tinhBaoHiem
    }
    hopDongTruoc {
      id
      soHopDong
    }
    lichSuXuLy {
      id
      hanhDong
      tuTrangThai
      denTrangThai
      nguoiThucHien
      thoiDiem
      yKien
    }
  }
`)

export const DanhSachHopDongQuery = graphql(`
  query DanhSachHopDong(
    $timKiem: String
    $trangThai: [TrangThaiHopDong!]
    $loai: [LoaiHopDong!]
    $boPhanId: Int
    $sapHetHanTrongNgay: Int
    $nhomLaoDong: NhomLaoDong
    $first: Int
    $after: String
  ) {
    danhSachHopDong(
      timKiem: $timKiem
      trangThai: $trangThai
      loai: $loai
      boPhanId: $boPhanId
      sapHetHanTrongNgay: $sapHetHanTrongNgay
      nhomLaoDong: $nhomLaoDong
      first: $first
      after: $after
    ) {
      totalCount
      pageInfo {
        hasNextPage
        endCursor
      }
      nodes {
        ...HopDongFields
      }
    }
    demHopDongTheoTrangThai(timKiem: $timKiem, loai: $loai, boPhanId: $boPhanId, nhomLaoDong: $nhomLaoDong) {
      sapHetHan
      theoTrangThai {
        trangThai
        soLuong
      }
    }
  }
`)

export const ChiTietHopDongQuery = graphql(`
  query ChiTietHopDong($id: Int!) {
    chiTietHopDong(id: $id) {
      ...HopDongChiTietFields
    }
  }
`)

export const HopDongCuaNhanVienQuery = graphql(`
  query HopDongCuaNhanVien($nhanVienId: Int!) {
    hopDongCuaNhanVien(nhanVienId: $nhanVienId) {
      ...HopDongFields
    }
  }
`)

export const HopDongCuaToiQuery = graphql(`
  query HopDongCuaToi {
    hopDongCuaToi {
      ...HopDongChiTietFields
    }
  }
`)

export const GoiYHopDongQuery = graphql(`
  query GoiYHopDong($nhanVienId: Int!, $hopDongTruocId: Int) {
    goiYHopDong(nhanVienId: $nhanVienId, hopDongTruocId: $hopDongTruocId) {
      loaiGoiY
      loaiBiKhoa
      lyDo
      soLanXacDinhThoiHanLienTiep
      ngayHieuLucGoiY
      ngayHetHanGoiY
      soNgayThuViecToiDa
      chucDanhId
      boPhanId
      luongToiThieuVung
      mucGioToiThieuVung
      luongCoBanGoiY
      luongHieuQuaGoiY
      luongDongBaoHiemGoiY
      phuCapGoiY {
        loaiPhuCapId
        soTien
        tyLe
      }
      nhomLaoDongGoiY
      thoiGioLamViecGoiY
      thoiGioLamViecBo
      thoiGioLamViecXoayCa
      tyLeLuongThuViecToiThieu
      hopDongHienHanh {
        id
        soHopDong
        loai
        ngayHetHan
      }
    }
  }
`)

export const KetQuaLuuHopDongFields = graphql(`
  fragment KetQuaLuuHopDongFields on KetQuaLuuHopDong {
    canhBao
    hopDong {
      ...HopDongChiTietFields
    }
  }
`)

export const TaoHopDongLaoDongMutation = graphql(`
  mutation TaoHopDongLaoDong($input: TaoHopDongLaoDongInput!) {
    taoHopDongLaoDong(input: $input) {
      ketQua {
        ...KetQuaLuuHopDongFields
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

export const CapNhatHopDongMutation = graphql(`
  mutation CapNhatHopDong($input: CapNhatHopDongInput!) {
    capNhatHopDong(input: $input) {
      ketQua {
        ...KetQuaLuuHopDongFields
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

export const XoaHopDongMutation = graphql(`
  mutation XoaHopDong($input: XoaHopDongInput!) {
    xoaHopDong(input: $input) {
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

/** 3E – xuất Excel danh sách HĐ theo bộ lọc đang áp (không có cột lương). */
export const XuatDanhSachHopDongQuery = graphql(`
  query XuatDanhSachHopDong(
    $timKiem: String
    $trangThai: [TrangThaiHopDong!]
    $loai: [LoaiHopDong!]
    $boPhanId: Int
    $sapHetHanTrongNgay: Int
    $nhomLaoDong: NhomLaoDong
  ) {
    xuatDanhSachHopDong(
      timKiem: $timKiem
      trangThai: $trangThai
      loai: $loai
      boPhanId: $boPhanId
      sapHetHanTrongNgay: $sapHetHanTrongNgay
      nhomLaoDong: $nhomLaoDong
    ) {
      duongDanTai
      tenFile
    }
  }
`)
