<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinCard, WinCheckbox, WinComboBox, WinFileUpload, WinTextArea, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useGhiMauVanBan } from '@/composables/useInVanBan'
import type { LoaiHopDong, LoaiVanBan } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { DS_LOAI_HOP_DONG } from '@/utils/hopDong'
import { DUNG_LUONG_MAU_TOI_DA_MB, DUOI_MAU_VAN_BAN, VI_DU_TRUONG } from '@/utils/inVanBan'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang tải mẫu văn bản mới (API-MVB-03, 05 §3.7 – bản cơ bản: tải .docx, không soạn mẫu trong hệ thống).
 * Backend phân tích trường trộn: trường lạ ⇒ cảnh báo W6003 (vẫn lưu), khối lặp sai ⇒ E6024.
 */
const { t } = useI18n()
const router = useRouter()
const route = useRoute()
const thongBao = useThongBaoStore()
const ghi = useGhiMauVanBan()
const veTruoc = { name: 'nhan-su.hop-dong.cau-hinh', query: { tab: 'mau-van-ban' } }

const ten = ref('')
// 3D: mẫu phụ lục (?loai=PHU_LUC) – không gắn loại HĐ.
const loaiVanBan = ref<LoaiVanBan>(route.query.loai === 'PHU_LUC' ? 'PHU_LUC' : 'HOP_DONG')
const loaiHopDong = ref<LoaiHopDong | null>(null)
const laMacDinh = ref(false)
const ghiChu = ref('')
const tep = ref<File[]>([])
const loiTen = ref<string>()
const loiTep = ref<string>()
const loiChung = ref('')

const daDoi = computed(() => !!ten.value.trim() || tep.value.length > 0 || !!ghiChu.value.trim())
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const dsLoaiVanBan = computed<LuaChon<LoaiVanBan>[]>(() =>
  (['HOP_DONG', 'PHU_LUC'] as const).map((v) => ({ value: v, label: t(`vanBan.mau.loaiVanBan.${v}`) })))
const dsLoai = computed<LuaChon<LoaiHopDong>[]>(() => DS_LOAI_HOP_DONG.map((v) => ({ value: v, label: t(`hopDong.loai.${v}`) })))

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTen.value = ten.value.trim() ? undefined : t('thongBao.E0010', { truong: t('vanBan.mau.form.ten').toLowerCase() })
  const file = tep.value[0]
  loiTep.value = file ? undefined : t('vanBan.mau.form.chonTep')
  if (loiTen.value || !file) return
  try {
    const kq = await ghi.taiLenAsync({
      ten: ten.value.trim(), loaiVanBan: loaiVanBan.value,
      loaiHopDong: loaiVanBan.value === 'HOP_DONG' ? loaiHopDong.value : null, laMacDinh: laMacDinh.value,
      ghiChu: ghiChu.value.trim() || null, tep: file,
    })
    boQua()
    thongBao.thanhCong(t('thongBao.N6012', { ten: kq.mauVanBan.ten, pb: kq.phienBan }))
    if (kq.truongKhongNhanDien.length) thongBao.canhBao(t('thongBao.W6003', { ds: kq.truongKhongNhanDien.join(', ') }))
    void router.push({ name: 'nhan-su.hop-dong.mau-van-ban.chi-tiet', params: { id: kq.mauVanBan.id } })
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (['MAU_KHONG_PHAI_DOCX', 'MAU_KHONG_DOC_DUOC', 'MAU_VONG_LAP_KHONG_HOP_LE', 'TEP_VUOT_DUNG_LUONG'].includes(l.ma))
      loiTep.value = l.message
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="t('vanBan.mau.form.tieuDe')"
    :mo-ta="t('vanBan.mau.form.moTa', { mb: DUNG_LUONG_MAU_TOI_DA_MB })" :ve-truoc="veTruoc" :nhan-quay-lai="t('hopDong.cauHinh.tieuDe')"
    :dang-tai="false" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" @luu="luu" @roi-trang="roiTrang"
  >
    <WinCard>
      <div class="grid gap-4 sm:grid-cols-2">
        <WinTextBox v-model="ten" :label="t('vanBan.mau.form.ten')" :error="loiTen" :maxlength="200" required class="sm:col-span-2" />
        <WinComboBox v-model="loaiVanBan" :options="dsLoaiVanBan" :label="t('vanBan.mau.form.loaiVanBan')" required />
        <WinComboBox
          v-if="loaiVanBan === 'HOP_DONG'" v-model="loaiHopDong" :options="dsLoai" :label="t('vanBan.mau.form.loaiHopDong')"
          :placeholder="t('vanBan.mau.moiLoai')" :hint="t('vanBan.mau.form.loaiHopDongGoiY')" clearable
        />
        <div class="flex items-end pb-2"><WinCheckbox v-model="laMacDinh" :label="t('vanBan.mau.form.laMacDinh')" /></div>
        <WinFileUpload
          v-model="tep" class="sm:col-span-2" :label="t('vanBan.mau.form.tep')" :duoi-cho-phep="DUOI_MAU_VAN_BAN"
          :dung-luong-toi-da-m-b="DUNG_LUONG_MAU_TOI_DA_MB" :error="loiTep"
        />
        <WinTextArea v-model="ghiChu" class="sm:col-span-2" :label="t('vanBan.mau.form.ghiChu')" :maxlength="1000" />
      </div>
    </WinCard>
    <template #tom-tat>
      <p class="text-sm text-fg-muted">{{ t('vanBan.mau.goiY', VI_DU_TRUONG) }}</p>
    </template>
  </TrangFormCauHinh>
</template>
