<script setup lang="ts">
import { computed, ref } from 'vue'
import { WinInfoBar } from '@/components/ui'
import SuaHoSoDrawer, { type NhomSua } from './SuaHoSoDrawer.vue'
import TheThongTin, { type DongThongTin } from './TheThongTin.vue'
import { NHAN_CU_TRU, NHAN_GIOI_TINH, NHAN_HON_NHAN, NHAN_LOAI_HINH, tenTinhThanh } from '@/composables/useNhanVien'
import { NHAN_NHOM_LAO_DONG } from '@/composables/useToChuc'
import type { NhanVienChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'

/**
 * Tab "Hồ sơ" của chi tiết NV (F2B.2): 4 thẻ chỉ đọc, sửa từng nhóm qua drawer.
 * `duocSua` = có NHAN_VIEN.SUA ≥ bộ phận (backend kiểm phạm vi). Nhóm giấy tờ chỉ sửa khi xem được bản rõ (D4).
 */
const props = defineProps<{ nhanVien: NhanVienChiTietFieldsFragment; duocSua: boolean }>()
const emit = defineEmits<{ taiLai: [] }>()

const moDrawer = ref(false)
const nhom = ref<NhomSua>('caNhan')
function sua(n: NhomSua): void {
  nhom.value = n
  moDrawer.value = true
}

const ngay = (v: string | null | undefined) => (v ? dinhDangNgay(v) : null)
const ghep = (...ds: (string | null | undefined)[]) => ds.filter(Boolean).join(', ') || null

const caNhan = computed<DongThongTin[]>(() => {
  const nv = props.nhanVien
  return [
    { nhan: 'Họ và tên', giaTri: nv.hoTen },
    { nhan: 'Giới tính', giaTri: NHAN_GIOI_TINH[nv.gioiTinh] },
    { nhan: 'Ngày sinh', giaTri: ngay(nv.ngaySinh) },
    { nhan: 'Quốc tịch', giaTri: nv.quocTich?.ten ?? 'Việt Nam' },
    { nhan: 'Dân tộc', giaTri: nv.danToc?.ten },
    { nhan: 'Tôn giáo', giaTri: nv.tonGiao?.ten },
    { nhan: 'Trình độ học vấn', giaTri: nv.trinhDoHocVan?.ten },
    { nhan: 'Hôn nhân', giaTri: nv.tinhTrangHonNhan ? NHAN_HON_NHAN[nv.tinhTrangHonNhan] : null },
    { nhan: 'Nơi sinh', giaTri: ghep(nv.noiSinhChiTiet, tenTinhThanh(nv.noiSinhTinhThanh)) },
    { nhan: 'Quê quán', giaTri: ghep(nv.queQuanChiTiet, tenTinhThanh(nv.queQuanTinhThanh)) },
  ]
})

const giayTo = computed<DongThongTin[]>(() => {
  const nv = props.nhanVien
  return [
    { nhan: 'Số CCCD', giaTri: nv.soCCCD },
    { nhan: 'Ngày cấp', giaTri: ngay(nv.ngayCapCCCD) },
    { nhan: 'Nơi cấp', giaTri: nv.noiCapCCCD, rong: true },
    { nhan: 'Mã số thuế', giaTri: nv.maSoThue },
    { nhan: 'Cư trú (thuế)', giaTri: NHAN_CU_TRU[nv.tinhTrangCuTru] },
    { nhan: 'Mã số BHXH', giaTri: nv.maSoBHXH },
    { nhan: 'Ngày tham gia BHXH', giaTri: ngay(nv.ngayThamGiaBHXH) },
    { nhan: 'Nơi KCB ban đầu', giaTri: ghep(nv.noiKCBMa, nv.noiKCBTen) },
    { nhan: 'Đoàn viên công đoàn', giaTri: nv.laDoanVienCongDoan ? 'Có' : 'Không' },
    { nhan: 'Ngân hàng', giaTri: ghep(nv.nganHang?.tenVietTat ?? nv.nganHang?.ten, nv.chiNhanhNganHang) },
    { nhan: 'Số tài khoản', giaTri: nv.soTaiKhoan },
    { nhan: 'Chủ tài khoản', giaTri: nv.chuTaiKhoan },
  ]
})

const lienHe = computed<DongThongTin[]>(() => {
  const nv = props.nhanVien
  return [
    { nhan: 'Điện thoại', giaTri: nv.soDienThoai },
    { nhan: 'Email', giaTri: nv.email },
    { nhan: 'Thường trú', giaTri: nv.diaChiThuongTru, rong: true },
    { nhan: 'Tạm trú', giaTri: nv.diaChiTamTru, rong: true },
    { nhan: 'Liên hệ khẩn cấp', giaTri: ghep(nv.lienHeKhanCapTen, nv.lienHeKhanCapSdt) },
  ]
})

const congViec = computed<DongThongTin[]>(() => {
  const nv = props.nhanVien
  return [
    { nhan: 'Bộ phận', giaTri: nv.boPhan.ten },
    { nhan: 'Chức danh', giaTri: nv.chucDanh.ten },
    { nhan: 'Cấp bậc', giaTri: nv.capBac ? `Bậc ${nv.capBac.bac} – ${nv.capBac.ten}` : null },
    { nhan: 'Nhóm lao động', giaTri: NHAN_NHOM_LAO_DONG[nv.nhomLaoDong] },
    { nhan: 'Loại hình', giaTri: NHAN_LOAI_HINH[nv.loaiHinhLamViec] },
    { nhan: 'Ngày vào làm', giaTri: ngay(nv.ngayVaoLam) },
    { nhan: 'Quản lý trực tiếp', giaTri: nv.quanLyTrucTiep ? `${nv.quanLyTrucTiep.hoTen} (${nv.quanLyTrucTiep.maNhanVien})` : null },
    { nhan: 'Ngày nghỉ việc', giaTri: ngay(nv.ngayNghiViec) },
    { nhan: 'Lý do nghỉ việc', giaTri: ghep(nv.lyDoNghiViec?.ten, nv.ghiChuNghiViec), rong: true },
  ]
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <WinInfoBar
      v-if="props.nhanVien.daCheThongTinNhayCam"
      severity="info"
      message="Số CCCD, mã số thuế, mã BHXH và số tài khoản đã được che theo phạm vi quyền của bạn."
    />
    <div class="grid gap-4 xl:grid-cols-2">
      <TheThongTin tieu-de="Thông tin cá nhân" :dong="caNhan" :duoc-sua="props.duocSua" @sua="sua('caNhan')" />
      <TheThongTin
        tieu-de="Giấy tờ, bảo hiểm & ngân hàng"
        :dong="giayTo"
        :duoc-sua="props.duocSua && !props.nhanVien.daCheThongTinNhayCam"
        @sua="sua('giayTo')"
      />
      <TheThongTin tieu-de="Liên hệ" :dong="lienHe" :duoc-sua="props.duocSua" @sua="sua('lienHe')" />
      <TheThongTin
        tieu-de="Công việc"
        :dong="congViec"
        :duoc-sua="props.duocSua"
        :ghi-chu="props.nhanVien.duocSuaTruongCongViec ? undefined : 'Đổi bộ phận, chức danh, cấp bậc phải qua quyết định điều chuyển.'"
        @sua="sua('congViec')"
      />
    </div>
    <SuaHoSoDrawer v-model:open="moDrawer" :nhan-vien="props.nhanVien" :nhom="nhom" @tai-lai="emit('taiLai')" />
  </div>
</template>
