<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { ChevronLeft, ChevronRight, Lock, Pencil, Plus, Trash2 } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDialog, WinInfoBar } from '@/components/ui'
import { useGhiCauHinhNghiPhep, useNgayLe } from '@/composables/useCauHinhNghiPhep'
import type { NgayLeFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { thuCuaNgay } from '@/utils/formNghiPhep'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Ngày lễ" (FR-CH-01, module-4/05 §3.9): chọn năm (`?nam=`), bảng ngày lễ; lễ theo luật rơi vào T7 / CN có
 * gợi ý W7008 "Thêm nghỉ bù" một chạm. Ngày thuộc kỳ đã chốt khóa sửa / xóa (BE trả E7005 nếu vẫn gọi).
 */
type NgayLe = NgayLeFieldsFragment

const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const ghi = useGhiCauHinhNghiPhep()

const nam = computed({
  get: () => {
    const q = Number(route.query.nam)
    return Number.isInteger(q) && q >= 2000 && q <= 2100 ? q : new Date().getFullYear()
  },
  set: (v: number) => { void router.replace({ query: { ...route.query, nam: String(v) } }) },
})
const { danhSach, loading, error } = useNgayLe(nam)
const tapNgay = computed(() => new Set(danhSach.value.map((x) => x.ngay)))
const thu = (ngay: string) => t(`nghiPhep.thu.${thuCuaNgay(ngay)}`)

const COT = computed<TableColumn<NgayLe>[]>(() => [
  { key: 'ngay', label: t('nghiPhep.ngayLe.cot.ngay'), width: '130px', format: (v) => dinhDangNgay(v as string) },
  { key: 'thu', label: t('nghiPhep.ngayLe.cot.thu'), width: '70px' },
  { key: 'ten', label: t('nghiPhep.ngayLe.cot.ten') },
  { key: 'loai', label: t('nghiPhep.ngayLe.cot.loai'), width: '240px' },
  { key: 'id', label: t('nghiPhep.thaoTac'), align: 'right', width: '280px' },
])

const canXoa = ref<NgayLe | null>(null)
const moXoa = computed({ get: () => canXoa.value !== null, set: (v: boolean) => { if (!v) canXoa.value = null } })

/** Gợi ý chỉ hiện khi ngày nghỉ bù chưa có trong lịch. */
const goiY = (x: NgayLe) => (x.goiYNgayNghiBu && !tapNgay.value.has(x.goiYNgayNghiBu) ? x.goiYNgayNghiBu : null)

async function themNghiBu(x: NgayLe, ngay: string): Promise<void> {
  try {
    await ghi.taoNgayLeAsync({ ngay, ten: t('nghiPhep.ngayLe.tenNghiBu', { ten: x.ten }), loai: 'NGHI_BU_LE' })
    thongBao.thanhCong(t('thongBao.N7011', { ngay: dinhDangNgay(ngay) }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

async function xoa(x: NgayLe): Promise<void> {
  try {
    await ghi.xoaNgayLeAsync(x.id, x.rowVersion)
    thongBao.thanhCong(t('thongBao.N7021', { ngay: dinhDangNgay(x.ngay) }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    canXoa.value = null
  }
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" :caption="t('nghiPhep.cauHinh.tab.ngayLe')"
    :empty-title="t('nghiPhep.ngayLe.rong', { nam })"
  >
    <template #toolbar>
      <div class="flex items-center gap-1" role="group" :aria-label="t('nghiPhep.ngayLe.nam')">
        <WinButton variant="subtle" size="sm" icon-only :icon="ChevronLeft" :aria-label="String(nam - 1)" @click="nam = nam - 1" />
        <span class="min-w-14 text-center text-sm font-semibold tabular-nums text-fg">{{ nam }}</span>
        <WinButton variant="subtle" size="sm" icon-only :icon="ChevronRight" :aria-label="String(nam + 1)" @click="nam = nam + 1" />
      </div>
      <span class="hidden text-sm text-fg-muted lg:inline">{{ t('nghiPhep.ngayLe.tomTat') }}</span>
      <WinButton
        variant="accent" :icon="Plus" class="ml-auto"
        @click="router.push({ name: 'don-tu.cau-hinh.ngay-le.tao', query: { nam: String(nam) } })"
      >
        {{ t('nghiPhep.ngayLe.them') }}
      </WinButton>
    </template>
    <template #cell-thu="{ row }">
      <span :class="thuCuaNgay(row.ngay) % 6 === 0 ? 'font-semibold text-warning-fg' : ''">{{ thu(row.ngay) }}</span>
    </template>
    <template #cell-loai="{ row }">
      <WinBadge :variant="row.loai === 'THEO_LUAT' ? 'accent' : row.loai === 'CONG_TY' ? 'brass' : 'info'">
        {{ t(`nghiPhep.loaiNgayLe.${row.loai}`) }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <div class="flex items-center justify-end gap-1">
        <WinButton
          v-if="goiY(row)" variant="subtle" size="sm" :icon="Plus" :disabled="ghi.dangLuu.value"
          :title="t('thongBao.W7008', { ngay: dinhDangNgay(goiY(row) ?? '') })" @click="themNghiBu(row, goiY(row) ?? '')"
        >
          {{ t('nghiPhep.ngayLe.themNghiBu', { thu: thu(goiY(row) ?? row.ngay), ngay: dinhDangNgay(goiY(row) ?? '') }) }}
        </WinButton>
        <WinBadge v-if="row.daChot" :icon="Lock">{{ t('nghiPhep.ngayLe.daChot') }}</WinBadge>
        <template v-else>
          <WinButton
            variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
            @click="router.push({ name: 'don-tu.cau-hinh.ngay-le.sua', params: { id: row.id }, query: { nam: String(nam) } })"
          />
          <WinButton
            variant="subtle" size="sm" icon-only :icon="Trash2" :aria-label="t('nghiPhep.xoa')" :title="t('nghiPhep.xoa')"
            @click="canXoa = row"
          />
        </template>
      </div>
    </template>
  </WinDataTable>

  <WinDialog
    v-model:open="moXoa" :title="t('nghiPhep.ngayLe.tieuDeXoa')"
    :message="t('thongBao.Q7007', { ngay: canXoa ? dinhDangNgay(canXoa.ngay) : '' })"
    tone="danger" :confirm-text="t('nghiPhep.xoa')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value"
    @confirm="canXoa && xoa(canXoa)"
  />
</template>
