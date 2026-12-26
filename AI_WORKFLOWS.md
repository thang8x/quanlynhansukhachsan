# AI_WORKFLOW.md
# QUY TRÌNH LÀM VIỆC AI AGENTS – HOTEL HRMS

**Project:** Hotel Human Resource Management System (HRMS)  
**Purpose:** Quy định quy trình phối hợp giữa AI Agents trong quá trình phát triển và triển khai HRMS.  
**Primary Development Agent:** Claude Code  
**Deployment Agent:** Google Antigravity  
**Source Control:** GitHub  
**Infrastructure:** Microsoft Azure

---

# 1. MỤC ĐÍCH VÀ PHẠM VI

Tài liệu này quy định cách thức làm việc, phân công trách nhiệm, bàn giao công việc và kiểm soát thay đổi giữa các AI Agents trong dự án HRMS.

Mục tiêu:

- Đảm bảo AI Agents tuân thủ cùng một quy trình phát triển.
- Không tự suy đoán yêu cầu nghiệp vụ.
- Không tự ý thay đổi kiến trúc hoặc cấu trúc dự án.
- Tránh xung đột khi nhiều Agent cùng tham gia.
- Đảm bảo mã nguồn có thể kiểm tra, bảo trì và mở rộng.
- Đảm bảo quy trình triển khai Azure an toàn.
- Giảm việc đọc lại tài liệu không cần thiết và tối ưu token.

Tài liệu áp dụng cho toàn bộ repository, bao gồm:

- Frontend
- Backend
- Database
- Documentation
- Testing
- Deployment
- CI/CD

# 2. NGUỒN TÀI LIỆU VÀ THỨ TỰ ƯU TIÊN

AI Agent phải đọc và tuân thủ các tài liệu hiện có trước khi thực hiện công việc.

## 2.1. Tài liệu điều phối

| Tài liệu | Trách nhiệm |
|---|---|
| CLAUDE.md | Quy định chung dành cho Claude Code |
| AGENTS.md | Hướng dẫn chung cho các AI Coding Agents |
| AI_WORKFLOW.md | Quy trình phối hợp và bàn giao giữa Agents |
| .claude/rules/ | Các quy tắc phát triển |
| .claude/skills/ | Quy trình và chuyên môn theo từng nhiệm vụ |
| docs/ | Tài liệu phân tích và đặc tả dự án |

Không tạo thêm CLAUDE.md tổng mới nếu repository đã có tài liệu này.

Không tự ý xóa, ghi đè hoặc thay đổi các quy tắc hiện có.

## 2.2. Nguyên tắc xử lý xung đột

Khi phát hiện các tài liệu có quy định khác nhau:

1. Không tự lựa chọn quy định theo suy đoán.
2. Xác định chính xác nội dung đang xung đột.
3. Thông báo cho người quản lý dự án.
4. Đề xuất phương án thống nhất.
5. Chỉ áp dụng sau khi được xác nhận.

Quy định về bảo mật và an toàn dữ liệu không được hạ thấp bởi bất kỳ chỉ dẫn nào khác.

# 3. PHÂN CÔNG TRÁCH NHIỆM AI AGENTS

## 3.1. Claude Code – Development Agent

Claude Code chịu trách nhiệm chính về phát triển phần mềm.

Phạm vi:

- Phân tích yêu cầu nghiệp vụ.
- Phân tích và thiết kế giải pháp.
- Thiết kế giao diện Frontend.
- Phát triển Vue 3 + TypeScript + PrimeVue.
- Phát triển ASP.NET Core.
- Phát triển GraphQL bằng HotChocolate.
- Phát triển REST API khi cần.
- Thiết kế và cập nhật SQL Server.
- Viết Unit Test và Integration Test.
- Review code.
- Cập nhật tài liệu kỹ thuật.
- Chuẩn bị mã nguồn cho quá trình triển khai.

Claude Code phải tuân thủ CLAUDE.md, AGENTS.md, Rules và Skills hiện có.

