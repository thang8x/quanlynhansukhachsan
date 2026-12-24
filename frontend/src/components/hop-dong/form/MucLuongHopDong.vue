<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Plus, Trash2 } from 'lucide-vue-next'
import PhuongTrinhLuong from '../PhuongTrinhLuong.vue'
import { WinButton, WinCard, WinComboBox, WinInfoBar, WinNumberBox, WinTextArea, WinTextBox } from '@/components/ui'
import type { HinhThucTraLuong, LoaiPhuCapFieldsFragment } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { dinhDangTien } from '@/utils/dinhDang'
import {
  DO_DAI_HOP_DONG, luongApDung, tienPhuCap, tyLeThuViecToiThieu, type DongPhuCap, type FormHopDong, type GoiYHopDong,
  type NguCanhKiemTra, type TraLoaiPhuCap, type TruongHopDong,
} from '@/utils/formHopDong'

/**
 * Mục "Lương", "Phụ cấp", "Địa điểm & thời giờ" (05 §3.3). Lương thỏa thuận = cơ bản + hiệu quả (L1).
 * HĐ thử việc: nhập lương chính thức dự kiến + tỷ lệ; lương thử việc tự tính (P2, BR-32). Phụ cấp nhập theo đơn vị tính
 * của loại – số tiền mỗi kỳ hoặc tỷ lệ % trên cơ sở tính (P3). Gợi ý mức tối thiểu vùng theo hình thức trả lương (BR-36).
 */
const props = defineProps<{
  loi: Partial<Record<TruongHopDong, string>>
  goiY: GoiYHopDong | null
  /** Mọi loại phụ cấp (kể cả đã ngừng – để hiện đúng dòng cũ khi sửa). */
  dsLoaiPhuCap: readonly LoaiPhuCapFieldsFragment[]
  nguCanh: NguCanhKiemTra
  traLoai: TraLoaiPhuCap
}>()
const form = defineModel<FormHopDong>('form', { required: true })
const { t } = useI18n()
const ten = (k: string) => t(`hopDong.truong.${k}`)
const donVi = computed(() => t('chung.donVi.tien'))
const thuViec = computed(() => form.value.loai === 'THU_VIEC')

const luaChonHinhThuc = computed<LuaChon<HinhThucTraLuong>[]>(() =>
  (['THEO_THANG', 'THEO_GIO'] as const).map((v) => ({ value: v, label: t(`hopDong.hinhThuc.${v}`) })))
const toiThieu = computed(() => {
  const g = props.goiY
  if (!g) return null
  return form.value.hinhThucTraLuong === 'THEO_GIO' ? g.mucGioToiThieuVung : g.luongToiThieuVung
})
const luongThuViec = computed(() => luongApDung(form.value))

/** Loại đang dùng ở dòng khác bị khóa; loại đã ngừng chỉ hiện khi dòng đang giữ nó. */
function luaChonPhuCap(chiSo: number): LuaChon<number>[] {
  const dangChon = new Set(form.value.phuCap.filter((_, i) => i !== chiSo).map((p) => p.loaiPhuCapId))
  const cuaDong = form.value.phuCap[chiSo]?.loaiPhuCapId
  return props.dsLoaiPhuCap
    .filter((l) => l.dangHoatDong || l.id === cuaDong)
    .map((l) => ({
      value: l.id, label: l.ten, disabled: dangChon.has(l.id),
      moTa: [moTaDonVi(l), l.tinhBaoHiem ? t('hopDong.lap.tinhBh') : ''].filter(Boolean).join(' · '),
    }))
}
const loaiCua = (p: DongPhuCap) => (p.loaiPhuCapId === null ? undefined : props.traLoai(p.loaiPhuCapId))
function moTaDonVi(l: Pick<LoaiPhuCapFieldsFragment, 'donViTinh' | 'coSoTinh' | 'cachTinh'>): string {
  const ky = t(`hopDong.lap.moiKy.${l.cachTinh}`)
  return l.donViTinh === 'TY_LE' ? `${t('hopDong.phuCap.tyLeTren', { coSo: t(`hopDong.coSoTinh.${l.coSoTinh}`) })}, ${ky}` : ky
}
/** Gợi ý dưới ô giá trị: kỳ chi trả; phụ cấp tỷ lệ kèm số tiền quy đổi. */
function goiYGiaTri(p: DongPhuCap): string | undefined {
  const l = loaiCua(p)
  if (!l) return undefined
  if (l.donViTinh !== 'TY_LE' || !p.giaTri) return moTaDonVi(l)
  return `${moTaDonVi(l)} ≈ ${dinhDangTien(tienPhuCap(form.value, p, l))}`
}
const themPhuCap = () => form.value.phuCap.push({ loaiPhuCapId: null, giaTri: '' })
const xoaPhuCap = (i: number) => form.value.phuCap.splice(i, 1)
</script>

