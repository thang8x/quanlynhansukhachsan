import chamCong from './chamCong'
import dinhBienMua from './dinhBienMua'
import bangCong from './bangCong'
import caLich from './caLich'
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
import lich from './lich'
import luong from './luong'
import bangLuong from './bangLuong'
import vanBan from './vanBan'

/** Ngôn ngữ mặc định – cấu trúc khóa của các ngôn ngữ khác phải khớp (kiểm bằng type `MessageSchema`). */
const vi = { bangCong, bangLuong, caLich, chamCong, chung, dashboard, dinhBienMua, donTu, hopDong, kyDonTu, lich, luong, nghiPhep, phuLuc, quyetDinh, soDu, tangCa, thongBao, tuyenDung, vanBan }
export default vi
export type MessageSchema = typeof vi