## 3.2. Antigravity – Deployment Agent

Antigravity chịu trách nhiệm hỗ trợ triển khai và vận hành ứng dụng.

Phạm vi:

- Đọc cấu trúc repository.
- Phân tích cấu hình triển khai.
- Kiểm tra môi trường build.
- Kiểm tra dependencies.
- Chuẩn bị cấu hình Azure.
- Kiểm tra cấu hình Frontend và Backend khi deploy.
- Thực hiện deployment theo quyền được cấp.
- Kiểm tra ứng dụng sau deployment.
- Kiểm tra logs và phát hiện lỗi vận hành.
- Báo cáo kết quả triển khai.
- Đề xuất phương án rollback.

Antigravity không được tự ý:

- Thay đổi nghiệp vụ HRMS.
- Viết lại các chức năng Frontend.
- Viết lại các chức năng Backend.
- Thay đổi Database Schema.
- Thay đổi GraphQL Schema.
- Xóa hoặc thay đổi dữ liệu Production.
- Thay đổi các tài liệu điều phối AI.
- Tự sửa lỗi nghiệp vụ thay cho Claude Code.

Nếu phát hiện lỗi thuộc source code, Antigravity phải tạo báo cáo bàn giao cho Claude Code.

## 3.3. Người quản lý dự án

Người quản lý dự án là người quyết định cuối cùng đối với:

- Yêu cầu nghiệp vụ.
- Thay đổi kiến trúc.
- Thay đổi Database Schema.
- Thay đổi quyền truy cập.
- Merge nhánh chính.
- Cấp quyền triển khai.
- Phê duyệt Production.
- Thay đổi cấu hình bảo mật.
- Rollback Production.

AI Agent không được tự quyết định các nội dung trên khi chưa có sự chấp thuận cần thiết.

# 4. QUY TRÌNH PHÁT TRIỂN PHẦN MỀM

Claude Code phải thực hiện theo quy trình dưới đây.

## Phase 1 – Requirement Analysis

1. Đọc yêu cầu người dùng.
2. Kiểm tra tài liệu nghiệp vụ hiện có.
3. Xác định module liên quan.
4. Xác định các chức năng bị ảnh hưởng.
5. Kiểm tra dữ liệu và API liên quan.
6. Xác định các điểm chưa rõ.
7. Đề xuất giải pháp.

Không tự suy đoán nghiệp vụ khi thiếu thông tin.

Nếu thiếu thông tin ảnh hưởng đến tính đúng đắn của chức năng, phải hỏi người quản lý dự án.

## Phase 2 – Technical Analysis

Phân tích:

- Kiến trúc hiện tại.
- Cấu trúc thư mục.
- Database Schema.
- GraphQL Schema.
- REST API.
- Frontend Components.
- Backend Services.
- Authentication.
- Authorization.
- Business Rules.
- Dependencies.

Ưu tiên sử dụng lại kiến trúc và thành phần hiện có.

Không tự tạo thêm framework, thư viện hoặc kiến trúc mới nếu không cần thiết.

## Phase 3 – Solution Design

Trước khi code phải xác định:

- Phương án xử lý.
- Các file cần tạo.
- Các file cần cập nhật.
- API bị ảnh hưởng.
- Database bị ảnh hưởng.
- Validation.
- Permission.
- Error Handling.
- Test Cases.

Đối với thay đổi lớn, phải trình bày kế hoạch và chờ phê duyệt.

## Phase 4 – Implementation

Thực hiện phát triển theo đúng phạm vi đã thống nhất.

Nguyên tắc:

- Không sửa các module không liên quan.
- Không tự ý thay đổi cấu trúc dự án.
- Không duplicate code.
- Không bỏ qua validation.
- Không hardcode dữ liệu nghiệp vụ.
- Không hardcode secrets.
- Tuân thủ coding conventions.
- Tái sử dụng components và services hiện có.
- Đảm bảo RBAC và bảo mật dữ liệu.

