<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { Save } from 'lucide-vue-next'
import { WinBadge, WinButton, WinNumberBox } from '@/components/ui'
import LuoiHeSoHieuQua from '@/components/luong/ky/LuoiHeSoHieuQua.vue'
import { useGhiBienDongLuong } from '@/composables/useBienDongLuong'
import type { KyLuongLuongFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { docQuySvc } from '@/utils/formLuong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Quỹ SVC & hệ số HQ" (FR-BD-05/06, module-6/05 §3.5): hình thức chi SVC theo tham số ngày cuối kỳ (CR-M6-01),
 * quỹ service charge của kỳ (số nguyên ≥ 0) và lưới hệ số lương hiệu quả.
 */
const props = defineProps<{ ky: KyLuongLuongFieldsFragment; choPhepNhap: boolean }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiBienDongLuong()

const quy = ref('')
const loi = ref<string>()
watch(() => props.ky.quyServiceCharge, (v) => { quy.value = String(v ?? 0) }, { immediate: true })

async function luuQuy(): Promise<void> {
  const so = docQuySvc(quy.value)
  if (so === null) {
    loi.value = t('thongBao.E9028')
    return
  }
  loi.value = undefined
  try {
    await ghi.luuQuySvcAsync(props.ky.id, so, props.ky.rowVersion)
    thongBao.thanhCong(t('thongBao.N9016'))
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <div class="flex flex-col gap-6">
    <section class="flex flex-col gap-3 rounded-lg border border-stroke bg-card p-4 shadow-card">
      <div class="flex flex-wrap items-center gap-3">
        <h2 class="text-base font-semibold text-fg">{{ t('luong.svc.tieuDe') }}</h2>
        <span class="text-sm text-fg-muted">{{ t('luong.svc.hinhThuc') }}</span>
        <WinBadge variant="brass" size="sm">{{ t(`luong.hinhThucSvc.${ky.hinhThucChiSVC}`) }}</WinBadge>
        <RouterLink :to="{ name: 'luong.cau-hinh', query: { tab: 'tham-so' } }" class="ml-auto text-sm text-accent hover:underline">
          {{ t('luong.svc.xemThamSo') }}
        </RouterLink>
      </div>
      <p class="max-w-3xl text-sm text-fg-muted">{{ t('luong.svc.moTa') }}</p>
      <form class="flex flex-wrap items-start gap-2" novalidate @submit.prevent="luuQuy">
        <WinNumberBox
          v-model="quy" :label="t('luong.svc.quy')" :suffix="t('chung.donVi.tien')" :error="loi" :disabled="!choPhepNhap" class="w-72"
        />
        <WinButton
          v-if="choPhepNhap" variant="accent" :icon="Save" class="mt-6" :loading="ghi.dangLuu.value" @click="luuQuy"
        >
          {{ t('luong.svc.luu') }}
        </WinButton>
      </form>
    </section>
    <LuoiHeSoHieuQua :ky-luong-id="ky.id" :cho-phep-nhap="choPhepNhap" />
  </div>
</template>
