/** Livre de paie de la période – vague 6B (module-6/05 §3.2–3.3). */
export default {
  hanhDong: { tinh: 'Calculer la paie', tinhLai: 'Recalculer', xuat: 'Exporter Excel', dangTinh: 'Calcul en cours…', xacNhanTinhLai: 'Recalculer la paie' },
  the: {
    soNhanVien: 'Salariés', tongThuNhap: 'Revenu total', baoHiem: 'Cotisations salariales', thue: 'IRPP',
    thucLinh: 'Net à payer', svcChiRieng: 'Dont SVC versé à part', tinhLuc: 'Calculé le {thoiDiem}',
  },
  chuaTinh: {
    tieuDe: 'Aucune paie',
    moTa: 'Calculez la paie pour créer un brouillon à partir des feuilles de temps clôturées et des saisies de la période.',
    moTaChiXem: 'La comptabilité n’a pas encore calculé la paie de cette période.',
  },
  chuaChotCong: { tieuDe: 'Feuilles de temps non clôturées', moTa: 'Clôturez les feuilles de temps du mois avant de calculer la paie.', lienKet: 'Ouvrir les feuilles de temps' },
  lyDoTraLai: 'Paie renvoyée : {lyDo}',
  canhBaoCapBang: 'Alertes de la paie',
  loc: { tatCaBoPhan: 'Tous les services', timKiem: 'Rechercher matricule ou nom', chiCanhBao: 'Lignes avec alerte uniquement' },
  cot: {
    maNhanVien: 'Matricule', hoTen: 'Nom', boPhan: 'Service', congHuongLuong: 'Jours payés', luongThoiGian: 'Salaire temps', ot: 'HS',
    phuCap: 'Indemnités', svc: 'SVC', thuongKhac: 'Autres primes', tongThuNhap: 'Revenu total', baoHiem: 'Cotisations', thue: 'IRPP',
    khauTruKhac: 'Autres retenues', thucLinh: 'Net à payer', canhBao: 'Alertes',
  },
  nhomCot: { thuNhap: 'Revenus', khauTru: 'Retenues' },
  soCanhBao: '{n} alertes',
  rong: 'Aucune ligne correspondante', rongMoTa: 'Retirez des filtres pour voir toute la paie.',
  donVi: 'salariés',
  tongBoPhan: {
    tieuDe: 'Totaux par service',
    cot: { boPhan: 'Service', soNhanVien: 'Salariés', tongThuNhap: 'Revenu total', tongThucLinh: 'Net total', tyTrong: 'Part' },
    tongCong: 'Total général',
  },
  muc: { CHAN: 'Bloquant', CANH_BAO: 'Alerte' },
  chiTiet: {
    tieuDe: 'Détail de paie', hopDong: 'Contrat', hinhThuc: 'Mode de rémunération', luongCoBan: 'Salaire de base',
    luongHieuQua: 'Salaire de performance', heSoHieuQua: 'Coefficient de performance', luongBH: 'Salaire cotisable', donGiaNgay: 'Taux journalier',
    donGiaGio: 'Taux horaire',
    nhom: {
      thongTin: 'Informations', cong: 'Présence', doanLuong: 'Segments de salaire', thuNhap: 'Revenus', khauTru: 'Retenues', thue: 'Impôt sur le revenu',
      thamSo: 'Paramètres appliqués',
    },
    cong: {
      congChuan: 'Jours standard', congHuongLuong: 'Jours payés', congThucTe: 'Jours travaillés', phep: 'Congés annuels', nghiBu: 'Repos compensateur',
      le: 'Jours fériés', viecRieng: 'Absences payées', khongLuong: 'Sans solde', omThaiSan: 'Maladie / maternité', gioDem: 'Heures de nuit',
      gioOT150: 'HS 150 % (h)', gioOT200: 'HS 200 % (h)', gioOT300: 'HS 300 % (h)', gioOTDem: 'HS de nuit (h)',
    },
    khoan: { khoan: 'Rubrique', soLuong: 'Qté', donGia: 'Taux', heSo: 'Coef.', soTien: 'Montant', ghiChu: 'Note' },
    doan: { khoang: 'Période', luongCoBan: 'Base', luongHieuQua: 'Performance', congHuongLuong: 'Jours payés' },
    thue: {
      chiuThue: 'Revenu imposable', mienThue: 'Revenu exonéré', soNpt: 'Personnes à charge', tinhThue: 'Base d’imposition',
      thue: 'IRPP',
    },
    thucLinh: 'Net à payer', ckLuong: 'Virement salaire', ckSvc: 'Virement SVC', khongTai: 'Ligne de paie introuvable.',
    khongCoKhoan: 'Aucune rubrique.',
  },
  thamSoRieng: {
    bhTamDung: 'Cotisations suspendues', soNguoiPhuThuoc: 'Personnes à charge', cuTru: 'Résidence fiscale', cachTinhThue: 'Méthode d’imposition',
  },
}
