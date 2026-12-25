import chung from './chung'
import dashboard from './dashboard'
import donTu from './donTu'
import hopDong from './hopDong'
import nghiPhep from './nghiPhep'
import phuLuc from './phuLuc'
import quyetDinh from './quyetDinh'
import tuyenDung from './tuyenDung'
import thongBao from './thongBao'
import soDu from './soDu'
import tangCa from './tangCa'
import kyDonTu from './kyDonTu'
import vanBan from './vanBan'

/** Ngôn ngữ mặc định – cấu trúc khóa của các ngôn ngữ khác phải khớp (kiểm bằng type `MessageSchema`). */
const vi = { chung, dashboard, donTu, hopDong, kyDonTu, nghiPhep, phuLuc, quyetDinh, soDu, tangCa, thongBao, tuyenDung, vanBan }
export default vi
export type MessageSchema = typeof vi
