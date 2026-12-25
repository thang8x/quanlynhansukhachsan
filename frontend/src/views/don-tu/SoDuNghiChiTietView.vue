<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { ArrowLeft, SlidersHorizontal } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinInfoBar, WinSkeleton } from '@/components/ui'
import BangButToan from '@/components/don-tu/so-du/BangButToan.vue'
import TheSoDu from '@/components/don-tu/so-du/TheSoDu.vue'
import { useQuyen } from '@/composables/useQuyen'
import { useSoDuNhanVien } from '@/composables/useSoDuNghi'
import type { LuaChon } from '@/types/ui'
import { sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Chi tiết số dư một NV (module-4/05 §3.6): thẻ số dư theo năm + sổ bút toán; HR có nút điều chỉnh. */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()
const homNay = sangLocalDate(new Date())
const namHienTai = Number(homNay.slice(0, 4))
const namQuery = Number(route.query.nam)
const nam = ref<number>(Number.isInteger(namQuery) && namQuery >= 2000 ? namQuery : namHienTai)
const { soDu, loading, error } = useSoDuNhanVien(() => props.id, nam)

const luaChonNam = computed<LuaChon<number>[]>(() =>
  [namHienTai + 1, namHienTai, namHienTai - 1, namHienTai - 2].map((n) => ({ value: n, label: t('soDu.danhSach.namGiaTri', { nam: n }) })))
const namChon = computed({ get: () => nam.value, set: (v) => (nam.value = v ?? namHienTai) })
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="router.push({ name: 'don-tu.so-du' })">
        {{ t('soDu.chiTiet.quayLai') }}
      </WinButton>
    </div>
    <header class="flex flex-wrap items-end gap-3">
      <div class="flex min-w-0 flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">
          {{ t('soDu.chiTiet.tieuDe', { ten: soDu?.nhanVien.hoTen ?? '' }) }}
        </h1>
        <p v-if="soDu" class="text-sm text-fg-muted">
          <span class="font-mono">{{ soDu.nhanVien.maNhanVien }}</span> · {{ soDu.nhanVien.tenBoPhan }} · {{ soDu.nhanVien.tenChucDanh }}
        </p>
      </div>
      <WinComboBox v-model="namChon" :options="luaChonNam" :aria-label="t('soDu.danhSach.nam')" class="ml-auto w-40" />
      <WinButton
        v-if="coQuyen('PHEP.QUAN_LY')" :icon="SlidersHorizontal"
        @click="router.push({ name: 'don-tu.so-du.dieu-chinh', query: { nv: props.id } })"
      >
        {{ t('soDu.danhSach.dieuChinh') }}
      </WinButton>
    </header>

    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="loading && !soDu" class="h-40 w-full" />
    <TheSoDu v-else-if="soDu" :so-du="soDu" :hom-nay="homNay" />
    <BangButToan v-if="!error" :nhan-vien-id="props.id" :nam-hien-tai="namHienTai" />
  </div>
</template>
