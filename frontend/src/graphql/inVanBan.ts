import { graphql } from '@/graphql/generated'

/** Mẫu văn bản, in trình ký, xác nhận đã ký, kích hoạt – đợt 3C (module-3/04, analyze/*-3c). */

export const MauVanBanFields = graphql(`
  fragment MauVanBanFields on MauVanBan {
    id
    ten
    loaiVanBan
    loaiHopDong
    laMacDinh
    dangHoatDong
    phienBanHienTai
    ghiChu
    soLanDaIn
    ngayTao
    rowVersion
  }
`)

export const LichSuInFields = graphql(`
  fragment LichSuInFields on LichSuInVanBan {
    id
    lanIn
    maTraCuu
    dinhDang
    tenFile
    conHieuLuc
    daXacNhanKy
    tenMau
    phienBanMau
    tenNguoiKy
    chucVuNguoiKy
    ngayTao
    nguoiIn
    duongDanTai
  }
`)

export const DanhSachMauVanBanQuery = graphql(`
  query DanhSachMauVanBan($loaiVanBan: LoaiVanBan, $dangHoatDong: Boolean) {
    danhSachMauVanBan(loaiVanBan: $loaiVanBan, dangHoatDong: $dangHoatDong) {
      ...MauVanBanFields
    }
  }
`)

export const ChiTietMauVanBanQuery = graphql(`
  query ChiTietMauVanBan($id: Int!) {
    chiTietMauVanBan(id: $id) {
      mauVanBan {
        ...MauVanBanFields
      }
      phienBan {
        id
        phienBan
        tenFile
        kichThuoc
        ngayTao
        nguoiTao
        truongHopLe
        truongKhongNhanDien
        ghiChuThayDoi
        duongDanTai
      }
    }
  }
`)

export const TruongTronMauVanBanQuery = graphql(`
  query TruongTronMauVanBan($loaiVanBan: LoaiVanBan!) {
    truongTronMauVanBan(loaiVanBan: $loaiVanBan) {
      ma
      nhom
      kieu
      batBuoc
      vongLap
      dinhDangHoTro
    }
  }
`)

export const ThongTinInQuery = graphql(`
  query ThongTinIn($hopDongId: Int!, $mauVanBanId: Int, $nguoiKyDaiDienId: Int) {
    thongTinIn(hopDongId: $hopDongId, mauVanBanId: $mauVanBanId, nguoiKyDaiDienId: $nguoiKyDaiDienId) {
      hopDong {
        id
        soHopDong
        loai
        trangThai
        ngayKy
        nhanVien {
          id
          hoTen
          maNhanVien
        }
        lichSuIn {
          ...LichSuInFields
        }
      }
      dsMau {
        ...MauVanBanFields
      }
      mauMacDinhId
      nguoiKyMacDinhId
      truongThieu
      coXuatPdf
      canhBao
    }
  }
`)

export const LichSuInHopDongQuery = graphql(`
  query LichSuInHopDong($id: Int!) {
    chiTietHopDong(id: $id) {
      id
      lichSuIn {
        ...LichSuInFields
      }
    }
  }
`)

export const TaiLenMauVanBanMutation = graphql(`
  mutation TaiLenMauVanBan($input: TaiLenMauVanBanInput!) {
    taiLenMauVanBan(input: $input) {
      ketQua {
        mauVanBan {
          ...MauVanBanFields
        }
        phienBan
        truongKhongNhanDien
        canhBao
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
          chiTiet
        }
      }
    }
  }
`)

export const TaiLenPhienBanMauVanBanMutation = graphql(`
  mutation TaiLenPhienBanMauVanBan($input: TaiLenPhienBanMauVanBanInput!) {
    taiLenPhienBanMauVanBan(input: $input) {
      ketQua {
        mauVanBan {
          ...MauVanBanFields
        }
        phienBan
        truongKhongNhanDien
        canhBao
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
          chiTiet
        }
      }
    }
  }
`)

export const DatMauVanBanMacDinhMutation = graphql(`
  mutation DatMauVanBanMacDinh($input: DatMauVanBanMacDinhInput!) {
    datMauVanBanMacDinh(input: $input) {
      ketQua {
        ...MauVanBanFields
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

export const DoiTrangThaiMauVanBanMutation = graphql(`
  mutation DoiTrangThaiMauVanBan($input: DoiTrangThaiMauVanBanInput!) {
    doiTrangThaiMauVanBan(input: $input) {
      ketQua {
        ...MauVanBanFields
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

export const XoaMauVanBanMutation = graphql(`
  mutation XoaMauVanBan($input: XoaMauVanBanInput!) {
    xoaMauVanBan(input: $input) {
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

export const InTrinhKyHopDongMutation = graphql(`
  mutation InTrinhKyHopDong($input: InTrinhKyHopDongInput!) {
    inTrinhKyHopDong(input: $input) {
      ketQua {
        lichSuIn {
          ...LichSuInFields
        }
        duongDanTai
        tenFile
        canhBao
      }
      loi {
        ... on LoiNghiepVu {
          ma
          message
          chiTiet
        }
      }
    }
  }
`)

export const XacNhanDaKyHopDongMutation = graphql(`
  mutation XacNhanDaKyHopDong($input: XacNhanDaKyHopDongInput!) {
    xacNhanDaKyHopDong(input: $input) {
      ketQua {
        hopDong {
          ...HopDongChiTietFields
        }
        daKichHoat
        canhBao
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

export const KichHoatHopDongMutation = graphql(`
  mutation KichHoatHopDong($input: KichHoatHopDongInput!) {
    kichHoatHopDong(input: $input) {
      ketQua {
        ...HopDongChiTietFields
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