<template>
  <WinCard>
    <div class="flex flex-col gap-4">
      <h2 class="text-base font-semibold text-fg">{{ t('hopDong.lap.nhom.luong') }}</h2>
      <div class="grid gap-4 sm:grid-cols-2">
        <WinComboBox v-model="form.hinhThucTraLuong" :options="luaChonHinhThuc" :label="ten('hinhThucTraLuong')" required />
        <WinNumberBox
          v-model="form.luongDongBaoHiem" :label="ten('luongDongBaoHiem')" required :suffix="donVi" :min="0"
          :error="props.loi.luongDongBaoHiem"
          :hint="toiThieu ? t('hopDong.lap.toiThieuVung', { muc: dinhDangTien(toiThieu) }) : undefined"
        />
        <template v-if="thuViec">
          <WinNumberBox
            v-model="form.luongCoBanChinhThuc" :label="ten('luongCoBanChinhThuc')" required :suffix="donVi" :min="0"
            :error="props.loi.luongCoBanChinhThuc"
          />
          <WinNumberBox
            v-model="form.luongHieuQuaChinhThuc" :label="ten('luongHieuQuaChinhThuc')" :suffix="donVi" :min="0"
            :error="props.loi.luongHieuQuaChinhThuc"
          />
          <WinNumberBox
            v-model="form.tyLeLuongThuViec" :label="ten('tyLeLuongThuViec')" required suffix="%" :decimals="2" :min="0" :max="100"
            :error="props.loi.tyLeLuongThuViec"
            :hint="t('hopDong.lap.tyLeThuViecToiThieu', { n: tyLeThuViecToiThieu(props.nguCanh) })"
          />
        </template>
        <template v-else>
          <WinNumberBox
            v-model="form.luongCoBan" :label="ten('luongCoBan')" required :suffix="donVi" :min="0" :error="props.loi.luongCoBan"
            :hint="t('hopDong.lap.luongThoaThuan')"
          />
          <WinNumberBox v-model="form.luongHieuQua" :label="ten('luongHieuQua')" :suffix="donVi" :min="0" :error="props.loi.luongHieuQua" />
        </template>
      </div>
      <div v-if="thuViec" class="flex flex-col gap-1 rounded-md bg-subtle p-3">
        <p class="text-sm font-semibold text-fg">{{ t('hopDong.lap.luongThuViec') }}</p>
        <PhuongTrinhLuong
          :co-ban="luongThuViec.coBan" :hieu-qua="luongThuViec.hieuQua" :thoa-thuan="luongThuViec.coBan + luongThuViec.hieuQua"
        />
        <p class="text-xs text-fg-muted">{{ t('hopDong.lap.luongThuViecTuTinh') }}</p>
      </div>

      <h2 class="pt-2 text-base font-semibold text-fg">{{ t('hopDong.lap.nhom.phuCap') }}</h2>
      <WinInfoBar v-if="props.loi.phuCap" severity="error" :message="props.loi.phuCap" />
      <p v-if="!form.phuCap.length" class="text-sm text-fg-muted">{{ t('hopDong.lap.khongPhuCap') }}</p>
      <ul v-else class="flex flex-col gap-3">
        <li v-for="(p, i) in form.phuCap" :key="i" class="grid items-start gap-3 sm:grid-cols-[minmax(0,1fr)_16rem_auto]">
          <WinComboBox v-model="p.loaiPhuCapId" :options="luaChonPhuCap(i)" :label="t('hopDong.lap.chonLoaiPhuCap')" required />
          <WinNumberBox
            v-if="loaiCua(p)?.donViTinh === 'TY_LE'" v-model="p.giaTri" :label="t('hopDong.lap.tyLePhuCap')" suffix="%"
            :decimals="2" :min="0" required :hint="goiYGiaTri(p)"
          />
          <WinNumberBox v-else v-model="p.giaTri" :label="ten('soTien')" :suffix="donVi" :min="0" required :hint="goiYGiaTri(p)" />
          <WinButton
            variant="subtle" :icon="Trash2" class="sm:mt-6" :aria-label="t('hopDong.lap.xoaPhuCap')" :title="t('hopDong.lap.xoaPhuCap')"
            @click="xoaPhuCap(i)"
          />
        </li>
      </ul>
      <div>
        <WinButton :icon="Plus" @click="themPhuCap">{{ t('hopDong.lap.themPhuCap') }}</WinButton>
      </div>

      <h2 class="pt-2 text-base font-semibold text-fg">{{ t('hopDong.lap.nhom.khac') }}</h2>
      <WinTextBox v-model="form.diaDiemLamViec" :label="ten('diaDiemLamViec')" :maxlength="DO_DAI_HOP_DONG.diaDiem" />
      <WinTextArea v-model="form.thoiGioLamViec" :label="ten('thoiGioLamViec')" :rows="2" :maxlength="DO_DAI_HOP_DONG.diaDiem" />
      <WinTextArea v-model="form.ghiChu" :label="ten('ghiChu')" :rows="3" :maxlength="DO_DAI_HOP_DONG.ghiChu" />
    </div>
  </WinCard>
</template>
