import { graphql } from '@/graphql/generated'

/** Chấm công & giải trình – đợt 5C (module-5/04 §2.3, §5). */

export const NgayCongFields = graphql(`
  fragment NgayCongFields on NgayCong {
    id
    nhanVienId
    maNhanVien
    hoTen
    ngay
    caId
    maCa
    mauCa
    gioCa
    gioVaoThucTe
    gioRaThucTe
    phutDiMuon
    phutVeSom
    gioLamThucTe
    gioDem
    gioOTPhatSinh
    gioOTCongNhan
    soCong
    soCongNghi
    trangThai
    laNhapTay
    lyDoDieuChinh
    canhBao
    giaiTrinh { id trangThai gioVaoDeNghi gioRaDeNghi lyDo }
    thaoTac { giaiTrinh nhapTay lapPhieuOTLe }
    thoiDiemTinh
  }
`)

export const LichSuImportFields = graphql(`
  fragment LichSuImportFields on LichSuImport {
    id
    tenFile
    thoiDiem
    nguoiTao
    soDongHopLe
    soDongLoi
    loi { dong cot ma }
  }
`)

export const DonGiaiTrinhFields = graphql(`
  fragment DonGiaiTrinhFields on DonGiaiTrinhChamCong {
    id
    loaiDon
    trangThai
    ngayGui
    lyDo
    rowVersion
    ngayCongId
    ngay
    gioVaoDeNghi
    gioRaDeNghi
    nhanVien { id maNhanVien hoTen }
    thaoTac { duyet tuChoi huy }
    ngayCong { id maCa gioCa gioVaoThucTe gioRaThucTe trangThai }
  }
`)

export const BangChamCongNgayQuery = graphql(`
  query BangChamCongNgay($ngay: LocalDate!, $boPhanId: Int, $trangThai: [TrangThaiNgayCong!], $timKiem: String) {
    bangChamCongNgay(ngay: $ngay, boPhanId: $boPhanId, trangThai: $trangThai, timKiem: $timKiem) {
      soDangTrongCa
      tongTheoTrangThai { trangThai soLuong }
      coMatNgayNghi { nhanVienId maNhanVien hoTen vaoDauTien raCuoiCung }
      dong { ...NgayCongFields }
    }
  }
`)

export const ChiTietNgayCongQuery = graphql(`
  query ChiTietNgayCong($id: Int!) {
    chiTietNgayCong(id: $id) {
      ...NgayCongFields
      log { id thoiDiem nguon ngayGhiNhan lyDo nguoiTao }
    }
  }
`)

export const CongCuaToiQuery = graphql(`
  query CongCuaToi($nam: Int!, $thang: Int!) {
    congCuaToi(nam: $nam, thang: $thang) {
      nam
      thang
      tong { soCong soCongNghi tongPhutDiMuon tongPhutVeSom soNgayThieuCham soNgayVang gioOTCongNhan gioOTPhatSinh }
      ngay { ...NgayCongFields }
    }
  }
`)

export const TepMauImportChamCongQuery = graphql(`
  query TepMauImportChamCong {
    tepMauImportChamCong { tenFile duongDanTai }
  }
`)

export const LichSuImportQuery = graphql(`
  query LichSuImportChamCong($tuNgay: LocalDate!, $denNgay: LocalDate!) {
    danhSachLichSuImport(tuNgay: $tuNgay, denNgay: $denNgay) { ...LichSuImportFields }
  }
`)

export const GoiYGioOTQuery = graphql(`
  query GoiYGioOT($phieuOTId: Int!) {
    goiYGioOT(phieuOTId: $phieuOTId) { vaoThucTe raThucTe gioBatDauGoiY gioKetThucGoiY }
  }
`)

export const GiaiTrinhChoDuyetQuery = graphql(`
  query GiaiTrinhChoDuyet($boPhanId: Int) {
    donChoDuyet(loaiDon: [GIAI_TRINH_CHAM_CONG], boPhanId: $boPhanId, first: 50) {
      totalCount
      nodes { ... on DonGiaiTrinhChamCong { ...DonGiaiTrinhFields } }
    }
  }
`)

export const GiaiTrinhCuaToiQuery = graphql(`
  query GiaiTrinhCuaToi {
    donCuaToi(loaiDon: [GIAI_TRINH_CHAM_CONG], first: 50) {
      nodes { ... on DonGiaiTrinhChamCong { ...DonGiaiTrinhFields } }
    }
  }
`)

export const ImportLogChamCongMutation = graphql(`
  mutation ImportLogChamCong($input: ImportLogChamCongInput!) {
    importLogChamCong(input: $input) { ketQua { ...LichSuImportFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const NhapChamCongThuCongMutation = graphql(`
  mutation NhapChamCongThuCong($input: NhapChamCongThuCongInput!) {
    nhapChamCongThuCong(input: $input) { ketQua { ...NgayCongFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const TinhLaiNgayCongMutation = graphql(`
  mutation TinhLaiNgayCong($input: TinhLaiNgayCongInput!) {
    tinhLaiNgayCong(input: $input) { ketQua { soNgayCong soNgayBoQua } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const GuiGiaiTrinhMutation = graphql(`
  mutation GuiGiaiTrinhChamCong($input: GuiGiaiTrinhChamCongInput!) {
    guiGiaiTrinhChamCong(input: $input) { ketQua { ...DonGiaiTrinhFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const DuyetGiaiTrinhMutation = graphql(`
  mutation DuyetGiaiTrinh($input: DuyetGiaiTrinhInput!) {
    duyetGiaiTrinh(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const TuChoiGiaiTrinhMutation = graphql(`
  mutation TuChoiGiaiTrinh($input: TuChoiGiaiTrinhInput!) {
    tuChoiGiaiTrinh(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const HuyGiaiTrinhMutation = graphql(`
  mutation HuyGiaiTrinh($input: HuyGiaiTrinhInput!) {
    huyGiaiTrinh(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)
