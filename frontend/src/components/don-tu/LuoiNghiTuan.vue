<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import type { LichNghiTuanNhanVienQuery, LoaiNgayLich } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'
import { thuCuaNgay } from '@/utils/formNghiPhep'
import { khoaO, loaiHienThi, oBiKhoa, type ONgay, type ThayDoiNghiTuan } from '@/utils/lichNghiTuan'

/**
 * Lưới 14 ngày × nhân viên xoay ca (module-4/05 §3.3). Mỗi ô là một nút bật/tắt làm ⇄ nghỉ tuần;
 * ô lễ / kỳ đã chốt / ngoài thời gian làm việc chỉ hiển thị. Không giữ trạng thái – cha giữ `thayDoi`.
 */
type DongLich = LichNghiTuanNhanVienQuery['lichNghiTuanNhanVien'][number]
const props = defineProps<{ danhSach: DongLich[]; dsNgay: string[]; thayDoi: ThayDoiNghiTuan; homNay: string }>()
const emit = defineEmits<{ doi: [nhanVienId: number, o: ONgay] }>()
const { t } = useI18n()

const NHAN: Record<LoaiNgayLich, string> = {
  LAM_VIEC: 'nghiPhep.lichTuan.lam',
  NGHI_TUAN: 'nghiPhep.lichTuan.nghiTuan',
  LE: 'nghiPhep.lichTuan.le',
  KHONG_THUOC_NHAN_SU: 'nghiPhep.lichTuan.ngoai',
}
const cuoiTuan = (ngay: string) => thuCuaNgay(ngay) % 6 === 0
const ngayNgan = (ngay: string) => dinhDangNgay(ngay).slice(0, 5)

function oCua(dong: DongLich, ngay: string): ONgay {
  return dong.ngay.find((x) => x.ngay === ngay) ?? { ngay, loai: 'KHONG_THUOC_NHAN_SU', daKhaiBao: false, daChot: false }
}

function lopO(dong: DongLich, o: ONgay): string[] {
  const loai = loaiHienThi(dong.nhanVienId, o, props.thayDoi)
  const lop = ['h-9 w-full rounded text-xs transition-colors duration-150 focus-visible:outline-2 focus-visible:outline-accent']
  if (loai === 'NGHI_TUAN') lop.push('bg-accent-soft text-accent')
  else if (loai === 'LE') lop.push('bg-brass-bg text-brass-fg')
  else if (loai === 'KHONG_THUOC_NHAN_SU') lop.push('text-fg-subtle')
  else lop.push('text-fg-muted')
  if (oBiKhoa(o)) lop.push('cursor-not-allowed opacity-70')
  else lop.push('hover:bg-subtle-hover')
  if (props.thayDoi.has(khoaO(dong.nhanVienId, o.ngay))) lop.push('ring-2 ring-inset ring-accent font-semibold')
  else if (o.daKhaiBao) lop.push('font-semibold')
  return lop
}

const nhanO = (dong: DongLich, o: ONgay) => t('nghiPhep.lichTuan.oNgay', {
  nv: dong.hoTen, ngay: dinhDangNgay(o.ngay), trangThai: t(NHAN[loaiHienThi(dong.nhanVienId, o, props.thayDoi)]),
})
</script>

<template>
  <div class="win-layer overflow-x-auto">
    <table class="w-full min-w-[56rem] border-collapse text-sm">
      <thead>
        <tr class="border-b border-stroke">
          <th scope="col" class="sticky left-0 z-10 bg-card px-3 py-2 text-left font-semibold text-fg-muted">
            {{ t('nghiPhep.lichTuan.nhanVien') }}
          </th>
          <th
            v-for="ngay in props.dsNgay" :key="ngay" scope="col"
            class="px-1 py-2 text-center text-xs font-semibold"
            :class="[cuoiTuan(ngay) ? 'text-fg-subtle' : 'text-fg-muted', ngay === props.homNay && 'text-accent']"
          >
            <div>{{ t(`nghiPhep.thu.${thuCuaNgay(ngay)}`) }}</div>
            <div class="tabular-nums">{{ ngayNgan(ngay) }}</div>
          </th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="dong in props.danhSach" :key="dong.nhanVienId" class="border-b border-stroke last:border-b-0">
          <th scope="row" class="sticky left-0 z-10 bg-card px-3 py-1 text-left font-normal">
            <div class="truncate text-fg">{{ dong.hoTen }}</div>
            <div class="text-xs text-fg-subtle">{{ dong.maNhanVien }}</div>
          </th>
          <td v-for="ngay in props.dsNgay" :key="ngay" class="p-0.5">
            <button
              type="button" :class="lopO(dong, oCua(dong, ngay))" :disabled="oBiKhoa(oCua(dong, ngay))"
              :aria-label="nhanO(dong, oCua(dong, ngay))" :aria-pressed="loaiHienThi(dong.nhanVienId, oCua(dong, ngay), props.thayDoi) === 'NGHI_TUAN'"
              @click="emit('doi', dong.nhanVienId, oCua(dong, ngay))"
            >
              {{ t(NHAN[loaiHienThi(dong.nhanVienId, oCua(dong, ngay), props.thayDoi)]) }}
            </button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
