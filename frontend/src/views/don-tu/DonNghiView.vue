<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { CalendarDays, FilePlus, Search } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinCursorPager, WinDatePicker, WinInfoBar, WinTextBox } from '@/components/ui'
import BangDonNghi from '@/components/don-tu/don/BangDonNghi.vue'
import DrawerDon from '@/components/don-tu/don/DrawerDon.vue'
import { useLoaiNghi } from '@/composables/useCauHinhNghiPhep'
import { KICH_THUOC_TRANG_DON, useDanhSachDonNghi } from '@/composables/useDonNghi'
import { useQuyen } from '@/composables/useQuyen'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { TrangThaiDon } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Danh sách đơn nghỉ (F4C.2 – module-4/05 §2): lọc bộ phận / loại / trạng thái / khoảng ngày / từ khóa, drawer tóm tắt.
 * Phạm vi theo `DON.XEM` do backend lọc. Đơn hộ chỉ hiện với `DON.TAO` toàn khách sạn (HR).
 */
const TRANG_THAI: TrangThaiDon[] = ['CHO_DUYET', 'CHO_GM_DUYET', 'DA_DUYET', 'TU_CHOI', 'DA_HUY']
const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const ds = useDanhSachDonNghi()
const coDonHo = computed(() => coQuyen('DON.TAO', 'TOAN_KHACH_SAN'))
const { danhSach: dsBoPhan } = useCayBoPhan()
const { danhSach: dsLoai } = useLoaiNghi(true)
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
const luaChonLoai = computed<LuaChon<number>[]>(() => dsLoai.value.map((l) => ({ value: l.id, label: l.ten })))
const luaChonTrangThai = computed<LuaChon<TrangThaiDon>[]>(() => TRANG_THAI.map((s) => ({ value: s, label: t(`donTu.trangThai.${s}`) })))
const donChon = ref<number | null>(null)
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex flex-wrap items-end gap-3">
      <div class="flex max-w-3xl flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">{{ t('donTu.danhSach.tieuDe') }}</h1>
        <p class="text-sm text-fg-muted">{{ t('donTu.danhSach.moTa') }}</p>
      </div>
      <div class="ml-auto flex gap-2">
        <WinButton :icon="CalendarDays" @click="router.push({ name: 'don-tu.lich-nghi' })">{{ t('donTu.lich.tieuDe') }}</WinButton>
        <WinButton v-if="coDonHo" variant="accent" :icon="FilePlus" @click="router.push({ name: 'don-tu.nghi-phep.tao' })">
          {{ t('donTu.danhSach.guiHo') }}
        </WinButton>
      </div>
    </header>

    <BangDonNghi
      :rows="ds.danhSach.value" :loading="ds.loading.value && ds.danhSach.value.length === 0" hien-nhan-vien
      :caption="t('donTu.danhSach.tieuDe')" :empty-title="t('donTu.danhSach.rong')" :empty-description="t('donTu.danhSach.rongMoTa')"
      @row-click="donChon = $event.id"
    >
      <template #toolbar>
        <WinTextBox
          v-model="ds.tuKhoa.value" type="search" :placeholder="t('donTu.danhSach.timKiem')" :aria-label="t('chung.timKiem')"
          :icon="Search" clearable class="w-56"
        />
        <WinComboBox
          v-model="ds.boPhanId.value" :options="luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
          :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-44"
        />
        <WinComboBox
          v-model="ds.loaiNghiPhepId.value" :options="luaChonLoai" :placeholder="t('donTu.danhSach.locLoai')"
          :aria-label="t('donTu.danhSach.locLoai')" clearable class="w-44"
        />
        <WinComboBox
          v-model="ds.trangThai.value" :options="luaChonTrangThai" :placeholder="t('donTu.danhSach.locTrangThai')"
          :aria-label="t('donTu.danhSach.locTrangThai')" clearable class="w-40"
        />
        <WinDatePicker v-model="ds.tuNgay.value" :aria-label="t('chung.tuNgay')" :placeholder="t('chung.tuNgay')" clearable class="w-40" />
        <WinDatePicker v-model="ds.denNgay.value" :aria-label="t('chung.denNgay')" :placeholder="t('chung.denNgay')" clearable class="w-40" />
      </template>
    </BangDonNghi>
    <WinInfoBar v-if="ds.error.value" severity="error" :message="chuanHoaLoi(ds.error.value).message" />
    <WinCursorPager
      :trang="ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_DON" :so-dong="ds.danhSach.value.length" :tong-so="ds.tongSo.value"
      :co-trang-sau="ds.coTrangSau.value" :loading="ds.loading.value" :don-vi="t('donTu.danhSach.donVi')"
      @trang-sau="ds.trangSau" @trang-truoc="ds.trangTruoc"
    />
    <DrawerDon :don-id="donChon" @dong="donChon = null" />
  </div>
</template>
