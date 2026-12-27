import { graphql } from '@/graphql/generated'

/** Lịch làm việc & đổi ca – đợt 5B (module-5/04 §2.2, §4). */

export const ViPhamFields = graphql(`
  fragment ViPhamFields on ViPhamRangBuoc {
    ma
    muc
    maThongBao
    nhanVienId
    ngay
    caId
    chiTiet
  }
`)

export const OLichFields = graphql(`
  fragment OLichFields on OLich {
    id
    ngay
    caId
    maCa
    mauCa
    gioCa
    trangThai
    nguon
    kipId
    daThayDoiSauCongBo
    nghiCoDon
    laNgayLe
    rowVersion
    viPham { ...ViPhamFields }
  }
`)

export const LuoiLichQuery = graphql(`
  query LuoiLich($boPhanId: Int!, $tuNgay: LocalDate!, $denNgay: LocalDate!, $kipId: Int, $timKiem: String) {
    lichLamViecBoPhan(boPhanId: $boPhanId, tuNgay: $tuNgay, denNgay: $denNgay, kipId: $kipId, timKiem: $timKiem) {
      soChan
      soCanhBao
      soNhap
      coTheSua
      kyDaChot
      ngayLe { ngay ten }
      dinhBien { ngay caId soNguoi toiThieu }
      viPhamNgay { ...ViPhamFields }
      hang { nhanVienId maNhanVien hoTen kipId maKip laDieuDong nhomLaoDong o { ...OLichFields } }
    }
  }
`)

export const XemTruocSinhLichQuery = graphql(`
  query XemTruocSinhLich($input: SinhLichInput!) {
    xemTruocSinhLich(input: $input) { soThem soCapNhat soBoQua soChan soCanhBao }
  }
`)

export const LichCuaToiQuery = graphql(`
  query LichCuaToi($tuNgay: LocalDate!, $denNgay: LocalDate!) {
    lichCuaToi(tuNgay: $tuNgay, denNgay: $denNgay) { ...OLichFields }
  }
`)

/** D-M5-16: NV khối hành chính (BO) không đổi / nhường ca ⇒ ẩn thao tác ở Lịch của tôi. */
export const NhomLaoDongCuaToiQuery = graphql(`
  query NhomLaoDongCuaToi {
    hoSoCuaToi { id nhomLaoDong }
  }
`)

export const SinhLichTheoMauMutation = graphql(`
  mutation SinhLichTheoMau($input: SinhLichTheoMauInput!) {
    sinhLichTheoMau(input: $input) {
      ketQua { soThem soCapNhat soBoQua soChan soCanhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const SinhLichHanhChinhMutation = graphql(`
  mutation SinhLichHanhChinh($input: SinhLichHanhChinhInput!) {
    sinhLichHanhChinh(input: $input) {
      ketQua
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const PhanCaNhanVienMutation = graphql(`
  mutation PhanCaNhanVien($input: PhanCaNhanVienInput!) {
    phanCaNhanVien(input: $input) {
      ketQua { nhanVienId ngay thanhCong loi viPham { ...ViPhamFields } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

export const CongBoLichMutation = graphql(`
  mutation CongBoLich($input: CongBoLichInput!) {
    congBoLich(input: $input) {
      ketQua { soDong canhBao }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)

// ── Đổi ca ──

export const DonDoiCaFields = graphql(`
  fragment DonDoiCaFields on DonDoiCa {
    id
    trangThai
    ngayGui
    lyDo
    rowVersion
    laNhuongCa
    choNguoiNhan
    nguoiNhanXuLy
    thoiDiemNguoiNhanDongY
    nhanVien { id maNhanVien hoTen }
    nhanVienNhan { id maNhanVien hoTen }
    lichA { id ngay caId maCa mauHienThi }
    lichB { id ngay caId maCa mauHienThi }
    thaoTac { duyet tuChoi huy }
  }
`)

export const DoiCaChoToiDongYQuery = graphql(`
  query DoiCaChoToiDongY {
    doiCaChoToiDongY { ...DonDoiCaFields }
  }
`)

export const DoiCaChoDuyetQuery = graphql(`
  query DoiCaChoDuyet($boPhanId: Int) {
    donChoDuyet(loaiDon: [DOI_CA], boPhanId: $boPhanId, first: 50) {
      totalCount
      nodes { ... on DonDoiCa { ...DonDoiCaFields } }
    }
  }
`)

export const DoiCaCuaToiQuery = graphql(`
  query DoiCaCuaToi {
    donCuaToi(loaiDon: [DOI_CA], first: 50) {
      nodes { ... on DonDoiCa { ...DonDoiCaFields } }
    }
  }
`)


export const DeNghiDoiCaMutation = graphql(`
  mutation DeNghiDoiCa($input: DeNghiDoiCaInput!) {
    deNghiDoiCa(input: $input) { ketQua { ...DonDoiCaFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const DongYDoiCaMutation = graphql(`
  mutation DongYDoiCa($input: DongYDoiCaInput!) {
    dongYDoiCa(input: $input) { ketQua { ...DonDoiCaFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const TuChoiNhanCaMutation = graphql(`
  mutation TuChoiNhanCa($input: TuChoiNhanCaInput!) {
    tuChoiNhanCa(input: $input) { ketQua { ...DonDoiCaFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const DuyetDoiCaMutation = graphql(`
  mutation DuyetDoiCa($input: DuyetDoiCaInput!) {
    duyetDoiCa(input: $input) { ketQua { ...DonDoiCaFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const TuChoiDoiCaMutation = graphql(`
  mutation TuChoiDoiCa($input: TuChoiDoiCaInput!) {
    tuChoiDoiCa(input: $input) { ketQua { ...DonDoiCaFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const HuyDoiCaMutation = graphql(`
  mutation HuyDoiCa($input: HuyDoiCaInput!) {
    huyDoiCa(input: $input) { ketQua { ...DonDoiCaFields } loi { ... on LoiNghiepVu { ma message chiTiet } } }
  }
`)

export const UngVienDoiCaQuery = graphql(`
  query UngVienDoiCa($lichLamViecId: Int!) {
    ungVienDoiCa(lichLamViecId: $lichLamViecId) {
      nhanVienId
      maNhanVien
      hoTen
      coCaLamNgayDo
      lich { id ngay caId maCa mauHienThi }
    }
  }
`)

/** Phân ca tự động – đợt 5F.2 (M5-AN-06). */
export const XemTruocPhanCaTuDongQuery = graphql(`
  query XemTruocPhanCaTuDong($boPhanId: Int!, $tuNgay: LocalDate!, $denNgay: LocalDate!, $dungKipLamNen: Boolean!, $ghiDeNhapTuDong: Boolean!) {
    xemTruocPhanCaTuDong(boPhanId: $boPhanId, tuNgay: $tuNgay, denNgay: $denNgay, dungKipLamNen: $dungKipLamNen, ghiDeNhapTuDong: $ghiDeNhapTuDong) {
      o { nhanVienId ngay caId laThayDoi }
      tyLeLapDinhBien
      oThieu { ngay caId can co }
      canhBao { ...ViPhamFields }
      congBang { nhanVienId soCaDem soNgayCuoiTuan tongGio }
      soOGhi
      soOBoQua
    }
  }
`)

export const PhanCaTuDongMutation = graphql(`
  mutation PhanCaTuDong($input: PhanCaTuDongInput!) {
    phanCaTuDong(input: $input) {
      ketQua { soOGhi soOBoQua tyLeLapDinhBien oThieu { ngay caId can co } }
      loi { ... on LoiNghiepVu { ma message chiTiet } }
    }
  }
`)