## Phase 5 – Testing

Sau khi hoàn thành phải:

1. Build Frontend.
2. Build Backend.
3. Chạy Unit Test.
4. Chạy Integration Test nếu có.
5. Kiểm tra API.
6. Kiểm tra GraphQL.
7. Kiểm tra validation.
8. Kiểm tra quyền truy cập.
9. Kiểm tra các chức năng bị ảnh hưởng.

Không báo cáo PASS nếu chưa thực sự chạy kiểm thử.

Nếu không thể chạy test, phải ghi rõ lý do và phạm vi chưa được kiểm tra.

## Phase 6 – Code Review

Kiểm tra:

- Business Logic.
- Code Quality.
- Security.
- Performance.
- Error Handling.
- Naming Conventions.
- Database Access.
- API Contract.
- Frontend/Backend Compatibility.
- Regression Risk.

Phải sửa các lỗi nghiêm trọng trước khi bàn giao.

## Phase 7 – Documentation

Cập nhật tài liệu liên quan:

- API Documentation.
- Database Documentation.
- Business Rules.
- Technical Design.
- User Guide nếu có.
- Deployment Documentation nếu có thay đổi cấu hình triển khai.

Không cập nhật tài liệu không liên quan chỉ để tạo thêm nội dung.

## Phase 8 – Git Handoff

Trước khi bàn giao:

- Kiểm tra Git Status.
- Kiểm tra các file đã thay đổi.
- Kiểm tra không có secrets.
- Kiểm tra không có file build hoặc file tạm không cần thiết.
- Commit theo quy ước hiện tại.
- Push lên đúng branch.
- Tạo Pull Request khi phù hợp.

Không tự ý push trực tiếp vào branch bảo vệ hoặc merge Pull Request khi chưa được phép.

# 5. QUY TRÌNH BÀN GIAO CLAUDE CODE → ANTIGRAVITY

Sau khi Claude Code hoàn thành chức năng, cần bàn giao trạng thái triển khai.

## 5.1. Điều kiện bàn giao

Chỉ bàn giao khi:

- Source code đã hoàn thành.
- Build đã kiểm tra.
- Test đã thực hiện.
- Không còn lỗi nghiêm trọng đã biết.
- API contract đã được cập nhật nếu có thay đổi.
- Database migration đã được chuẩn bị nếu có thay đổi schema.
- Source code đã được commit.
- Có branch và commit cụ thể để xác định phiên bản.

## 5.2. Thông tin bàn giao

Claude Code phải cung cấp:

| Thông tin | Nội dung |
|---|---|
| Project | HRMS |
| Branch | Git branch |
| Commit | Commit SHA |
| Version | Phiên bản ứng dụng |
| Frontend | Build status |
| Backend | Build status |
| Database | Migration status |
| API | API changes |
| Tests | Test results |
| Configuration | Các biến môi trường cần thiết |
| Deployment Notes | Lưu ý khi triển khai |
| Known Issues | Các lỗi còn tồn tại |

## 5.3. Trách nhiệm Antigravity

Sau khi nhận bàn giao:

1. Đọc tài liệu triển khai.
2. Kiểm tra branch và commit.
3. Kiểm tra môi trường Azure.
4. Kiểm tra cấu hình secrets.
5. Kiểm tra build artifacts.
6. Lập kế hoạch deployment.
7. Xin phê duyệt nếu cần.
8. Thực hiện deployment.
9. Smoke Test.
10. Báo cáo kết quả.

Không được mặc định source code mới nhất trên branch là phiên bản đã được phê duyệt triển khai.

# 6. QUY TRÌNH DEPLOYMENT AZURE

## 6.1. Kiến trúc triển khai

Công nghệ dự kiến:

