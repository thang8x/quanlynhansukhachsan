<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Calculator, FileDown, RefreshCw } from 'lucide-vue-next'
import { WinButton, WinDialog } from '@/components/ui'
import { useTinhLuong, useXuatBangLuong } from '@/composables/useBangLuong'
import type { BangLuongFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { giayTuMs } from '@/utils/bangLuong'
import { dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Thanh hành động bảng lương (module-6/05 §1, §3.2): chỉ hiện hành động backend cho phép.
 * Tính lần đầu khi kỳ đã chốt công + có quyền; tính lại (bảng Nháp) xác nhận Q9001. Chặn gửi lặp khi đang tính;
 * W9001 (đang có người tính) hiện dạng cảnh báo. Trình / duyệt / khóa thuộc đợt 6C.
 */
const props = defineProps<{ kyLuongId: number; bang: BangLuongFieldsFragment | null; daChotCong: boolean; coQuyenTinh: boolean }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { tinhAsync, dangTinh } = useTinhLuong()
const xuat = useXuatBangLuong()
const dangXuat = ref(false)
const moXacNhan = ref(false)

const coTheTinh = computed(() => props.bang
  ? props.bang.hanhDongDuocPhep.includes('TINH')
  : props.daChotCong && props.coQuyenTinh)

function bamTinh(): void {
  if (props.bang) moXacNhan.value = true
  else void tinh()
}

async function tinh(): Promise<void> {
  if (dangTinh.value) return
  try {
    const kq = await tinhAsync(props.kyLuongId, props.bang?.rowVersion ?? null)
    thongBao.thanhCong(t('thongBao.N9001', { soNhanVien: dinhDangSo(kq.soNhanVien), thoiGian: dinhDangSo(giayTuMs(kq.thoiGianMs)) }))
  } catch (e) {
    const loi = chuanHoaLoi(e)
    if (loi.maThongBao?.startsWith('W')) thongBao.canhBao(loi.message)
    else thongBao.loi(loi.message)
  } finally {
    moXacNhan.value = false
  }
}

async function xuatExcel(): Promise<void> {
  dangXuat.value = true
  try { await xuat(props.kyLuongId) } catch (e) { thongBao.loi(chuanHoaLoi(e).message) } finally { dangXuat.value = false }
}
</script>

<template>
  <div class="flex flex-wrap items-center gap-2">
    <WinButton
      v-if="coTheTinh" variant="accent" :icon="bang ? RefreshCw : Calculator" :loading="dangTinh" :disabled="dangTinh" @click="bamTinh"
    >
      {{ dangTinh ? t('bangLuong.hanhDong.dangTinh') : bang ? t('bangLuong.hanhDong.tinhLai') : t('bangLuong.hanhDong.tinh') }}
    </WinButton>
    <WinButton v-if="bang" :icon="FileDown" :loading="dangXuat" :disabled="dangXuat" @click="xuatExcel">
      {{ t('bangLuong.hanhDong.xuat') }}
    </WinButton>
    <WinDialog
      v-model:open="moXacNhan" :title="t('bangLuong.hanhDong.xacNhanTinhLai')" :message="t('thongBao.Q9001')"
      :confirm-text="t('bangLuong.hanhDong.tinhLai')" :cancel-text="t('chung.huy')" :loading="dangTinh" @confirm="tinh"
    />
  </div>
</template>
