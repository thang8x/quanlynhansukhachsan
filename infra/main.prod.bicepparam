// Tham số Production. Chỉ chứa giá trị KHÔNG nhạy cảm; điền các ô <...> ở Phase 4 trước khi chạy what-if.
using 'main.bicep'

param location = 'southeastasia'
param swaLocation = 'eastasia'
param suffix = '<hau-to>'
param appServiceSku = 'B1'
param sqlSku = 'Basic' // trước go-live; nâng 'S0' trước Phase 5 (Phase 4 – Q4)
param sqlAdminLogin = '<ten-nhom-dba-entra>'
param sqlAdminObjectId = '<object-id-nhom-dba>'
param sqlAdminPrincipalType = 'Group'
param spaHostName = ''
param seedChayKhiKhoiDong = true
