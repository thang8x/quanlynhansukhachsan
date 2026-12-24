<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { CircleCheckBig, FilePen, FileText, KeyRound, UserRound } from 'lucide-vue-next'
import { WinButton, WinModal } from '@/components/ui'
import { useQuyen } from '@/composables/useQuyen'
import type { TiepNhanUngVienMutation } from '@/graphql/generated/graphql'

type KetQua = NonNullable<NonNullable<TiepNhanUngVienMutation['tiepNhanUngVien']>['ketQua']>

/** Kết quả tiếp nhận (05 §3.8): mở hồ sơ NV, mở QĐ tiếp nhận nháp, HĐ thử việc nháp (3D), tạo / mở lại tài khoản (khi có quyền). */
const props = defineProps<{ ketQua: KetQua | null }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const { coQuyen } = useQuyen()
</script>

<template>
  <WinModal v-model:open="open" size="sm">
    <template #header>
      <div class="flex items-center gap-3">
        <CircleCheckBig :size="24" :stroke-width="1.75" class="text-success-fg" aria-hidden="true" />
        <h2 class="text-xl font-semibold text-fg">{{ t('tuyenDung.tiepNhan.ketQua.tieuDe') }}</h2>
      </div>
    </template>
    <div v-if="props.ketQua" class="flex flex-col gap-3">
      <p class="text-fg">
        {{ t('thongBao.N5018', { ma: props.ketQua.nhanVien.maNhanVien }) }}
        <template v-if="props.ketQua.laTaiTuyen"> {{ t('tuyenDung.tiepNhan.ketQua.taiTuyen', { ma: props.ketQua.nhanVien.maNhanVien }) }}</template>
      </p>
      <nav class="flex flex-col gap-1">
        <RouterLink :to="{ name: 'nhan-su.nhan-vien.chi-tiet', params: { id: props.ketQua.nhanVien.id } }" class="flex items-center gap-2 rounded px-2 py-1.5 text-accent hover:bg-subtle-hover">
          <UserRound :size="16" :stroke-width="1.75" aria-hidden="true" />{{ t('tuyenDung.tiepNhan.ketQua.moNhanVien') }}
        </RouterLink>
        <RouterLink :to="{ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id: props.ketQua.quyetDinhTiepNhanId } }" class="flex items-center gap-2 rounded px-2 py-1.5 text-accent hover:bg-subtle-hover">
          <FileText :size="16" :stroke-width="1.75" aria-hidden="true" />{{ t('tuyenDung.tiepNhan.ketQua.moQuyetDinh') }}
        </RouterLink>
        <RouterLink
          v-if="props.ketQua.hopDongNhapId && coQuyen('HOP_DONG.QUAN_LY')"
          :to="{ name: 'nhan-su.hop-dong.sua', params: { id: props.ketQua.hopDongNhapId } }"
          class="flex items-center gap-2 rounded px-2 py-1.5 text-accent hover:bg-subtle-hover"
        >
          <FilePen :size="16" :stroke-width="1.75" aria-hidden="true" />
          {{ t('phuLuc.tiepNhan.hopDongNhap', { so: props.ketQua.hopDongNhap?.soHopDong ?? '' }) }}
        </RouterLink>
        <RouterLink
          v-if="coQuyen('TAI_KHOAN.QUAN_LY') && (props.ketQua.goiYTaoTaiKhoan || props.ketQua.taiKhoanCanMoLaiId)"
          :to="{ name: 'he-thong.tai-khoan' }" class="flex items-center gap-2 rounded px-2 py-1.5 text-accent hover:bg-subtle-hover"
        >
          <KeyRound :size="16" :stroke-width="1.75" aria-hidden="true" />
          {{ t(props.ketQua.taiKhoanCanMoLaiId ? 'tuyenDung.tiepNhan.ketQua.moLaiTaiKhoan' : 'tuyenDung.tiepNhan.ketQua.taoTaiKhoan') }}
        </RouterLink>
      </nav>
    </div>
    <template #footer>
      <WinButton @click="open = false">{{ t('chung.dong') }}</WinButton>
    </template>
  </WinModal>
</template>
