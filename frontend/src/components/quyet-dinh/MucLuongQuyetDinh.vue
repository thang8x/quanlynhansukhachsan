<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Plus, Trash2 } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinInfoBar, WinNumberBox } from '@/components/ui'
import { useLuongApDungTheoNgay } from '@/composables/usePhuLuc'
import type { LoaiPhuCapFieldsFragment } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { dinhDangPhanTram, dinhDangTien } from '@/utils/dinhDang'
import type { TraLoaiPhuCap } from '@/utils/formHopDong'
import { ngayTruoc } from '@/utils/formPhuLuc'
import type { FormQuyetDinh, TruongLoi } from '@/utils/formQuyetDinh'

/**
 * Khối "Lương & phụ cấp mới" của QĐ thay đổi lương / bổ nhiệm / miễn nhiệm / điều chuyển (3D – 05 §3.11).
 * Ký QĐ ⇒ backend sinh phụ lục chờ ký với các mức này. Chỉ hiển thị khi người dùng có HOP_DONG.XEM_LUONG.
 * Gợi ý "Hiện tại" = lương áp dụng tại ngày hiệu lực − 1.
 */
const props = defineProps<{
  loi: Partial<Record<TruongLoi, string>>
  dsLoaiPhuCap: readonly LoaiPhuCapFieldsFragment[]
  traLoai: TraLoaiPhuCap
}>()
const form = defineModel<FormQuyetDinh>('form', { required: true })
const { t } = useI18n()
const donVi = computed(() => t('chung.donVi.tien'))

const ngayApDung = computed(() => (form.value.ngayHieuLuc ? ngayTruoc(form.value.ngayHieuLuc) : null))
const { luong: apDung } = useLuongApDungTheoNgay(() => form.value.nhanVienId ?? 0, ngayApDung)
const hienTai = (v: number | null | undefined) =>
  t('phuLuc.lap.mucHienTai', { muc: v === null || v === undefined ? t('phuLuc.lap.chuaCo') : dinhDangTien(v) })
const dongLuong = computed(() => ([
  { k: 'luongCoBanMoi', cu: apDung.value?.luongCoBan },
  { k: 'luongHieuQuaMoi', cu: apDung.value?.luongHieuQua },
  { k: 'luongDongBaoHiemMoi', cu: apDung.value?.luongDongBaoHiem },
] as const))

function mucPhuCap(loaiId: number | null): string | undefined {
  if (loaiId === null) return undefined
  const p = apDung.value?.phuCap.find((x) => x.loaiPhuCapId === loaiId)
  const muc = !p ? t('phuLuc.lap.chuaCo') : p.tyLe !== null && p.tyLe !== undefined ? dinhDangPhanTram(p.tyLe / 100) : dinhDangTien(p.soTien ?? 0)
  return t('phuLuc.lap.mucHienTai', { muc })
}
function luaChonPhuCap(chiSo: number): LuaChon<number>[] {
  const dangChon = new Set(form.value.phuCap.filter((_, i) => i !== chiSo).map((p) => p.loaiPhuCapId))
  const cuaDong = form.value.phuCap[chiSo]?.loaiPhuCapId
  return props.dsLoaiPhuCap
    .filter((l) => l.dangHoatDong || l.id === cuaDong)
    .map((l) => ({ value: l.id, label: l.ten, disabled: dangChon.has(l.id) }))
}
const laTyLe = (loaiId: number | null) => loaiId !== null && props.traLoai(loaiId)?.donViTinh === 'TY_LE'
</script>

<template>
  <section class="flex flex-col gap-3 rounded-md border border-stroke p-3" :aria-label="t('phuLuc.quyetDinh.nhom')">
    <div>
      <h3 class="text-sm font-semibold text-fg">{{ t('phuLuc.quyetDinh.nhom') }}</h3>
      <p class="text-xs text-fg-muted">{{ t('phuLuc.quyetDinh.moTa') }}</p>
    </div>
    <WinInfoBar v-if="props.loi.luong" severity="error" :message="props.loi.luong" />
    <div class="grid gap-3 sm:grid-cols-3">
      <WinNumberBox
        v-for="d in dongLuong" :key="d.k" v-model="form[d.k]" :label="t(`phuLuc.truong.${d.k}`)" :suffix="donVi" :min="0"
        :placeholder="t('phuLuc.lap.giuNguyen')" :hint="hienTai(d.cu)" :error="props.loi[d.k]"
      />
    </div>
    <WinInfoBar v-if="props.loi.phuCap" severity="error" :message="props.loi.phuCap" />
    <ul v-if="form.phuCap.length" class="flex flex-col gap-3">
      <li v-for="(p, i) in form.phuCap" :key="i" class="grid items-start gap-3 sm:grid-cols-[minmax(0,1fr)_11rem_auto]">
        <WinComboBox v-model="p.loaiPhuCapId" :options="luaChonPhuCap(i)" :label="t('phuLuc.lap.chonLoai')" required />
        <WinNumberBox
          v-model="p.giaTri" :label="t('phuLuc.lap.giaTriMoi')" :suffix="laTyLe(p.loaiPhuCapId) ? '%' : donVi"
          :decimals="laTyLe(p.loaiPhuCapId) ? 2 : undefined" :min="0" required :hint="mucPhuCap(p.loaiPhuCapId)"
        />
        <WinButton
          variant="subtle" :icon="Trash2" class="sm:mt-6" :aria-label="t('phuLuc.lap.xoaPhuCap')" :title="t('phuLuc.lap.xoaPhuCap')"
          @click="form.phuCap.splice(i, 1)"
        />
      </li>
    </ul>
    <div>
      <WinButton size="sm" :icon="Plus" @click="form.phuCap.push({ loaiPhuCapId: null, giaTri: '' })">{{ t('phuLuc.lap.themPhuCap') }}</WinButton>
    </div>
  </section>
</template>
