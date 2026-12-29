/** Payroll of a period – wave 6B (module-6/05 §3.2–3.3). */
export default {
  hanhDong: { tinh: 'Run payroll', tinhLai: 'Recalculate', xuat: 'Export Excel', dangTinh: 'Calculating…', xacNhanTinhLai: 'Recalculate payroll' },
  the: {
    soNhanVien: 'Employees', tongThuNhap: 'Total income', baoHiem: 'Employee insurance', thue: 'PIT',
    thucLinh: 'Net pay', svcChiRieng: 'Incl. separate SVC payout', tinhLuc: 'Calculated at {thoiDiem}',
  },
  chuaTinh: {
    tieuDe: 'No payroll yet',
    moTa: 'Run payroll to create a draft from the closed timesheet and this period’s inputs.',
    moTaChiXem: 'Accounting has not run payroll for this period yet.',
  },
  chuaChotCong: { tieuDe: 'Timesheet not closed', moTa: 'Close the monthly timesheet before running payroll.', lienKet: 'Open timesheet' },
  lyDoTraLai: 'Payroll returned: {lyDo}',
  canhBaoCapBang: 'Payroll warnings',
  loc: { tatCaBoPhan: 'All departments', timKiem: 'Search ID or name', chiCanhBao: 'Rows with warnings only' },
  cot: {
    maNhanVien: 'ID', hoTen: 'Full name', boPhan: 'Department', congHuongLuong: 'Paid days', luongThoiGian: 'Time pay', ot: 'OT',
    phuCap: 'Allowances', svc: 'SVC', thuongKhac: 'Other bonus', tongThuNhap: 'Total income', baoHiem: 'Insurance', thue: 'PIT',
    khauTruKhac: 'Other deductions', thucLinh: 'Net pay', canhBao: 'Warnings',
  },
  nhomCot: { thuNhap: 'Income', khauTru: 'Deductions' },
  soCanhBao: '{n} warnings',
  rong: 'No matching rows', rongMoTa: 'Clear some filters to see the whole payroll.',
  donVi: 'employees',
  tongBoPhan: {
    tieuDe: 'Totals by department',
    cot: { boPhan: 'Department', soNhanVien: 'Employees', tongThuNhap: 'Total income', tongThucLinh: 'Total net pay', tyTrong: 'Share' },
    tongCong: 'Grand total',
  },
  muc: { CHAN: 'Blocking', CANH_BAO: 'Warning' },
  chiTiet: {
    tieuDe: 'Pay details', hopDong: 'Contract', hinhThuc: 'Pay basis', luongCoBan: 'Base salary',
    luongHieuQua: 'Performance pay', heSoHieuQua: 'Performance factor', luongBH: 'Insurable salary', donGiaNgay: 'Daily rate',
    donGiaGio: 'Hourly rate',
    nhom: {
      thongTin: 'Information', cong: 'Attendance', doanLuong: 'Salary segments', thuNhap: 'Income', khauTru: 'Deductions', thue: 'Personal income tax',
      thamSo: 'Applied parameters',
    },
    cong: {
      congChuan: 'Standard days', congHuongLuong: 'Paid days', congThucTe: 'Days worked', phep: 'Annual leave', nghiBu: 'Comp. leave',
      le: 'Public holidays', viecRieng: 'Paid personal leave', khongLuong: 'Unpaid', omThaiSan: 'Sick / maternity', gioDem: 'Night hours',
      gioOT150: 'OT 150% (h)', gioOT200: 'OT 200% (h)', gioOT300: 'OT 300% (h)', gioOTDem: 'Night OT (h)',
    },
    khoan: { khoan: 'Item', soLuong: 'Qty', donGia: 'Rate', heSo: 'Factor', soTien: 'Amount', ghiChu: 'Note' },
    doan: { khoang: 'Period', luongCoBan: 'Base', luongHieuQua: 'Performance', congHuongLuong: 'Paid days' },
    thue: {
      chiuThue: 'Taxable income', mienThue: 'Tax-exempt income', soNpt: 'Dependants', tinhThue: 'Assessable income',
      thue: 'PIT',
    },
    thucLinh: 'Net pay', ckLuong: 'Salary transfer', ckSvc: 'SVC transfer', khongTai: 'Payroll row not found.',
    khongCoKhoan: 'No items.',
  },
  thamSoRieng: {
    bhTamDung: 'Insurance suspended', soNguoiPhuThuoc: 'Dependants', cuTru: 'Residency', cachTinhThue: 'Tax method',
  },
}
