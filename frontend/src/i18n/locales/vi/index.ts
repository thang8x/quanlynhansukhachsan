import chung from './chung'
import dashboard from './dashboard'
import hopDong from './hopDong'
import nghiPhep from './nghiPhep'
import phuLuc from './phuLuc'
import quyetDinh from './quyetDinh'
import tuyenDung from './tuyenDung'
import thongBao from './thongBao'
import vanBan from './vanBan'

/** Ngôn ngữ mặc định – cấu trúc khóa của các ngôn ngữ khác phải khớp (kiểm bằng type `MessageSchema`). */
const vi = { chung, dashboard, hopDong, nghiPhep, phuLuc, quyetDinh, thongBao, tuyenDung, vanBan }
export default vi
export type MessageSchema = typeof vi
