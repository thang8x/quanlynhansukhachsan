import { graphql } from '@/graphql/generated'

/** Hồ sơ ứng viên, phỏng vấn, đề nghị, tiếp nhận – module-2/04 §8, §14 (đợt 2E). */

export const HoSoTomTatFields = graphql(`
  fragment HoSoTomTatFields on HoSoTuyenDung {
    id
    maHoSo
    hoTen
    soDienThoai
    ngayNop
    trangThai
    daAnDanh
    phieuNhuCauTuyenDungId
    ngayKetThuc
    rowVersion
    chuyenSangDuoc
    nguonUngTuyen { id ten }
    lyDoKhongTuyen { id ten }
  }
`)

export const DanhSachHoSoQuery = graphql(`
  query DanhSachHoSo($phieuNhuCauId: Int, $trangThai: [TrangThaiHoSoTuyenDung!], $timKiem: String, $first: Int, $after: String) {
    danhSachHoSoTuyenDung(phieuNhuCauId: $phieuNhuCauId, trangThai: $trangThai, timKiem: $timKiem, first: $first, after: $after) {
      nodes { ...HoSoTomTatFields }
      pageInfo { hasNextPage endCursor }
      totalCount
    }
  }
`)

export const PhongVanFields = graphql(`
  fragment PhongVanFields on PhongVanUngVien {
    id
    hoSoTuyenDungId
    vong
    thoiGian
    hinhThuc
    diaDiem
    trangThai
    ketQua
    diemTrungBinh
    nhanXet
    laCuaToi
    nguoiPhongVan { id maNhanVien hoTen }
    danhGia { tieuChiId diem ghiChu tieuChi { id ten } }
  }
`)

export const DeNghiFields = graphql(`
  fragment DeNghiFields on DeNghiTuyenDung {
    id
    hoSoTuyenDungId
    lanDeNghi
    boPhanId
    chucDanhId
    capBacId
    loaiHinhLamViec
    nhomLaoDong
    luongThuViec
    luongChinhThuc
    soNgayThuViec
    ngayVaoLamDuKien
    hanPhanHoi
    canDuyet
    lyDoCanDuyet
    trangThai
    ngayDuyet
    ngayPhanHoi
    ghiChu
    rowVersion
    hanhDongDuocPhep
    boPhan { id ten }
    chucDanh { id ten }
    capBac { id bac ten }
  }
`)

export const ChiTietHoSoQuery = graphql(`
  query ChiTietHoSo($id: Int!) {
    chiTietHoSoTuyenDung(id: $id) {
      ...HoSoTomTatFields
      hoSoGocId
      nguonUngTuyenId
      nguoiGioiThieu { id maNhanVien hoTen }
      luongMongMuon
      ngayCoTheDiLam
      ngayDongY
      gioiTinh
      ngaySinh
      noiSinhTinhThanhId
      noiSinhChiTiet
      queQuanTinhThanhId
      queQuanChiTiet
      quocTichId
      email
      diaChiLienHe
      trinhDoHocVanId
      chuyenNganh
      kinhNghiem
      ngoaiNgu
      lyDoKhongTuyenId
      ghiChuKetQua
      noiSinhTinhThanh { id ten }
      quocTich { id ten }
      trinhDoHocVan { id ten }
      nhanVien { id maNhanVien hoTen }
      nhanVienCu { id maNhanVien hoTen }
      phieuNhuCau { id soPhieu soLuong soDaTiepNhan rowVersion boPhanId chucDanhId boPhan { id ten } chucDanh { id ten } }
      thongTinNhanViec {
        soCCCD ngayCapCCCD noiCapCCCD danTocId tonGiaoId tinhTrangHonNhan diaChiThuongTru diaChiTamTru
        maSoThue maSoBHXH nganHangId chiNhanhNganHang soTaiKhoan chuTaiKhoan lienHeKhanCapTen lienHeKhanCapSdt
      }
      truongConThieuDeTiepNhan
      hanhDongDuocPhep
      chungChi { id loai ten soHieu noiCap ngayCap ngayHetHan }
      tep { id loai tenFile kichThuoc ngayTao duongDanTai }
      phongVan { ...PhongVanFields }
      deNghi { ...DeNghiFields }
      lichSu { id hanhDong trangThaiTruoc trangThaiSau nguoiThucHien thoiDiem yKien deNghiTuyenDungId }
    }
  }
`)

export const KiemTraTrungUngVienQuery = graphql(`
  query KiemTraTrungUngVien($soCCCD: String, $soDienThoai: String, $email: String, $boQuaHoSoId: Int) {
    kiemTraTrungUngVien(soCCCD: $soCCCD, soDienThoai: $soDienThoai, email: $email, boQuaHoSoId: $boQuaHoSoId) {
      chan
      maLoiChan
      laTaiTuyen
      nhanVienCu { id maNhanVien hoTen }
      nhanVienTrung { id maNhanVien hoTen }
      hoSoTrung { id maHoSo hoTen soPhieu trangThai ngayNop }
    }
  }
`)

