<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinCard, WinCheckbox, WinComboBox, WinDatePicker, WinEmptyState, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useBoPhanCaLich, useGhiCaLich, useKip, useMauXoayVong, useNhanVienXoayCa } from '@/composables/useCaLich'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { sangLocalDate } from '@/utils/dinhDang'
import { formKipRong, formTuKip, inputKip, kiemTraKip, type FormKip, type TruongKip } from '@/utils/formCaLich'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang thêm / sửa kíp (FR-MX-03/04, module-5/05 §3.4): mẫu + ngày bắt đầu chu kỳ, chọn NV xoay ca của bộ phận.
 * Lưu = tạo / cập nhật kíp rồi gán toàn bộ danh sách NV (`ganKipNhanVien`).
 */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const veTruoc = { name: 'ca-lich.ca', query: { tab: 'kip' } }

const { danhSach, loading, error } = useKip()
const { luaChon: dsBoPhan, macDinh } = useBoPhanCaLich()
const banGhi = computed(() => danhSach.value.find((x) => x.id === props.id) ?? null)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormKip, TruongKip>(() =>
  laSua.value ? (banGhi.value ? formTuKip(banGhi.value) : null) : formKipRong(macDinh.value, sangLocalDate(new Date())))
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCaLich()

const boPhanId = computed(() => form.value?.boPhanId ?? null)
const { danhSach: dsMau } = useMauXoayVong(boPhanId)
const luaChonMau = computed(() => dsMau.value
  .filter((m) => m.boPhanId == null || m.boPhanId === boPhanId.value)
  .map((m) => ({ value: m.id, label: `${m.ma} – ${m.ten}`, moTa: `${m.soNgayChuKy} ${t('chung.donVi.ngay')}` })))
const { danhSach: dsNv, loading: taiNv } = useNhanVienXoayCa(boPhanId)

function chonNv(id: number, co: boolean): void {
  const f = form.value
  if (!f) return
  f.nhanVienIds = co ? [...new Set([...f.nhanVienIds, id])] : f.nhanVienIds.filter((x) => x !== id)
}

const ten = (k: string) => t(`caLich.kip.truong.${k}`)
const loiTai = computed(() => {
  if (error.value) return chuanHoaLoi(error.value).message
  return laSua.value && !loading.value && !banGhi.value ? t('thongBao.E0012') : ''
})
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraKip(f, ten, laSua.value)
  if (Object.keys(loiTruong.value).length) return
  try {
    const input = inputKip(f)
    const kip = laSua.value && banGhi.value
      ? await ghi.capNhatKipAsync({ id: banGhi.value.id, rowVersion: banGhi.value.rowVersion, ten: input.ten,
        mauXoayVongId: input.mauXoayVongId, ngayBatDauChuKy: input.ngayBatDauChuKy })
      : await ghi.taoKipAsync(input)
    const cu = [...kip.nhanVien.map((n) => n.id)].sort()
    if (JSON.stringify(cu) !== JSON.stringify([...f.nhanVienIds].sort())) await ghi.ganKipNhanVienAsync(kip.id, f.nhanVienIds)
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N8006', { ma: kip.ma }))
    void router.push(veTruoc)
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'KIP_DA_TON_TAI') loiTruong.value = { ma: { ma: 'E8006' } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="laSua ? t('caLich.kip.form.sua') : t('caLich.kip.form.tao')"
    :mo-ta="t('caLich.kip.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('caLich.tieuDe')"
    :dang-tai="laSua && loading && !form" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai"
    @luu="luu" @roi-trang="roiTrang"
  >
    <template v-if="form">
      <WinCard>
        <div class="grid gap-4 sm:grid-cols-2">
          <WinTextBox
            v-model="form.ma" :label="ten('ma')" :hint="t('caLich.kip.goiY.ma')" :error="loi.ma" :maxlength="20"
            :readonly="laSua" required
          />
          <WinTextBox v-model="form.ten" :label="ten('ten')" :error="loi.ten" :maxlength="100" required />
          <WinComboBox
            v-model="form.boPhanId" :options="dsBoPhan" :label="ten('boPhanId')" :error="loi.boPhanId" :disabled="laSua" required
            @update:model-value="form.mauXoayVongId = null; form.nhanVienIds = []"
          />
          <WinComboBox
            v-model="form.mauXoayVongId" :options="luaChonMau" :label="ten('mauXoayVongId')" :error="loi.mauXoayVongId" required
          />
          <WinDatePicker
            v-model="form.ngayBatDauChuKy" :label="ten('ngayBatDauChuKy')" :error="loi.ngayBatDauChuKy" required
          />
        </div>
      </WinCard>

      <WinCard :title="t('caLich.kip.form.thanhVien')" :subtitle="t('caLich.kip.goiY.nhanVien')">
        <WinEmptyState v-if="form.boPhanId === null" :title="t('caLich.kip.chonBoPhanTruoc')" />
        <WinEmptyState v-else-if="!taiNv && !dsNv.length" :title="t('caLich.kip.khongCoNv')" />
        <fieldset v-else>
          <legend class="mb-2 text-sm text-fg-muted">{{ t('caLich.kip.daChon', { n: form.nhanVienIds.length }) }}</legend>
          <ul class="grid gap-x-4 gap-y-2 sm:grid-cols-2 lg:grid-cols-3">
            <li v-for="nv in dsNv" :key="nv.id">
              <WinCheckbox
                :model-value="form.nhanVienIds.includes(nv.id)" :label="`${nv.hoTen} (${nv.maNhanVien})`"
                @update:model-value="chonNv(nv.id, $event)"
              />
            </li>
          </ul>
        </fieldset>
      </WinCard>
    </template>
  </TrangFormCauHinh>
</template>