| Thành phần | Công nghệ |
|---|---|
| Frontend | Vue 3 + TypeScript |
| Backend | ASP.NET Core |
| API | HotChocolate GraphQL / REST |
| Database | Azure SQL Database |
| Hosting | Azure App Service hoặc dịch vụ Azure phù hợp |
| Source Control | GitHub |
| CI | GitHub Actions |
| CD | GitHub Actions và quy trình triển khai được phê duyệt |
| Deployment Support | Antigravity |

Kiến trúc tài nguyên cụ thể phải căn cứ vào cấu hình Azure thực tế của dự án.

## 6.2. Môi trường

Phân chia:

- Development
- Staging
- Production

Mỗi môi trường phải có cấu hình riêng.

Không sử dụng chung:

- Database connection.
- JWT Secret.
- API credentials.
- Storage credentials.
- Environment variables nhạy cảm.

## 6.3. Quy trình triển khai

1. Xác định phiên bản cần deploy.
2. Kiểm tra Git commit.
3. Kiểm tra CI status.
4. Kiểm tra cấu hình môi trường.
5. Kiểm tra database migration.
6. Backup theo chính sách môi trường.
7. Build và deploy.
8. Kiểm tra health endpoint.
9. Kiểm tra GraphQL endpoint.
10. Kiểm tra kết nối database.
11. Kiểm tra authentication.
12. Kiểm tra các chức năng quan trọng.
13. Ghi nhận kết quả.

Production deployment phải có sự phê duyệt của người quản lý dự án.

## 6.4. Database Migration

Đối với thay đổi Database:

- Không tự ý thực hiện migration Production.
- Phải kiểm tra SQL migration trước khi áp dụng.
- Phải đánh giá ảnh hưởng dữ liệu.
- Phải có phương án backup.
- Phải có kế hoạch rollback hoặc forward-fix.
- Không xóa dữ liệu hiện hữu nếu chưa được phê duyệt.
- Không tự ý thay đổi cấu trúc bảng để khắc phục lỗi triển khai.

# 7. QUY TRÌNH BÀN GIAO ANTIGRAVITY → CLAUDE CODE

Nếu Antigravity phát hiện lỗi source code:

1. Không tự sửa logic nghiệp vụ.
2. Ghi nhận lỗi.
3. Thu thập logs.
4. Xác định môi trường phát sinh.
5. Xác định thời điểm phát sinh.
6. Xác định commit liên quan.
7. Bàn giao cho Claude Code.

Thông tin cần bàn giao:

- Error Message.
- Stack Trace.
- Environment.
- Git Commit.
- Affected Module.
- Reproduction Steps.
- Logs.
- Expected Behavior.
- Actual Behavior.

Claude Code tiếp nhận, phân tích, sửa lỗi, kiểm thử và tạo commit mới.

Antigravity chỉ triển khai lại phiên bản đã được phê duyệt.

# 8. QUẢN LÝ GIT VÀ VERSION CONTROL

Tuân thủ chiến lược Git hiện tại của repository.

Quy ước đề xuất:

