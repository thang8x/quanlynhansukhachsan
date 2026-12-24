<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Pencil } from 'lucide-vue-next'
import { WinButton, WinCard, WinInfoBar, WinSkeleton } from '@/components/ui'
import { useThongTinDonVi } from '@/composables/useCauHinhHopDong'
import { useQuyen } from '@/composables/useQuyen'
import type { ThongTinDonViFieldsFragment } from '@/graphql/generated/graphql'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Thông tin đơn vị" (FR-DV-01) – chỉ xem; "Sửa" mở trang riêng (quyền `CAU_HINH.SUA_HE_THONG`). */
type Truong = Exclude<keyof ThongTinDonViFieldsFragment, '__typename' | 'rowVersion'>

const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const duocSua = computed(() => coQuyen('CAU_HINH.SUA_HE_THONG'))
const { donVi, loading, error } = useThongTinDonVi()

const NHOM: { khoa: 'phapNhan' | 'lienHe' | 'hopDong'; truong: Truong[] }[] = [
  { khoa: 'phapNhan', truong: ['tenPhapNhan', 'tenVietTat', 'maSoThue', 'diaChi'] },
  { khoa: 'lienHe', truong: ['dienThoai', 'email', 'soTaiKhoan', 'nganHang'] },
  { khoa: 'hopDong', truong: ['vung', 'diaDiemLamViecMacDinh', 'thoiGioLamViecBo', 'thoiGioLamViecXoayCa'] },
]

function giaTri(k: Truong): string {
  const v = donVi.value?.[k]
  if (k === 'vung' && v) return t(`hopDong.vung.${v}`)
  return v ? String(v) : t('chung.khongCo')
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="loading && !donVi" class="h-48 w-full" />
    <template v-else-if="donVi">
      <WinInfoBar v-if="!donVi.tenPhapNhan" severity="warning" :message="t('hopDong.donVi.chuaCauHinh')" />
      <div v-if="duocSua" class="flex justify-end">
        <WinButton :icon="Pencil" @click="router.push({ name: 'nhan-su.hop-dong.cau-hinh.don-vi.sua' })">
          {{ t('hopDong.donVi.form.sua') }}
        </WinButton>
      </div>
      <div class="grid gap-4 lg:grid-cols-3">
        <WinCard v-for="n in NHOM" :key="n.khoa" :title="t(`hopDong.donVi.nhom.${n.khoa}`)">
          <dl class="flex flex-col gap-3">
            <div v-for="k in n.truong" :key="k">
              <dt class="text-xs text-fg-muted">{{ t(`hopDong.donVi.truong.${k}`) }}</dt>
              <dd class="text-sm text-fg" :class="{ 'tabular-nums': k === 'maSoThue' || k === 'soTaiKhoan' }">{{ giaTri(k) }}</dd>
            </div>
          </dl>
        </WinCard>
      </div>
    </template>
  </div>
</template>
