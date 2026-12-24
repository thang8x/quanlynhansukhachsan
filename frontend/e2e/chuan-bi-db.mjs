// Chuẩn bị DB E2E (T3F.1, Q-3F-05): xóa HotelHR_E2E để API E2E tự migrate + seed dữ liệu mẫu khi khởi động.
// Chặn cứng: chỉ chạy khi tên DB chứa "E2E" – không bao giờ đụng HotelHR_Dev hay Production.
// Giữ DB của lần trước để xem lỗi: `npm run e2e -- --keep-db` (bỏ qua bước xóa).
import { execFileSync } from 'node:child_process'

const TEN_DB = process.env.E2E_DB ?? 'HotelHR_E2E'
const MAY_CHU = process.env.E2E_SQL_SERVER ?? '.\\SQLEXPRESS'

if (!/E2E/.test(TEN_DB) || !/^[A-Za-z0-9_]+$/.test(TEN_DB)) {
  console.error(`Từ chối: tên DB "${TEN_DB}" phải chứa "E2E" và chỉ gồm chữ, số, gạch dưới.`)
  process.exit(1)
}
if (process.argv.includes('--keep-db')) {
  console.log(`Giữ nguyên ${TEN_DB}.`)
  process.exit(0)
}

const sql = `IF DB_ID(N'${TEN_DB}') IS NOT NULL BEGIN ALTER DATABASE [${TEN_DB}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${TEN_DB}]; END`
execFileSync('sqlcmd', ['-S', MAY_CHU, '-d', 'master', '-E', '-C', '-b', '-Q', sql], { stdio: 'inherit' })
console.log(`Đã xóa ${TEN_DB} (nếu có) – API E2E sẽ tạo lại khi khởi động.`)
