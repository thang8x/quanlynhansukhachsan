<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinCard } from '@/components/ui'
import type { ChiTietHoSoQuery } from '@/graphql/generated/graphql'
import { dinhDangNgay, dinhDangTien } from '@/utils/dinhDang'

type HoSo = NonNullable<ChiTietHoSoQuery['chiTietHoSoTuyenDung']>

/** Tab "Ứng tuyển": thông tin ứng tuyển + ứng viên + chứng chỉ (chỉ đọc – sửa qua drawer). */
const props = defineProps<{ hoSo: HoSo }>()
const { t } = useI18n()
const tr = (k: string) => t(`tuyenDung.hoSo.truong.${k}`)

const ungTuyen = computed(() => [
  ['phieuNhuCauTuyenDungId', `${props.hoSo.phieuNhuCau.soPhieu} – ${props.hoSo.phieuNhuCau.chucDanh.ten}`],
  ['nguonUngTuyenId', props.hoSo.nguonUngTuyen.ten],
  ['nguoiGioiThieuId', props.hoSo.nguoiGioiThieu ? `${props.hoSo.nguoiGioiThieu.hoTen} (${props.hoSo.nguoiGioiThieu.maNhanVien})` : null],
  ['ngayNop', dinhDangNgay(props.hoSo.ngayNop)],
  ['luongMongMuon', props.hoSo.luongMongMuon != null ? dinhDangTien(props.hoSo.luongMongMuon) : null],
  ['ngayCoTheDiLam', props.hoSo.ngayCoTheDiLam ? dinhDangNgay(props.hoSo.ngayCoTheDiLam) : null],
].filter((x): x is [string, string] => !!x[1]))
const caNhan = computed(() => [
  ['gioiTinh', props.hoSo.gioiTinh ? t(`tuyenDung.enum.gioiTinh.${props.hoSo.gioiTinh}`) : null],
  ['ngaySinh', dinhDangNgay(props.hoSo.ngaySinh)],
  ['noiSinhTinhThanhId', [props.hoSo.noiSinhTinhThanh?.ten, props.hoSo.noiSinhChiTiet].filter(Boolean).join(', ') || null],
  ['quocTichId', props.hoSo.quocTich?.ten],
  ['soDienThoai', props.hoSo.soDienThoai], ['email', props.hoSo.email], ['diaChiLienHe', props.hoSo.diaChiLienHe],
  ['trinhDoHocVanId', props.hoSo.trinhDoHocVan?.ten], ['chuyenNganh', props.hoSo.chuyenNganh], ['ngoaiNgu', props.hoSo.ngoaiNgu],
].filter((x): x is [string, string] => !!x[1]))
</script>

<template>
  <div class="grid gap-4 lg:grid-cols-2">
    <WinCard :title="t('tuyenDung.hoSo.form.nhomUngTuyen')">
      <dl class="grid gap-x-6 gap-y-3 sm:grid-cols-2">
        <div v-for="[k, v] in ungTuyen" :key="k"><dt class="text-xs text-fg-muted">{{ tr(k) }}</dt><dd class="text-sm text-fg">{{ v }}</dd></div>
      </dl>
      <p v-if="props.hoSo.hoSoGocId" class="mt-3 text-xs text-fg-muted">
        <RouterLink :to="{ name: 'nhan-su.tuyen-dung.ho-so', params: { id: props.hoSo.hoSoGocId } }" class="text-accent hover:underline">{{ t('tuyenDung.hoSo.chiTiet.hoSoGoc') }}</RouterLink>
      </p>
    </WinCard>
    <WinCard :title="t('tuyenDung.hoSo.form.nhomCaNhan')">
      <dl class="grid gap-x-6 gap-y-3 sm:grid-cols-2">
        <div v-for="[k, v] in caNhan" :key="k"><dt class="text-xs text-fg-muted">{{ tr(k) }}</dt><dd class="text-sm text-fg">{{ v }}</dd></div>
      </dl>
      <p v-if="props.hoSo.kinhNghiem" class="mt-3 max-w-prose whitespace-pre-line text-sm leading-6 text-fg">{{ props.hoSo.kinhNghiem }}</p>
    </WinCard>
    <WinCard v-if="props.hoSo.chungChi.length" :title="tr('chungChi')" class="lg:col-span-2">
      <ul class="flex flex-col divide-y divide-stroke">
        <li v-for="c in props.hoSo.chungChi" :key="c.id" class="flex flex-wrap items-center gap-x-4 py-2 text-sm">
          <span class="font-semibold text-fg">{{ c.ten }}</span>
          <span class="text-fg-muted">{{ t(`tuyenDung.enum.loaiChungChi.${c.loai}`) }}</span>
          <span class="ml-auto tabular-nums text-fg-muted">{{ dinhDangNgay(c.ngayCap) }}<template v-if="c.ngayHetHan"> – {{ dinhDangNgay(c.ngayHetHan) }}</template></span>
        </li>
      </ul>
    </WinCard>
  </div>
</template>
