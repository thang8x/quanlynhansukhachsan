<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Plus, Search, Stamp } from 'lucide-vue-next'
import { WinBadge, WinButton, WinComboBox, WinCursorPager, WinDataTable, WinInfoBar, WinTextBox } from '@/components/ui'
import {
  DS_LOAI_QUYET_DINH,
  KICH_THUOC_TRANG_QUYET_DINH,
  MAU_TRANG_THAI_QD,
  type DanhSachQuyetDinh,
} from '@/composables/useQuyetDinh'
import type { DanhSachQuyetDinhQuery, LoaiQuyetDinh } from '@/graphql/generated/graphql'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

type DongQuyetDinh = NonNullable<DanhSachQuyetDinhQuery['danhSachQuyetDinh']>['nodes'] extends
  | ReadonlyArray<infer T>
  | null
  | undefined
  ? T
  : never

/** Bảng quyết định + thanh công cụ lọc (05 §3.6). Trạng thái lọc nằm ở `ds` do view giữ (dùng chung giữa các tab). */
const props = defineProps<{ ds: DanhSachQuyetDinh; duocTao: boolean }>()
const emit = defineEmits<{ taoMoi: [] }>()
const { t } = useI18n()
const router = useRouter()

const luaChonLoai = computed<LuaChon<LoaiQuyetDinh>[]>(() =>
  DS_LOAI_QUYET_DINH.map((l) => ({ value: l, label: t(`quyetDinh.loai.${l}`) })),
)
const loaiLoc = computed({
  get: () => props.ds.loai.value,
  set: (v) => (props.ds.loai.value = v ?? null),
})

const cot = computed<TableColumn<DongQuyetDinh>[]>(() => [
  { key: 'soQuyetDinh', label: t('quyetDinh.cot.so'), width: '150px' },
  { key: 'loai', label: t('quyetDinh.cot.loai'), width: '150px' },
  { key: 'nhanVien', label: t('quyetDinh.cot.nhanVien') },
  { key: 'ngayHieuLuc', label: t('quyetDinh.cot.hieuLuc'), width: '130px', format: (v) => dinhDangNgay(v as string) },
  { key: 'trangThai', label: t('quyetDinh.cot.trangThai'), width: '190px' },
])

function moChiTiet(dong: DongQuyetDinh): void {
  void router.push({ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id: dong.id } })
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinDataTable
      :columns="cot"
      :rows="props.ds.danhSach.value"
      :row-key="(r) => r.id"
      :loading="props.ds.loading.value && props.ds.danhSach.value.length === 0"
      :caption="t('quyetDinh.tieuDe')"
      :empty-title="t('quyetDinh.rong')"
      :empty-description="t('quyetDinh.rongMoTa')"
      clickable
      @row-click="moChiTiet"
    >
      <template #toolbar>
        <WinTextBox
          v-model="props.ds.tuKhoa.value"
          type="search"
          :placeholder="t('quyetDinh.timKiem')"
          :aria-label="t('chung.timKiem')"
          :icon="Search"
          clearable
          class="w-72"
        />
        <WinComboBox
          v-model="loaiLoc"
          :options="luaChonLoai"
          :placeholder="t('quyetDinh.locLoai')"
          :aria-label="t('quyetDinh.locLoai')"
          clearable
          class="w-52"
        />
        <WinButton v-if="props.duocTao" variant="accent" :icon="Plus" class="ml-auto" @click="emit('taoMoi')">
          {{ t('quyetDinh.taoMoi') }}
        </WinButton>
      </template>
      <template #cell-soQuyetDinh="{ row }">
        <span v-if="row.soQuyetDinh" class="font-mono">{{ row.soQuyetDinh }}</span>
        <span v-else class="italic text-fg-muted">{{ t('quyetDinh.trangThai.NHAP') }}</span>
      </template>
      <template #cell-loai="{ row }">
        <span class="inline-flex items-center gap-1.5">
          <Stamp :size="14" :stroke-width="1.75" class="text-fg-muted" aria-hidden="true" />
          {{ t(`quyetDinh.loai.${row.loai}`) }}
        </span>
      </template>
      <template #cell-nhanVien="{ row }">
        <span class="flex flex-col">
          <span>{{ row.nhanVien.hoTen }} <span class="font-mono text-xs text-fg-muted">({{ row.nhanVien.maNhanVien }})</span></span>
          <span class="text-xs text-fg-muted">{{ row.nhanVien.tenBoPhan }}</span>
        </span>
      </template>
      <template #cell-trangThai="{ row }">
        <WinBadge :variant="MAU_TRANG_THAI_QD[row.trangThai]" dot>{{ t(`quyetDinh.trangThai.${row.trangThai}`) }}</WinBadge>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="props.ds.error.value" severity="error" :message="chuanHoaLoi(props.ds.error.value).message" />
    <WinCursorPager
      :trang="props.ds.trang.value"
      :kich-thuoc="KICH_THUOC_TRANG_QUYET_DINH"
      :so-dong="props.ds.danhSach.value.length"
      :tong-so="props.ds.tongSo.value"
      :co-trang-sau="props.ds.coTrangSau.value"
      :loading="props.ds.loading.value"
      :don-vi="t('quyetDinh.donVi')"
      @trang-sau="props.ds.trangSau"
      @trang-truoc="props.ds.trangTruoc"
    />
  </div>
</template>
