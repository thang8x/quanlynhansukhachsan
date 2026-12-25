<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ChartColumn, FilePlus, Search } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinCursorPager, WinDatePicker, WinInfoBar, WinTextBox } from '@/components/ui'
import BangPhieuOT from '@/components/don-tu/tang-ca/BangPhieuOT.vue'
import DrawerPhieuOT from '@/components/don-tu/tang-ca/DrawerPhieuOT.vue'
import { KICH_THUOC_TRANG_OT, useDanhSachPhieuOT } from '@/composables/usePhieuOT'
import { useQuyen } from '@/composables/useQuyen'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { TrangThaiDon } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Danh sách phiếu tăng ca (F4D.2 – module-4/05 §2 `don-tu.tang-ca`): lọc bộ phận / trạng thái / xác nhận giờ / khoảng ngày /
 * từ khóa, drawer tóm tắt. Phạm vi theo `DON.XEM` do backend lọc. Lập phiếu cần `DON.TAO` (bộ phận trở lên).
 */
const TRANG_THAI: TrangThaiDon[] = ['CHO_DUYET', 'CHO_GM_DUYET', 'DA_DUYET', 'TU_CHOI', 'DA_HUY']
const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const ds = useDanhSachPhieuOT()
const coLap = computed(() => coQuyen('DON.TAO', 'BO_PHAN'))
const { danhSach: dsBoPhan } = useCayBoPhan()
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
const luaChonTrangThai = computed<LuaChon<TrangThaiDon>[]>(() => TRANG_THAI.map((s) => ({ value: s, label: t(`donTu.trangThai.${s}`) })))
const luaChonXacNhan = computed<LuaChon<string>[]>(() => [
  { value: 'co', label: t('tangCa.danhSach.daXacNhan') }, { value: 'khong', label: t('tangCa.danhSach.chuaXacNhan') },
])
const xacNhan = computed<string | null>({
  get: () => (ds.daXacNhanGio.value == null ? null : ds.daXacNhanGio.value ? 'co' : 'khong'),
  set: (v) => (ds.daXacNhanGio.value = v == null ? null : v === 'co'),
})
const phieuChon = ref<number | null>(null)
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex flex-wrap items-end gap-3">
      <div class="flex max-w-3xl flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">{{ t('tangCa.danhSach.tieuDe') }}</h1>
        <p class="text-sm text-fg-muted">{{ t('tangCa.danhSach.moTa') }}</p>
      </div>
      <div class="ml-auto flex gap-2">
        <WinButton :icon="ChartColumn" @click="router.push({ name: 'don-tu.bao-cao-ot' })">{{ t('tangCa.danhSach.baoCao') }}</WinButton>
        <WinButton v-if="coLap" variant="accent" :icon="FilePlus" @click="router.push({ name: 'don-tu.tang-ca.tao' })">
          {{ t('tangCa.danhSach.lap') }}
        </WinButton>
      </div>
    </header>

    <BangPhieuOT
      :rows="ds.danhSach.value" :loading="ds.loading.value && ds.danhSach.value.length === 0" hien-nhan-vien
      :caption="t('tangCa.danhSach.tieuDe')" :empty-title="t('tangCa.danhSach.rong')" :empty-description="t('tangCa.danhSach.rongMoTa')"
      @row-click="phieuChon = $event.id"
    >
      <template #toolbar>
        <WinTextBox
          v-model="ds.tuKhoa.value" type="search" :placeholder="t('tangCa.danhSach.timKiem')" :aria-label="t('chung.timKiem')"
          :icon="Search" clearable class="w-56"
        />
        <WinComboBox
          v-model="ds.boPhanId.value" :options="luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
          :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-44"
        />
        <WinComboBox
          v-model="ds.trangThai.value" :options="luaChonTrangThai" :placeholder="t('donTu.danhSach.locTrangThai')"
          :aria-label="t('donTu.danhSach.locTrangThai')" clearable class="w-40"
        />
        <WinComboBox
          v-model="xacNhan" :options="luaChonXacNhan" :placeholder="t('tangCa.danhSach.locXacNhan')"
          :aria-label="t('tangCa.danhSach.locXacNhan')" clearable class="w-40"
        />
        <WinDatePicker v-model="ds.tuNgay.value" :aria-label="t('chung.tuNgay')" :placeholder="t('chung.tuNgay')" clearable class="w-40" />
        <WinDatePicker v-model="ds.denNgay.value" :aria-label="t('chung.denNgay')" :placeholder="t('chung.denNgay')" clearable class="w-40" />
      </template>
    </BangPhieuOT>
    <WinInfoBar v-if="ds.error.value" severity="error" :message="chuanHoaLoi(ds.error.value).message" />
    <WinCursorPager
      :trang="ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_OT" :so-dong="ds.danhSach.value.length" :tong-so="ds.tongSo.value"
      :co-trang-sau="ds.coTrangSau.value" :loading="ds.loading.value" :don-vi="t('tangCa.danhSach.donVi')"
      @trang-sau="ds.trangSau" @trang-truoc="ds.trangTruoc"
    />
    <DrawerPhieuOT :phieu-id="phieuChon" @dong="phieuChon = null" />
  </div>
</template>
