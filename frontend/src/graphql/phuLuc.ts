import { graphql } from '@/graphql/generated'

/**
 * Phụ lục HĐ, lương áp dụng, chấm dứt HĐ – đợt 3D (module-3/04 §1–§4, analyze/phu-luc-hop-dong, analyze/luong-ap-dung).
 * Lương / phụ cấp null hoặc rỗng khi `anLuong` (BR-44).
 */

export const PhuLucFields = graphql(`
  fragment PhuLucFields on PhuLucHopDong {
    id
    soPhuLuc
    soThuTu
    trangThai
    nguonTao
    ngayKy
    ngayHieuLuc
    anLuong
    luongCoBanMoi
    luongHieuQuaMoi
    luongDongBaoHiemMoi
    quyetDinhId
    noiDung
    lyDoTraLai
    rowVersion
  }
`)

export const PhuCapApDungFields = graphql(`
  fragment PhuCapApDungFields on PhuCapApDung {
    loaiPhuCapId
    tenLoaiPhuCap
    soTien
    tyLe
    donViTinh
    coSoTinh
    cachTinh
    tinhBaoHiem
    tuNgay
  }
`)

export const LuongApDungFields = graphql(`
  fragment LuongApDungFields on LuongApDung {
    ngay
    luongCoBan
    luongHieuQua
    luongThoaThuan
    luongDongBaoHiem
    hinhThucTraLuong
    phuCap {
      ...PhuCapApDungFields
    }
    phuLucNguon {
      id
      soPhuLuc
    }
  }
`)

export const PhuLucChiTietFields = graphql(`
  fragment PhuLucChiTietFields on PhuLucHopDong {
    ...PhuLucFields
    ngayDuyet
    nguoiDuyet
    lyDoHuy
    ngayXacNhanKy
    hanhDongDuocPhep
    phuCapDeXuat {
      loaiPhuCapId
      tenLoaiPhuCap
      soTienMoi
      tyLeMoi
      donViTinh
      coSoTinh
    }
    apDungTruoc {
      ...LuongApDungFields
    }
    hopDong {
      id
      soHopDong
      loai
      trangThai
      ngayHieuLuc
      ngayHetHan
      nhanVien {
        id
        maNhanVien
        hoTen
        tenBoPhan
      }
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

export const PhuLucCuaHopDongQuery = graphql(`
  query PhuLucCuaHopDong($id: Int!) {
    chiTietHopDong(id: $id) {
      id
      phuLuc {
        ...PhuLucFields
      }
    }
  }
`)

export const ChiTietPhuLucQuery = graphql(`
  query ChiTietPhuLuc($id: Int!) {
    chiTietPhuLuc(id: $id) {
      ...PhuLucChiTietFields
    }
  }
`)

export const LichSuInPhuLucQuery = graphql(`
  query LichSuInPhuLuc($id: Int!) {
    chiTietPhuLuc(id: $id) {
      id
      lichSuIn {
        ...LichSuInFields
      }
    }
  }
`)

export const LuongApDungTheoNgayQuery = graphql(`
  query LuongApDungTheoNgay($nhanVienId: Int!, $ngay: LocalDate!) {
    luongApDungTheoNgay(nhanVienId: $nhanVienId, ngay: $ngay) {
      ...LuongApDungFields
    }
  }
`)

export const LuongApDungTheoKhoangQuery = graphql(`
  query LuongApDungTheoKhoang($nhanVienId: Int!, $tuNgay: LocalDate!, $denNgay: LocalDate!) {
    luongApDungTheoKhoang(nhanVienId: $nhanVienId, tuNgay: $tuNgay, denNgay: $denNgay) {
      tuNgay
      denNgay
      luong {
        ...LuongApDungFields
      }
    }
  }
`)

export const ThongTinInPhuLucQuery = graphql(`
  query ThongTinInPhuLuc($phuLucId: Int!, $mauVanBanId: Int, $nguoiKyDaiDienId: Int) {
    thongTinInPhuLuc(phuLucId: $phuLucId, mauVanBanId: $mauVanBanId, nguoiKyDaiDienId: $nguoiKyDaiDienId) {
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

export const TaoPhuLucHopDongMutation = graphql(`
  mutation TaoPhuLucHopDong($input: TaoPhuLucHopDongInput!) {
    taoPhuLucHopDong(input: $input) {
      ketQua {
        canhBao
        phuLuc {
          ...PhuLucChiTietFields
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

export const CapNhatPhuLucHopDongMutation = graphql(`
  mutation CapNhatPhuLucHopDong($input: CapNhatPhuLucHopDongInput!) {
    capNhatPhuLucHopDong(input: $input) {
      ketQua {
        canhBao
        phuLuc {
          ...PhuLucChiTietFields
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

export const XoaPhuLucHopDongMutation = graphql(`
  mutation XoaPhuLucHopDong($input: XoaPhuLucHopDongInput!) {
    xoaPhuLucHopDong(input: $input) {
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

export const TrinhDuyetPhuLucMutation = graphql(`
  mutation TrinhDuyetPhuLuc($input: TrinhDuyetPhuLucInput!) {
    trinhDuyetPhuLuc(input: $input) {
      ketQua {
        ...PhuLucChiTietFields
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

export const DuyetPhuLucMutation = graphql(`
  mutation DuyetPhuLuc($input: DuyetPhuLucInput!) {
    duyetPhuLuc(input: $input) {
      ketQua {
        ...PhuLucChiTietFields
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

export const TraLaiPhuLucMutation = graphql(`
  mutation TraLaiPhuLuc($input: TraLaiPhuLucInput!) {
    traLaiPhuLuc(input: $input) {
      ketQua {
        ...PhuLucChiTietFields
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

export const ThuHoiPhuLucMutation = graphql(`
  mutation ThuHoiPhuLuc($input: ThuHoiPhuLucInput!) {
    thuHoiPhuLuc(input: $input) {
      ketQua {
        ...PhuLucChiTietFields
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

export const HuyPhuLucMutation = graphql(`
  mutation HuyPhuLuc($input: HuyPhuLucInput!) {
    huyPhuLuc(input: $input) {
      ketQua {
        ...PhuLucChiTietFields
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

export const XacNhanDaKyPhuLucMutation = graphql(`
  mutation XacNhanDaKyPhuLuc($input: XacNhanDaKyPhuLucInput!) {
    xacNhanDaKyPhuLuc(input: $input) {
      ketQua {
        daKichHoat
        canhBao
        phuLuc {
          ...PhuLucChiTietFields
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

export const KichHoatPhuLucMutation = graphql(`
  mutation KichHoatPhuLuc($input: KichHoatPhuLucInput!) {
    kichHoatPhuLuc(input: $input) {
      ketQua {
        ...PhuLucChiTietFields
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

export const InTrinhKyPhuLucMutation = graphql(`
  mutation InTrinhKyPhuLuc($input: InTrinhKyPhuLucInput!) {
    inTrinhKyPhuLuc(input: $input) {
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

export const ChamDutHopDongMutation = graphql(`
  mutation ChamDutHopDong($input: ChamDutHopDongInput!) {
    chamDutHopDong(input: $input) {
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
