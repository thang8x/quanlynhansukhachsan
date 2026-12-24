<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Plus, Trash2 } from 'lucide-vue-next'
import { WinButton, WinCard, WinComboBox, WinDatePicker, WinInfoBar, WinNumberBox, WinSkeleton, WinTextArea } from '@/components/ui'
import type { LoaiPhuCapFieldsFragment, LuongApDungFieldsFragment } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay, dinhDangPhanTram, dinhDangTien } from '@/utils/dinhDang'
import type { TraLoaiPhuCap } from '@/utils/formHopDong'
import { DO_DAI_PHU_LUC, type FormPhuLuc, type TruongPhuLuc } from '@/utils/formPhuLuc'

/**
 * Nội dung form phụ lục (05 §3.11): ngày, lương (cột "Đang áp dụng" = lương tại ngày hiệu lực − 1, ô trống = giữ nguyên),
 * phụ cấp thay đổi (mức 0 = bỏ), nội dung khác. Không có ô chức danh (Q-3D-07).
 */
const props = defineProps<{
  loi: Partial<Record<TruongPhuLuc, string>>
  apDung: LuongApDungFieldsFragment | null
  dangTaiApDung: boolean
  /** Ngày của mức "Đang áp dụng" (ngày hiệu lực − 1); rỗng khi chưa chọn ngày hiệu lực. */
  ngayApDung: string
  dsLoaiPhuCap: readonly LoaiPhuCapFieldsFragment[]
  traLoai: TraLoaiPhuCap
  /** Giới hạn ngày hiệu lực theo thời hạn HĐ (backend kiểm lại – E6019). */
  ngayMin?: string
  ngayMax?: string
}>()
const form = defineModel<FormPhuLuc>('form', { required: true })
const { t } = useI18n()
const ten = (k: string) => t(`phuLuc.truong.${k}`)
const donVi = computed(() => t('chung.donVi.tien'))

const mucTien = (v: number | null | undefined) => (v === null || v === undefined ? t('phuLuc.lap.chuaCo') : dinhDangTien(v))
const dongLuong = computed(() => ([
  { k: 'luongCoBanMoi', cu: props.apDung?.luongCoBan },
  { k: 'luongHieuQuaMoi', cu: props.apDung?.luongHieuQua },
  { k: 'luongDongBaoHiemMoi', cu: props.apDung?.luongDongBaoHiem },
] as const))

/** Mức phụ cấp đang áp dụng của một loại (tỷ lệ lưu theo %, hiển thị qua dinhDangPhanTram cần phân số). */
function mucPhuCapHienTai(loaiId: number | null): string {
  const p = props.apDung?.phuCap.find((x) => x.loaiPhuCapId === loaiId)
  if (!p) return t('phuLuc.lap.chuaCo')
  return p.tyLe !== null && p.tyLe !== undefined ? dinhDangPhanTram(p.tyLe / 100) : mucTien(p.soTien)
}
function luaChonPhuCap(chiSo: number): LuaChon<number>[] {
  const dangChon = new Set(form.value.phuCap.filter((_, i) => i !== chiSo).map((p) => p.loaiPhuCapId))
  const cuaDong = form.value.phuCap[chiSo]?.loaiPhuCapId
  return props.dsLoaiPhuCap
    .filter((l) => l.dangHoatDong || l.id === cuaDong)
    .map((l) => ({ value: l.id, label: l.ten, disabled: dangChon.has(l.id), moTa: t(`hopDong.lap.moiKy.${l.cachTinh}`) }))
}
const laTyLe = (loaiId: number | null) => loaiId !== null && props.traLoai(loaiId)?.donViTinh === 'TY_LE'
const themPhuCap = () => form.value.phuCap.push({ loaiPhuCapId: null, giaTri: '' })
const xoaPhuCap = (i: number) => form.value.phuCap.splice(i, 1)
</script>

