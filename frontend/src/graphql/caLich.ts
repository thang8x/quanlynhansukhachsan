import { graphql } from '@/graphql/generated'

/** Danh mục ca, mẫu xoay vòng, kíp, định biên – đợt 5A (module-5/04 §2.1, §3). */

export const CaFields = graphql(`
  fragment CaFields on Ca {
    id
    ma
    ten
    boPhanId
    tenBoPhan
    laCaNghi
    laCaHanhChinh
    soCongQuyDoi
    phutNghiGiuaCa
    nghiGiuaCaTinhCong
    dungSaiDiMuonPhut
    dungSaiVeSomPhut
    mauHienThi
    dangHoatDong
    doanGio { thuTu gioBatDau gioKetThuc quaNuaDem }
    gioChuan
    gioDemChuan
    daSuDung
    rowVersion
  }
`)

export const MauXoayVongFields = graphql(`
  fragment MauXoayVongFields on MauXoayVong {
    id
    ma
    ten
    boPhanId
    tenBoPhan
    soNgayChuKy
    moTa
    chiTiet { ngayThu ca { id ma ten laCaNghi mauHienThi } }
    soKipDung
    rowVersion
  }
`)

export const KipFields = graphql(`
  fragment KipFields on Kip {
    id
    ma
    ten
    boPhanId
    tenBoPhan
    mauXoayVongId
    maMau
    tenMau
    soNgayChuKy
    ngayBatDauChuKy
    nhanVien { id maNhanVien hoTen }
    rowVersion
  }
`)

export const DanhSachCaQuery = graphql(`
  query DanhSachCa($boPhanId: Int, $baoGomNgung: Boolean!) {
    danhSachCa(boPhanId: $boPhanId, baoGomNgung: $baoGomNgung) { ...CaFields }
  }
`)

export const DanhSachMauXoayVongQuery = graphql(`
  query DanhSachMauXoayVong($boPhanId: Int) {
    danhSachMauXoayVong(boPhanId: $boPhanId) { ...MauXoayVongFields }
  }
`)

export const DanhSachKipQuery = graphql(`
  query DanhSachKip($boPhanId: Int) {
    danhSachKip(boPhanId: $boPhanId) { ...KipFields }
  }
`)

export const DanhSachDinhBienQuery = graphql(`
  query DanhSachDinhBien($boPhanId: Int!, $muaKinhDoanhId: Int) {
    danhSachDinhBien(boPhanId: $boPhanId, muaKinhDoanhId: $muaKinhDoanhId) { id loaiNgay soNguoiToiThieu ca { id ma ten laCaNghi mauHienThi } }
  }
`)

/** NV xoay ca đang làm của một bộ phận – nguồn chọn thành viên kíp. */
export const NhanVienXoayCaQuery = graphql(`
  query NhanVienXoayCa($boPhanId: Int!) {
    danhSachNhanVien(
      boPhanId: $boPhanId, gomBoPhanCon: false, first: 200,
      where: { nhomLaoDong: { eq: XOAY_CA }, trangThai: { neq: DA_NGHI_VIEC } }
    ) {
      nodes { id maNhanVien hoTen }
    }
  }
`)

export const TaoCaMutation = graphql(`
  mutation TaoCa($input: TaoCaInput!) {
    taoCa(input: $input) {
      ketQua { canhBao ca { ...CaFields } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const CapNhatCaMutation = graphql(`
  mutation CapNhatCa($input: CapNhatCaInput!) {
    capNhatCa(input: $input) {
      ketQua { canhBao ca { ...CaFields } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const NgungCaMutation = graphql(`
  mutation NgungCa($input: NgungCaInput!) {
    ngungCa(input: $input) {
      ketQua { canhBao ca { ...CaFields } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const TaoMauXoayVongMutation = graphql(`
  mutation TaoMauXoayVong($input: TaoMauXoayVongInput!) {
    taoMauXoayVong(input: $input) {
      ketQua { canhBao mau { ...MauXoayVongFields } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const CapNhatMauXoayVongMutation = graphql(`
  mutation CapNhatMauXoayVong($input: CapNhatMauXoayVongInput!) {
    capNhatMauXoayVong(input: $input) {
      ketQua { canhBao mau { ...MauXoayVongFields } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const TaoKipMutation = graphql(`
  mutation TaoKip($input: TaoKipInput!) {
    taoKip(input: $input) {
      ketQua { ...KipFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const CapNhatKipMutation = graphql(`
  mutation CapNhatKip($input: CapNhatKipInput!) {
    capNhatKip(input: $input) {
      ketQua { ...KipFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const GanKipNhanVienMutation = graphql(`
  mutation GanKipNhanVien($input: GanKipNhanVienInput!) {
    ganKipNhanVien(input: $input) {
      ketQua { ...KipFields }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const LuuDinhBienMutation = graphql(`
  mutation LuuDinhBien($input: LuuDinhBienInput!) {
    luuDinhBien(input: $input) {
      ketQua { id loaiNgay soNguoiToiThieu ca { id ma ten laCaNghi mauHienThi } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)
