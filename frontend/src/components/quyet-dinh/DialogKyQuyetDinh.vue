<script setup lang="ts">
import { reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinDatePicker, WinDialog, WinInfoBar, WinTextBox } from '@/components/ui'
import { useGhiQuyetDinh } from '@/composables/useQuyetDinh'
import type { QuyetDinhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { sangLocalDate } from '@/utils/dinhDang'
import { DO_DAI_QD } from '@/utils/formQuyetDinh'
import { chuanHoaLoi } from '@/utils/loi'

/** Ký quyết định (NHAP → DA_KY): số QĐ, ngày ký, người ký, chức vụ người ký – bắt buộc (CK_QuyetDinhNhanSu_DaKyCoSo). */
const props = defineProps<{ quyetDinh: QuyetDinhFieldsFragment }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const { dangLuu, kyAsync } = useGhiQuyetDinh()
const thongBao = useThongBaoStore()

type Truong = 'soQuyetDinh' | 'ngayKy' | 'nguoiKy' | 'chucVuNguoiKy'
const form = reactive<Record<Truong, string>>({ soQuyetDinh: '', ngayKy: '', nguoiKy: '', chucVuNguoiKy: '' })
const loi = reactive<Partial<Record<Truong, string>>>({})
const loiChung = ref('')

watch(open, (mo) => {
  if (!mo) return
  const qd = props.quyetDinh
  Object.assign(form, {
    soQuyetDinh: qd.soQuyetDinh ?? '',
    ngayKy: qd.ngayKy ?? sangLocalDate(new Date()),
    nguoiKy: qd.nguoiKy ?? '',
    chucVuNguoiKy: qd.chucVuNguoiKy ?? '',
  })
  for (const k of Object.keys(loi) as Truong[]) delete loi[k]
  loiChung.value = ''
})

async function ky(): Promise<void> {
  loiChung.value = ''
  for (const k of Object.keys(form) as Truong[]) {
    if (form[k].trim()) delete loi[k]
    else loi[k] = t('thongBao.E0010', { truong: t(`quyetDinh.truong.${k}`) })
  }
  if (Object.keys(loi).length > 0) return
  try {
    const kq = await kyAsync({
      id: props.quyetDinh.id,
      rowVersion: props.quyetDinh.rowVersion,
      soQuyetDinh: form.soQuyetDinh.trim(),
      ngayKy: form.ngayKy,
      nguoiKy: form.nguoiKy.trim(),
      chucVuNguoiKy: form.chucVuNguoiKy.trim(),
    })
    thongBao.thanhCong(t('thongBao.N4003', { so: kq.soQuyetDinh ?? '' }))
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDialog
    v-model:open="open"
    :title="t('quyetDinh.form.ky')"
    :confirm-text="t('quyetDinh.hanhDong.ky')"
    :cancel-text="t('chung.huy')"
    :loading="dangLuu"
    @confirm="ky"
  >
    <div class="flex flex-col gap-3">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox
        v-model="form.soQuyetDinh" :label="t('quyetDinh.truong.soQuyetDinh')" required
        :maxlength="DO_DAI_QD.soQuyetDinh" :error="loi.soQuyetDinh"
      />
      <WinDatePicker v-model="form.ngayKy" :label="t('quyetDinh.truong.ngayKy')" required :error="loi.ngayKy" />
      <WinTextBox v-model="form.nguoiKy" :label="t('quyetDinh.truong.nguoiKy')" required :maxlength="DO_DAI_QD.nguoiKy" :error="loi.nguoiKy" />
      <WinTextBox
        v-model="form.chucVuNguoiKy" :label="t('quyetDinh.truong.chucVuNguoiKy')" required
        :maxlength="DO_DAI_QD.nguoiKy" :error="loi.chucVuNguoiKy"
      />
    </div>
  </WinDialog>
</template>
