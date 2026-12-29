/** Bảng lương của kỳ – đợt 6B (module-6/05 §3.2–3.3). */
export default {
  hanhDong: { tinh: 'Tính lương', tinhLai: 'Tính lại', xuat: 'Xuất Excel', dangTinh: 'Đang tính…', xacNhanTinhLai: 'Tính lại bảng lương' },
  the: {
    soNhanVien: 'Số nhân viên', tongThuNhap: 'Tổng thu nhập', baoHiem: 'BH người lao động', thue: 'Thuế TNCN',
    thucLinh: 'Thực lĩnh', svcChiRieng: 'Trong đó SVC chi riêng', tinhLuc: 'Tính lúc {thoiDiem}',
  },
  chuaTinh: {
    tieuDe: 'Chưa có bảng lương',
    moTa: 'Tính lương để tạo bảng Nháp từ bảng công đã chốt và đầu vào của kỳ.',
    moTaChiXem: 'Kế toán chưa tính lương kỳ này.',
  },
  chuaChotCong: { tieuDe: 'Kỳ chưa chốt công', moTa: 'Chốt bảng công tháng trước khi tính lương.', lienKet: 'Mở bảng công' },
  lyDoTraLai: 'Bảng lương bị trả lại: {lyDo}',
  canhBaoCapBang: 'Cảnh báo của bảng lương',
  loc: { tatCaBoPhan: 'Tất cả bộ phận', timKiem: 'Tìm mã hoặc tên NV', chiCanhBao: 'Chỉ dòng có cảnh báo' },
  cot: {
    maNhanVien: 'Mã NV', hoTen: 'Họ tên', boPhan: 'Bộ phận', congHuongLuong: 'Công HL', luongThoiGian: 'Lương TG', ot: 'OT',
    phuCap: 'Phụ cấp', svc: 'SVC', thuongKhac: 'Thưởng khác', tongThuNhap: 'Tổng TN', baoHiem: 'BH', thue: 'Thuế',
    khauTruKhac: 'Khấu trừ khác', thucLinh: 'Thực lĩnh', canhBao: 'Cảnh báo',
  },
  nhomCot: { thuNhap: 'Thu nhập', khauTru: 'Khấu trừ' },
  soCanhBao: '{n} cảnh báo',
  rong: 'Không có dòng phù hợp', rongMoTa: 'Bỏ bớt bộ lọc để xem toàn bộ bảng lương.',
  donVi: 'NV',
  tongBoPhan: {
    tieuDe: 'Tổng theo bộ phận',
    cot: { boPhan: 'Bộ phận', soNhanVien: 'Số NV', tongThuNhap: 'Tổng thu nhập', tongThucLinh: 'Tổng thực lĩnh', tyTrong: 'Tỷ trọng' },
    tongCong: 'Tổng cộng',
  },
  muc: { CHAN: 'Chặn', CANH_BAO: 'Cảnh báo' },
  chiTiet: {
    tieuDe: 'Chi tiết lương', hopDong: 'Hợp đồng', hinhThuc: 'Hình thức trả lương', luongCoBan: 'Lương cơ bản',
    luongHieuQua: 'Lương hiệu quả', heSoHieuQua: 'Hệ số hiệu quả', luongBH: 'Lương đóng BH', donGiaNgay: 'Đơn giá ngày',
    donGiaGio: 'Đơn giá giờ',
    nhom: {
      thongTin: 'Thông tin', cong: 'Công', doanLuong: 'Đoạn lương', thuNhap: 'Thu nhập', khauTru: 'Khấu trừ', thue: 'Thuế TNCN',
      thamSo: 'Tham số áp dụng',
    },
    cong: {
      congChuan: 'Công chuẩn', congHuongLuong: 'Công hưởng lương', congThucTe: 'Công thực tế', phep: 'Phép năm', nghiBu: 'Nghỉ bù',
      le: 'Nghỉ lễ', viecRieng: 'Việc riêng có lương', khongLuong: 'Không lương', omThaiSan: 'Ốm đau / thai sản', gioDem: 'Giờ đêm',
      gioOT150: 'OT 150% (giờ)', gioOT200: 'OT 200% (giờ)', gioOT300: 'OT 300% (giờ)', gioOTDem: 'OT đêm (giờ)',
    },
    khoan: { khoan: 'Khoản', soLuong: 'SL', donGia: 'Đơn giá', heSo: 'Hệ số', soTien: 'Số tiền', ghiChu: 'Ghi chú' },
    doan: { khoang: 'Khoảng', luongCoBan: 'Lương CB', luongHieuQua: 'Lương HQ', congHuongLuong: 'Công HL' },
    thue: {
      chiuThue: 'Thu nhập chịu thuế', mienThue: 'Thu nhập miễn thuế', soNpt: 'Số người phụ thuộc', tinhThue: 'Thu nhập tính thuế',
      thue: 'Thuế TNCN',
    },
    thucLinh: 'Thực lĩnh', ckLuong: 'Chuyển khoản lương', ckSvc: 'Chuyển khoản SVC', khongTai: 'Không tìm thấy dòng lương.',
    khongCoKhoan: 'Không có khoản nào.',
  },
  thamSoRieng: {
    bhTamDung: 'Tạm dừng đóng BH', soNguoiPhuThuoc: 'Số người phụ thuộc', cuTru: 'Tình trạng cư trú', cachTinhThue: 'Cách tính thuế',
  },
}
