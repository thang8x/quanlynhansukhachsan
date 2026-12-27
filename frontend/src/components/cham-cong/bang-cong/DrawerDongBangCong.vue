<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Fingerprint } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDrawer } from '@/components/ui'
import type { DongBangCongFieldsFragment } from '@/graphql/generated/graphql'
import { BIEN_THE_DONG, NHOM_COT, soHoacCham } from '@/utils/bangCong'

/**
 * Chi tiết một dòng bảng công: số liệu theo nhóm + cảnh báo, liên kết sang chấm công ngày của bộ phận.
 * API 04 §2.4 chưa có truy vấn ngày công NV × tháng ⇒ drawer không liệt kê từng ngày (ghi nhận ở TIEN_DO §5d).
 */
const props = defineProps<{ dong: DongBangCongFieldsFragment; ngayCuoi: string }>()
const mo = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const router = useRouter()

function xemNgayCong(): void {
  void router.push({ name: 'cham-cong.ngay', query: { ngay: props.ngayCuoi } })
}
</script>

<template>
  <WinDrawer v-model:open="mo" :title="props.dong.hoTen" :subtitle="props.dong.maNhanVien" width="420px">
    <div class="flex flex-col gap-5">
      <WinBadge :variant="BIEN_THE_DONG[props.dong.trangThai]" class="self-start">
        {{ t(`bangCong.trangThaiDong.${props.dong.trangThai}`) }}
      </WinBadge>

      <section v-for="n in NHOM_COT" :key="n.khoa" class="flex flex-col gap-1">
        <h3 class="text-sm font-semibold text-fg">{{ t(`bangCong.nhom.${n.khoa}`) }}</h3>
        <dl class="grid grid-cols-2 gap-x-4 gap-y-1 text-sm">
          <template v-for="k in n.cot" :key="k">
            <dt class="text-fg-muted">{{ t(`bangCong.cot.${k}`) }}</dt>
            <dd class="text-right tabular-nums text-fg">{{ soHoacCham(props.dong[k]) }}</dd>
          </template>
        </dl>
      </section>

      <section class="flex flex-col gap-2">
        <h3 class="text-sm font-semibold text-fg">{{ t('bangCong.drawer.canhBao') }}</h3>
        <p v-if="!props.dong.canhBao.length" class="text-sm text-fg-muted">{{ t('bangCong.drawer.khongCanhBao') }}</p>
        <ul v-else class="flex flex-wrap gap-1.5">
          <li v-for="c in props.dong.canhBao" :key="c"><WinBadge variant="warning" dot>{{ t(`bangCong.canhBaoDong.${c}`) }}</WinBadge></li>
        </ul>
      </section>

      <p class="text-sm text-fg-muted">{{ t('bangCong.drawer.goiY') }}</p>
      <WinButton :icon="Fingerprint" class="self-start" @click="xemNgayCong">{{ t('bangCong.nut.xemNgayCong') }}</WinButton>
    </div>
  </WinDrawer>
</template>
