import type { MessageSchema } from '../vi'

const dashboard: MessageSchema['dashboard'] = {
  canhBao: {
    tieuDe: 'Expiry alerts',
    tieuDeSo: 'Expiry alerts ({n})',
    chuaTrienKhai: 'Data will be available once the Employment contracts module (M3) is deployed.',
    rong: 'No contracts or certificates expire in the next {n} days',
    loai: {
      HOP_DONG_SAP_HET_HAN: 'Contract',
      HOP_DONG_QUA_HAN: 'Contract',
      THU_VIEC_SAP_KET_THUC: 'Probation',
      CHUNG_CHI_SAP_HET_HAN: 'Certificate',
    },
    mucDo: { SAP_HET_HAN: 'Expiring soon', DA_HET_HAN: 'Expired' },
    conNgay: '{n} days left',
    quaNgay: '{n} days overdue',
    homNay: 'expires today',
    lapHopDong: 'New contract',
    lapHopDongCho: 'Create the next contract for {ten}',
    xemTatCa: 'View all',
  },
}
export default dashboard
