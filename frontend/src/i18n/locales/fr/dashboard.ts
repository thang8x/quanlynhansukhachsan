import type { MessageSchema } from '../vi'

const dashboard: MessageSchema['dashboard'] = {
  canhBao: {
    tieuDe: "Alertes d'échéance",
    tieuDeSo: "Alertes d'échéance ({n})",
    chuaTrienKhai: 'Les données seront disponibles après le déploiement du module Contrats de travail (M3).',
    rong: 'Aucun contrat ni certificat n’arrive à échéance dans les {n} prochains jours',
    loai: {
      HOP_DONG_SAP_HET_HAN: 'Contrat',
      HOP_DONG_QUA_HAN: 'Contrat',
      THU_VIEC_SAP_KET_THUC: "Période d'essai",
      CHUNG_CHI_SAP_HET_HAN: 'Certificat',
    },
    mucDo: { SAP_HET_HAN: 'Bientôt échu', DA_HET_HAN: 'Échu' },
    conNgay: 'encore {n} jours',
    quaNgay: 'échu depuis {n} jours',
    homNay: "échoit aujourd'hui",
    lapHopDong: 'Nouveau contrat',
    lapHopDongCho: 'Établir le contrat suivant pour {ten}',
    xemTatCa: 'Tout voir',
  },
}
export default dashboard