export const LichPhongVanCuaToiQuery = graphql(`
  query LichPhongVanCuaToi($tuNgay: LocalDate, $denNgay: LocalDate) {
    lichPhongVanCuaToi(tuNgay: $tuNgay, denNgay: $denNgay) {
      ...PhongVanFields
      hoSo { id maHoSo hoTen phieuNhuCau { id soPhieu chucDanh { id ten } } }
    }
  }
`)

export const DeNghiChoDuyetQuery = graphql(`
  query DeNghiChoDuyet {
    deNghiTuyenDungChoDuyet { ...DeNghiFields hoSo { id maHoSo hoTen } }
  }
`)


export const TaoHoSoMutation = graphql(`
  mutation TaoHoSo($input: TaoHoSoTuyenDungInput!) {
    taoHoSoTuyenDung(input: $input) { ketQua { id maHoSo } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const CapNhatHoSoMutation = graphql(`
  mutation CapNhatHoSo($input: CapNhatHoSoTuyenDungInput!) {
    capNhatHoSoTuyenDung(input: $input) { ketQua { id rowVersion } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const ChuyenTrangThaiHoSoMutation = graphql(`
  mutation ChuyenTrangThaiHoSo($input: ChuyenTrangThaiHoSoTuyenDungInput!) {
    chuyenTrangThaiHoSoTuyenDung(input: $input) { ketQua { ...HoSoTomTatFields } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const SaoChepHoSoMutation = graphql(`
  mutation SaoChepHoSo($input: SaoChepHoSoTuyenDungInput!) {
    saoChepHoSoTuyenDung(input: $input) { ketQua { id maHoSo } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const TaiLenTepHoSoMutation = graphql(`
  mutation TaiLenTepHoSo($input: TaiLenTepHoSoTuyenDungInput!) {
    taiLenTepHoSoTuyenDung(input: $input) { ketQua { id } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const XoaTepHoSoMutation = graphql(`
  mutation XoaTepHoSo($input: XoaTepHoSoTuyenDungInput!) {
    xoaTepHoSoTuyenDung(input: $input) { ketQua loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const CapNhatThongTinNhanViecMutation = graphql(`
  mutation CapNhatThongTinNhanViec($input: CapNhatThongTinNhanViecInput!) {
    capNhatThongTinNhanViec(input: $input) { ketQua { id rowVersion } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const AnDanhHoSoMutation = graphql(`
  mutation AnDanhHoSo($input: AnDanhHoSoTuyenDungInput!) {
    anDanhHoSoTuyenDung(input: $input) { ketQua { id daAnDanh } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const DatLichPhongVanMutation = graphql(`
  mutation DatLichPhongVan($input: DatLichPhongVanInput!) {
    datLichPhongVan(input: $input) { ketQua { id } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const HuyLichPhongVanMutation = graphql(`
  mutation HuyLichPhongVan($input: HuyLichPhongVanInput!) {
    huyLichPhongVan(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const GhiKetQuaPhongVanMutation = graphql(`
  mutation GhiKetQuaPhongVan($input: GhiKetQuaPhongVanInput!) {
    ghiKetQuaPhongVan(input: $input) { ketQua { ...PhongVanFields } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const TaoDeNghiMutation = graphql(`
  mutation TaoDeNghi($input: TaoDeNghiTuyenDungInput!) {
    taoDeNghiTuyenDung(input: $input) { ketQua { id } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const CapNhatDeNghiMutation = graphql(`
  mutation CapNhatDeNghi($input: CapNhatDeNghiTuyenDungInput!) {
    capNhatDeNghiTuyenDung(input: $input) { ketQua { id } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const GuiDeNghiMutation = graphql(`
  mutation GuiDeNghi($input: GuiDeNghiTuyenDungInput!) {
    guiDeNghiTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const HuyDeNghiMutation = graphql(`
  mutation HuyDeNghi($input: HuyDeNghiTuyenDungInput!) {
    huyDeNghiTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const DuyetDeNghiMutation = graphql(`
  mutation DuyetDeNghi($input: DuyetDeNghiTuyenDungInput!) {
    duyetDeNghiTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const TraLaiDeNghiMutation = graphql(`
  mutation TraLaiDeNghi($input: TraLaiDeNghiTuyenDungInput!) {
    traLaiDeNghiTuyenDung(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const GhiNhanPhanHoiDeNghiMutation = graphql(`
  mutation GhiNhanPhanHoiDeNghi($input: GhiNhanPhanHoiDeNghiInput!) {
    ghiNhanPhanHoiDeNghi(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)

export const TiepNhanUngVienMutation = graphql(`
  mutation TiepNhanUngVien($input: TiepNhanUngVienInput!) {
    tiepNhanUngVien(input: $input) {
      ketQua {
        laTaiTuyen
        goiYTaoTaiKhoan
        taiKhoanCanMoLaiId
        quyetDinhTiepNhanId
        hopDongNhapId
        hopDongNhap { id soHopDong }
        nhanVien { id maNhanVien hoTen }
      }
      loi { ... on LoiNghiepVu { ma message } }
    }
  }
`)

export const HuyTiepNhanUngVienMutation = graphql(`
  mutation HuyTiepNhanUngVien($input: HuyTiepNhanUngVienInput!) {
    huyTiepNhanUngVien(input: $input) { ketQua { id trangThai } loi { ... on LoiNghiepVu { ma message } } }
  }
`)
