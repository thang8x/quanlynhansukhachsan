import chung from './chung'
import quyetDinh from './quyetDinh'
import tuyenDung from './tuyenDung'
import thongBao from './thongBao'

/** Ngôn ngữ mặc định – cấu trúc khóa của các ngôn ngữ khác phải khớp (kiểm bằng type `MessageSchema`). */
const vi = { chung, quyetDinh, thongBao, tuyenDung }
export default vi
export type MessageSchema = typeof vi
