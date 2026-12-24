<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { TriangleAlert } from 'lucide-vue-next'
import PhuongTrinhLuong from '../PhuongTrinhLuong.vue'
import { dinhDangNgay, dinhDangPhanTram, dinhDangTien } from '@/utils/dinhDang'
import {
  canhBaoHopDong, coNgayHetHan, soNgayLich, tongHopLuong, type FormHopDong, type NguCanhKiemTra, type TraLoaiPhuCap,
} from '@/utils/formHopDong'
import { docSoThapPhan } from '@/utils/kiemTraForm'

/**
 * Nội dung khung "Trước khi lưu" (D11, 05 §3.3): loại + thời hạn, phương trình lương, phụ cấp, tổng thu nhập,
 * lương đóng BH và các cảnh báo không chặn (W6002, W6008, W6009). HĐ thử việc hiện lương chính thức dự kiến × tỷ lệ. Không gọi API – tính từ form.
 */
const props = defineProps<{ form: FormHopDong; traLoai: TraLoaiPhuCap; nguCanh: NguCanhKiemTra }>()
const { t } = useI18n()
const luong = computed(() => tongHopLuong(props.form, props.traLoai))
const canhBao = computed(() => canhBaoHopDong(props.form, props.traLoai, props.nguCanh))
const tyLe = computed(() => docSoThapPhan(props.form.tyLeLuongThuViec))
const thoiHan = computed(() => {
  const f = props.form
  if (!f.ngayHieuLuc) return '—'
  if (!coNgayHetHan(f.loai)) return `${dinhDangNgay(f.ngayHieuLuc)} – ${t('hopDong.danhSach.khongThoiHan')}`
  if (!f.ngayHetHan || f.ngayHetHan < f.ngayHieuLuc) return dinhDangNgay(f.ngayHieuLuc)
  return `${dinhDangNgay(f.ngayHieuLuc)} – ${dinhDangNgay(f.ngayHetHan)} (${t('hopDong.lap.soNgay', { n: soNgayLich(f.ngayHieuLuc, f.ngayHetHan) })})`
})
</script>

<template>
  <div class="flex flex-col gap-4 text-sm">
    <div class="flex flex-col gap-0.5">
      <p class="font-semibold text-fg">{{ t(`hopDong.loai.${props.form.loai}`) }}</p>
      <p class="tabular-nums text-fg-muted">{{ thoiHan }}</p>
      <p v-if="props.form.nhomLaoDong" class="text-fg-muted">{{ t(`chung.nhomLaoDong.${props.form.nhomLaoDong}`) }}</p>
    </div>
    <p v-if="luong.chinhThuc !== null" class="rounded-md bg-subtle p-2 text-fg-muted">
      {{ t('hopDong.lap.thuViecTheoTyLe', {
        chinhThuc: dinhDangTien(luong.chinhThuc), tyLe: tyLe === null ? '—' : dinhDangPhanTram(tyLe / 100),
      }) }}
    </p>
    <PhuongTrinhLuong :co-ban="luong.coBan" :hieu-qua="luong.hieuQua" :thoa-thuan="luong.thoaThuan" />
    <dl class="grid grid-cols-[1fr_auto] gap-x-3 gap-y-1">
      <dt class="text-fg-muted">+ {{ t('hopDong.tomTat.phuCap') }}</dt>
      <dd class="text-right tabular-nums">{{ dinhDangTien(luong.phuCap) }}</dd>
      <template v-if="luong.soPhuCapKhongCoDinh">
        <dt class="col-span-2 text-xs text-fg-muted">{{ t('hopDong.lap.phuCapKhongCoDinh', { n: luong.soPhuCapKhongCoDinh }) }}</dt>
      </template>
      <dt class="border-t border-stroke pt-1 font-semibold">{{ t('hopDong.tomTat.tongThuNhap') }}</dt>
      <dd class="border-t border-stroke pt-1 text-right font-semibold tabular-nums">{{ dinhDangTien(luong.tong) }}</dd>
      <dt class="pt-2 text-fg-muted">{{ t('hopDong.tomTat.dongBaoHiem') }}</dt>
      <dd class="pt-2 text-right tabular-nums">{{ dinhDangTien(luong.baoHiem) }}</dd>
    </dl>
    <ul v-if="canhBao.length" class="flex flex-col gap-2" :aria-label="t('hopDong.tomTat.canhBao')">
      <li v-for="c in canhBao" :key="c.ma" class="flex gap-2 rounded-md bg-warning-bg p-2 text-warning-fg">
        <TriangleAlert :size="16" class="mt-0.5 shrink-0" aria-hidden="true" />
        <span>{{ t(`thongBao.${c.ma}` as never, c.thamSo ?? {}) }}</span>
      </li>
    </ul>
    <p class="text-xs text-fg-muted">{{ t('hopDong.lap.luuXong') }}</p>
  </div>
</template>