<template>
  <WinCard>
    <div class="flex flex-col gap-4">
      <h2 class="text-base font-semibold text-fg">{{ t('phuLuc.lap.nhom.ngay') }}</h2>
      <div class="grid gap-4 sm:grid-cols-2">
        <WinDatePicker v-model="form.ngayKy" :label="ten('ngayKy')" required :error="props.loi.ngayKy" />
        <WinDatePicker
          v-model="form.ngayHieuLuc" :label="ten('ngayHieuLuc')" required :min="props.ngayMin" :max="props.ngayMax"
          :error="props.loi.ngayHieuLuc"
        />
      </div>

      <div class="flex flex-wrap items-baseline justify-between gap-2 pt-2">
        <h2 class="text-base font-semibold text-fg">{{ t('phuLuc.lap.nhom.luong') }}</h2>
        <span v-if="props.ngayApDung" class="text-xs text-fg-muted">
          {{ t('phuLuc.lap.mucTai', { ngay: dinhDangNgay(props.ngayApDung) }) }}
        </span>
      </div>
      <WinSkeleton v-if="props.dangTaiApDung && !props.apDung" class="h-24 w-full" />
      <WinInfoBar v-else-if="props.ngayApDung && !props.apDung" severity="warning" :message="t('phuLuc.lap.chuaCoMuc')" />
      <div class="flex flex-col gap-3">
        <div
          v-for="d in dongLuong" :key="d.k"
          class="grid items-start gap-3 sm:grid-cols-[minmax(0,10rem)_minmax(0,1fr)]"
        >
          <div class="flex flex-col gap-0.5 sm:pt-6">
            <span class="text-xs text-fg-muted">{{ t('phuLuc.lap.dangApDung') }}</span>
            <span class="text-sm tabular-nums text-fg">{{ mucTien(d.cu) }}</span>
          </div>
          <WinNumberBox
            v-model="form[d.k]" :label="ten(d.k)" :suffix="donVi" :min="0" :placeholder="t('phuLuc.lap.giuNguyen')"
            :error="props.loi[d.k]"
          />
        </div>
      </div>

      <h2 class="pt-2 text-base font-semibold text-fg">{{ t('phuLuc.lap.nhom.phuCap') }}</h2>
      <WinInfoBar v-if="props.loi.phuCap" severity="error" :message="props.loi.phuCap" />
      <p v-if="!form.phuCap.length" class="text-sm text-fg-muted">{{ t('phuLuc.lap.khongPhuCap') }}</p>
      <ul v-else class="flex flex-col gap-3">
        <li v-for="(p, i) in form.phuCap" :key="i" class="grid items-start gap-3 sm:grid-cols-[minmax(0,1fr)_14rem_auto]">
          <WinComboBox v-model="p.loaiPhuCapId" :options="luaChonPhuCap(i)" :label="t('phuLuc.lap.chonLoai')" required />
          <WinNumberBox
            v-model="p.giaTri" :label="t('phuLuc.lap.giaTriMoi')" :suffix="laTyLe(p.loaiPhuCapId) ? '%' : donVi"
            :decimals="laTyLe(p.loaiPhuCapId) ? 2 : undefined" :min="0" required
            :hint="p.loaiPhuCapId !== null ? t('phuLuc.lap.mucHienTai', { muc: mucPhuCapHienTai(p.loaiPhuCapId) }) : undefined"
          />
          <WinButton
            variant="subtle" :icon="Trash2" class="sm:mt-6" :aria-label="t('phuLuc.lap.xoaPhuCap')" :title="t('phuLuc.lap.xoaPhuCap')"
            @click="xoaPhuCap(i)"
          />
        </li>
      </ul>
      <div>
        <WinButton :icon="Plus" @click="themPhuCap">{{ t('phuLuc.lap.themPhuCap') }}</WinButton>
      </div>

      <h2 class="pt-2 text-base font-semibold text-fg">{{ t('phuLuc.lap.nhom.noiDung') }}</h2>
      <WinTextArea v-model="form.noiDung" :label="ten('noiDung')" :rows="4" :maxlength="DO_DAI_PHU_LUC.noiDung" :error="props.loi.noiDung" />
    </div>
  </WinCard>
</template>
