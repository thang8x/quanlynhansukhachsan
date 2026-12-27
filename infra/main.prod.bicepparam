// Tham số Production. Chỉ chứa giá trị KHÔNG nhạy cảm; điền các ô <...> ở Phase 4 trước khi chạy what-if.
using 'main.bicep'

param location = 'southeastasia'
param swaLocation = 'eastasia'
param suffix = '<hau-to>'
param appServiceSku = 'B1'
param sqlSku = 'S0'
param sqlAdminLogin = '<ten-nhom-dba-entra>'
param sqlAdminObjectId = '<object-id-nhom-dba>'
param sqlAdminPrincipalType = 'Group'
param spaHostName = ''
param seedChayKhiKhoiDong = true
