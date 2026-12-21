<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { UserCog } from 'lucide-vue-next'
import { WinButton, WinInfoBar } from '@/components/ui'
import { useGhiTaiKhoan } from '@/composables/useTaiKhoan'
import type { ChiTietQuyetDinhQuery } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

type GoiY = NonNullable<NonNullable<ChiTietQuyetDinhQuery['chiTietQuyetDinh']>['goiYGanVaiTro']>

/**
 * F2D.3: bổ nhiệm đã áp dụng có chức vụ gợi ý vai trò (VD Trưởng bộ phận → TBP) mà tài khoản NV chưa có.
 * Backend chỉ trả gợi ý khi người xem có TAI_KHOAN.QUAN_LY. Gán = giữ vai trò hiện tại + thêm vai trò gợi ý.
 */
const props = defineProps<{ goiY: GoiY }>()
const emit = defineEmits<{ daGan: [] }>()
const { t } = useI18n()
const { dangLuu, ganVaiTroAsync } = useGhiTaiKhoan()
const thongBao = useThongBaoStore()

async function gan(): Promise<void> {
  const g = props.goiY
  try {
    await ganVaiTroAsync(g.taiKhoanId, [...new Set([...g.vaiTroHienTaiIds, g.vaiTroId])])
    thongBao.thanhCong(t('thongBao.N4007', { vaiTro: g.tenVaiTro, taiKhoan: g.tenDangNhap }))
    emit('daGan')
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <WinInfoBar
    severity="warning"
    :title="t('quyetDinh.chiTiet.goiYVaiTro')"
    :message="t('thongBao.W4003', { vaiTro: props.goiY.tenVaiTro, taiKhoan: props.goiY.tenDangNhap })"
  >
    <div class="mt-2">
      <WinButton size="sm" :icon="UserCog" :loading="dangLuu" @click="gan">{{ t('quyetDinh.hanhDong.ganVaiTro') }}</WinButton>
    </div>
  </WinInfoBar>
</template>
