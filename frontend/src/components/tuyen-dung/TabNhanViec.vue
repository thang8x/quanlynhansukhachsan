<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { ClipboardList } from 'lucide-vue-next'
import { WinCard, WinEmptyState } from '@/components/ui'
import type { ChiTietHoSoQuery } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'

type HoSo = NonNullable<ChiTietHoSoQuery['chiTietHoSoTuyenDung']>

/** Tab "Nhận việc" (chỉ HR thấy dữ liệu – D4). Trường còn thiếu để tiếp nhận được đánh dấu. */
const props = defineProps<{ hoSo: HoSo }>()
const { t } = useI18n()
const n = computed(() => props.hoSo.thongTinNhanViec)
const thieu = computed(() => new Set(props.hoSo.truongConThieuDeTiepNhan))
const dong = computed(() => {
  const x = n.value
  if (!x) return []
  return [
    ['soCCCD', x.soCCCD, 'SO_CCCD'], ['ngayCapCCCD', x.ngayCapCCCD ? dinhDangNgay(x.ngayCapCCCD) : null, 'NGAY_CAP_CCCD'],
    ['noiCapCCCD', x.noiCapCCCD, 'NOI_CAP_CCCD'], ['tinhTrangHonNhan', x.tinhTrangHonNhan ? t(`tuyenDung.enum.honNhan.${x.tinhTrangHonNhan}`) : null, ''],
    ['diaChiThuongTru', x.diaChiThuongTru, 'DIA_CHI_THUONG_TRU'], ['diaChiTamTru', x.diaChiTamTru, ''],
    ['maSoThue', x.maSoThue, ''], ['maSoBHXH', x.maSoBHXH, ''], ['soTaiKhoan', x.soTaiKhoan, ''], ['chuTaiKhoan', x.chuTaiKhoan, ''],
    ['lienHeKhanCapTen', x.lienHeKhanCapTen, ''], ['lienHeKhanCapSdt', x.lienHeKhanCapSdt, ''],
  ] as [string, string | null | undefined, string][]
})
</script>

<template>
  <WinEmptyState v-if="!n" compact :icon="ClipboardList" :title="t('tuyenDung.hoSo.chiTiet.chuaCoNhanViec')" :description="t('tuyenDung.hoSo.chiTiet.nhanViecSau')" />
  <WinCard v-else :title="t('tuyenDung.nhanViec.tieuDe')">
    <dl class="grid gap-x-6 gap-y-3 sm:grid-cols-2 lg:grid-cols-3">
      <div v-for="[k, v, ma] in dong" :key="k">
        <dt class="text-xs text-fg-muted">{{ t(`tuyenDung.nhanViec.truong.${k}`) }}</dt>
        <dd class="text-sm" :class="v ? 'text-fg' : ma && thieu.has(ma) ? 'text-danger-fg' : 'text-fg-subtle'">{{ v ?? t('chung.khongCo') }}</dd>
      </div>
    </dl>
  </WinCard>
</template>
