<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinCard } from '@/components/ui'
import type { ChiTietPhieuNhuCauQuery } from '@/graphql/generated/graphql'

type Phieu = NonNullable<ChiTietPhieuNhuCauQuery['chiTietPhieuNhuCauTuyenDung']>

/** Căn cứ thẩm định (chỉ HR / GM) + ứng viên theo bước của phiếu – thanh ngang tỉ lệ theo bước nhiều nhất. */
const props = defineProps<{ phieu: Phieu }>()
const { t } = useI18n()

const buoc = computed(() => {
  const d = props.phieu.tienDo
  const ds = [
    { ma: 'MOI', so: d.soMoi }, { ma: 'SANG_LOC', so: d.soSangLoc }, { ma: 'PHONG_VAN', so: d.soPhongVan },
    { ma: 'DE_NGHI', so: d.soDeNghi }, { ma: 'NHAN_VIEC', so: d.soNhanViec }, { ma: 'KHONG_TUYEN', so: d.soKhongTuyen },
  ]
  const lonNhat = Math.max(1, ...ds.map((x) => x.so))
  return ds.map((x) => ({ ...x, rong: `${(x.so / lonNhat) * 100}%` }))
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <WinCard v-if="props.phieu.thongTinThamDinh" :title="t('tuyenDung.phieu.chiTiet.thamDinh')">
      <dl class="grid grid-cols-3 gap-3">
        <div v-for="(so, khoa) in { soDangLam: props.phieu.thongTinThamDinh.soDangLam, soDangTuyen: props.phieu.thongTinThamDinh.soDangTuyenPhieuKhac, soSapNghi: props.phieu.thongTinThamDinh.soSapNghi }" :key="khoa">
          <dt class="text-xs text-fg-muted">{{ t(`tuyenDung.phieu.chiTiet.${khoa}`) }}</dt>
          <dd class="text-2xl font-semibold tabular-nums" :class="khoa === 'soSapNghi' && so > 0 ? 'text-warning-fg' : 'text-fg'">{{ so }}</dd>
        </div>
      </dl>
    </WinCard>
    <WinCard :title="t('tuyenDung.phieu.chiTiet.pheu')">
      <ul class="flex flex-col gap-2">
        <li v-for="b in buoc" :key="b.ma" class="grid grid-cols-[7rem_1fr_2rem] items-center gap-2 text-sm">
          <span class="truncate text-fg-muted">{{ t(`tuyenDung.enum.trangThaiHoSo.${b.ma}`) }}</span>
          <span class="h-2 rounded-full bg-subtle-hover">
            <span class="block h-full rounded-full" :class="b.ma === 'KHONG_TUYEN' ? 'bg-stroke-strong' : 'bg-accent'" :style="{ width: b.rong }" />
          </span>
          <span class="text-right tabular-nums text-fg">{{ b.so }}</span>
        </li>
      </ul>
    </WinCard>
  </div>
</template>