| Branch | Mục đích |
|---|---|
| main | Phiên bản Production |
| develop | Tích hợp phát triển |
| feature/* | Phát triển chức năng |
| bugfix/* | Sửa lỗi |
| hotfix/* | Sửa lỗi khẩn cấp Production |
| release/* | Chuẩn bị phát hành |

Không tự ý thay đổi branch strategy nếu repository đang có quy định khác.

Commit Message đề xuất:

- feat: Thêm chức năng
- fix: Sửa lỗi
- refactor: Tái cấu trúc
- docs: Cập nhật tài liệu
- test: Bổ sung kiểm thử
- chore: Công việc kỹ thuật
- ci: Cập nhật CI/CD

# 9. QUY TẮC BẢO MẬT

Tất cả AI Agents phải tuân thủ:

- Không ghi secrets vào source code.
- Không ghi JWT keys vào tài liệu công khai.
- Không commit file .env chứa thông tin nhạy cảm.
- Không hiển thị credentials trong logs.
- Không chia sẻ dữ liệu nhân sự Production.
- Không tự ý truy cập hoặc thay đổi dữ liệu cá nhân.
- Không tự ý cấp quyền Azure.
- Không tự ý thay đổi RBAC.
- Không vô hiệu hóa authentication để khắc phục lỗi triển khai.
- Không đưa thông tin bí mật vào prompt hoặc báo cáo.

Sử dụng GitHub Secrets, Azure Key Vault hoặc cơ chế quản lý secrets phù hợp.

# 10. QUY TẮC KHÔNG TỰ SUY ĐOÁN

Đây là nguyên tắc bắt buộc đối với tất cả AI Agents.

Khi thực hiện nhiệm vụ:

1. Đọc tài liệu hiện có trước.
2. Kiểm tra code hiện tại trước.
3. Không giả định dữ liệu hoặc nghiệp vụ.
4. Không tự tạo API khi chưa xác định hợp đồng.
5. Không tự tạo Database Table khi chưa xác định yêu cầu.
6. Không tự thay đổi UI Design System.
7. Không tự thêm dependencies nếu chưa có lý do.
8. Không tự thay đổi cấu trúc thư mục.
9. Không tự thay đổi quyền người dùng.
10. Không tự xử lý các nghiệp vụ chưa được đặc tả.

Nếu thiếu thông tin:

- Ghi nhận nội dung chưa rõ.
- Phân tích ảnh hưởng.
- Đề xuất phương án.
- Hỏi người quản lý dự án khi cần quyết định.

# 11. QUẢN LÝ PHẠM VI THAY ĐỔI

Mỗi nhiệm vụ phải có phạm vi rõ ràng.

Trước khi sửa code, AI Agent phải xác định:

- Mục tiêu.
- Module liên quan.
- File liên quan.
- Các thành phần bị ảnh hưởng.
- Rủi ro.
- Phạm vi kiểm thử.

Không được mở rộng phạm vi nhiệm vụ ngoài yêu cầu nếu chưa có xác nhận.

Nếu phát hiện cần thay đổi kiến trúc hoặc ảnh hưởng nhiều module, phải dừng để báo cáo và xin ý kiến.

# 12. TIÊU CHUẨN HOÀN THÀNH (DEFINITION OF DONE)

Một nhiệm vụ chỉ được xem là hoàn thành khi:

- Đáp ứng yêu cầu nghiệp vụ.
- Tuân thủ kiến trúc hiện tại.
- Tuân thủ coding conventions.
- Build thành công hoặc nêu rõ giới hạn.
- Test đã được thực hiện.
- Không còn lỗi nghiêm trọng đã biết.
- API contract được đồng bộ.
- Database changes được kiểm tra.
- Security được xem xét.
- Documentation được cập nhật khi cần.
- Git changes được kiểm tra.
- Có báo cáo hoàn thành.

Đối với nhiệm vụ Deployment, cần bổ sung:

- Deployment status.
- Environment.
- Commit SHA.
- Health check.
- Smoke test.
- Database connectivity.
- Rollback readiness.

# 13. MẪU BÁO CÁO KẾT THÚC NHIỆM VỤ

Mỗi Agent phải báo cáo theo mẫu:

## Task Summary

- Task:
- Agent:
- Status:
- Environment:

## Changes

- Files Created:
- Files Modified:
- Files Deleted:

## Technical Details

- Frontend:
- Backend:
- Database:
- API:
- Configuration:

## Testing

- Build:
- Unit Test:
- Integration Test:
- Smoke Test:

## Git Information

- Branch:
- Commit:
- Pull Request:

## Risks & Issues

- Known Issues:
- Potential Risks:
- Pending Decisions:

## Handoff

- Next Agent:
- Required Actions:
- Approval Required:

# 14. NGUYÊN TẮC CUỐI CÙNG

1. Claude Code là Agent phát triển chính.
2. Antigravity là Agent hỗ trợ triển khai.
3. GitHub là nguồn quản lý source code chính thức.
4. Azure là môi trường vận hành ứng dụng.
5. Người quản lý dự án có quyền phê duyệt cuối cùng.
6. Không Agent nào được tự ý vượt quá phạm vi trách nhiệm.
7. Không đánh đổi tính đúng đắn nghiệp vụ để hoàn thành nhanh.
8. Không tự suy đoán khi chưa có đủ dữ liệu.
9. Mọi thay đổi phải có thể kiểm tra và truy vết.
10. Ưu tiên an toàn dữ liệu và khả năng bảo trì lâu dài.

# 15. TEST DATA GENERATION – ANTIGRAVITY

## 15.1. Mục tiêu

Antigravity được phép phân tích và tạo dữ liệu mẫu phục vụ phát triển, kiểm thử và trình diễn hệ thống HRMS.

## 15.2. Phạm vi

- Master Data.
- Employee Data.
- Contract Data.
- Attendance Data.
- Shift Scheduling Data.
- Leave Data.
- Overtime Data.
- Payroll Data.
- Insurance Data.
- Personal Income Tax Data.
- Service Charge Data.
- Test Scenarios.

## 15.3. Nguyên tắc bắt buộc

1. Đọc Database Schema hiện tại trước khi tạo dữ liệu.
2. Không tự suy đoán tên bảng hoặc tên cột.
3. Không tự ý tạo hoặc sửa Database Schema.
4. Không tự ý thay đổi Business Rules.
5. Phải đảm bảo quan hệ dữ liệu hợp lệ theo cấu trúc thực tế.
6. Phải tạo dữ liệu nhất quán giữa các module.
7. Ưu tiên dữ liệu giả lập, không sử dụng thông tin cá nhân thật.
8. Không đưa dữ liệu mẫu vào Production.
9. Không thực hiện DELETE hoặc TRUNCATE trên dữ liệu hiện hữu nếu chưa được phê duyệt.
10. Seed Data phải có thể kiểm tra và tái sử dụng.

## 15.4. Test Data Categories

Mỗi module cần có:

- Normal Cases: Dữ liệu hoạt động bình thường.
- Boundary Cases: Dữ liệu biên.
- Exception Cases: Tình huống ngoại lệ.
- Invalid Cases: Dữ liệu không hợp lệ.
- Permission Cases: Kiểm tra quyền truy cập.

## 15.5. Seed Data Requirements

Mỗi bộ dữ liệu phải có:

- Tên module.
- Mục đích kiểm thử.
- Danh sách bảng bị tác động.
- Số lượng bản ghi dự kiến.
- Điều kiện dữ liệu đầu vào.
- Script tạo dữ liệu.
- Script kiểm tra kết quả.
- Hướng dẫn thực hiện.
- Hướng dẫn hoàn tác an toàn.

## 15.6. Data Integrity

Trước khi bàn giao phải kiểm tra:

- Khóa chính.
- Các liên kết dữ liệu và quy tắc liên kết theo Schema.
- Dữ liệu trùng lặp.
- Ngày hiệu lực.
- Trạng thái nghiệp vụ.
- Tính nhất quán giữa các module.
- Các quy tắc tính toán liên quan.

## 15.7. Environment Protection

Chỉ được tạo dữ liệu trên môi trường được xác định là Development hoặc Testing.

Không được thực hiện seed trên Production.

Nếu không xác định được môi trường hoặc không có quyền truy cập rõ ràng, phải dừng và hỏi người quản lý dự án.

## 15.8. Handoff

Sau khi tạo dữ liệu, Antigravity phải bàn giao:

- Danh sách file SQL.
- Danh sách bảng bị tác động.
- Số lượng bản ghi.
- Test Scenarios.
- Kết quả kiểm tra tính toàn vẹn.
- Hướng dẫn chạy Seed Data.
- Kết quả kiểm thử liên quan.

**END OF AI_WORKFLOW.md**