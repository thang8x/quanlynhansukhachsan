<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft, Download, ShieldAlert, Star, Upload } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinEmptyState, WinFileUpload, WinInfoBar, WinSkeleton, WinTextBox } from '@/components/ui'
import BangTruongTron from '@/components/hop-dong/mau-van-ban/BangTruongTron.vue'
import { useChiTietMauVanBan, useGhiMauVanBan } from '@/composables/useInVanBan'
import { useQuyen } from '@/composables/useQuyen'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgayGio } from '@/utils/dinhDang'
import { DUNG_LUONG_MAU_TOI_DA_MB, DUOI_MAU_VAN_BAN } from '@/utils/inVanBan'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Chi tiết mẫu văn bản (05 §3.7): trái – phiên bản (tải tệp, tải phiên bản mới); phải – trường trộn,
 * đánh dấu trường phiên bản hiện tại đang dùng và trường lạ. Bản in cũ giữ phiên bản đã dùng.
 */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen } = useQuyen()
const { chiTiet, loading, error } = useChiTietMauVanBan(() => props.id)
const ghi = useGhiMauVanBan()
const loi = computed(() => (error.value ? chuanHoaLoi(error.value) : null))

const mau = computed(() => chiTiet.value?.mauVanBan ?? null)
const dsPhienBan = computed(() => [...(chiTiet.value?.phienBan ?? [])].sort((a, b) => b.phienBan - a.phienBan))
const hienTai = computed(() => dsPhienBan.value[0] ?? null)

const tep = ref<File[]>([])
const ghiChu = ref('')
const loiTep = ref<string>()

async function taiPhienBan(): Promise<void> {
  const file = tep.value[0]
  const m = mau.value
  loiTep.value = file ? undefined : t('vanBan.mau.form.chonTep')
  if (!file || !m) return
  try {
    const kq = await ghi.taiPhienBanAsync(m.id, m.rowVersion, file, ghiChu.value.trim() || null)
    thongBao.thanhCong(t('thongBao.N6012', { ten: kq.mauVanBan.ten, pb: kq.phienBan }))
    if (kq.truongKhongNhanDien.length) thongBao.canhBao(t('thongBao.W6003', { ds: kq.truongKhongNhanDien.join(', ') }))
    tep.value = []
    ghiChu.value = ''
  } catch (e) {
    loiTep.value = chuanHoaLoi(e).message
  }
}

async function tai(duongDan: string, tenFile: string): Promise<void> {
  try {
    await taiXuongTep(duongDan, tenFile)
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton
        variant="subtle" size="sm" :icon="ArrowLeft"
        @click="router.push({ name: 'nhan-su.hop-dong.cau-hinh', query: { tab: 'mau-van-ban' } })"
      >
        {{ t('vanBan.mau.tab') }}
      </WinButton>
    </div>

    <WinEmptyState v-if="loi && !mau" :icon="ShieldAlert" :title="t('vanBan.mau.chiTiet.khongTimThay')" :description="loi.message" />
    <WinSkeleton v-else-if="!mau && loading" class="h-48 w-full" />

    <template v-else-if="mau">
      <header class="flex flex-wrap items-center gap-2">
        <Star v-if="mau.laMacDinh" :size="18" class="fill-current text-warning" :aria-label="t('vanBan.mau.macDinh')" />
        <h1 class="text-2xl font-semibold text-fg">{{ mau.ten }}</h1>
        <WinBadge :variant="mau.dangHoatDong ? 'success' : 'neutral'" dot>
          {{ mau.dangHoatDong ? t('hopDong.dangDung') : t('hopDong.daNgung') }}
        </WinBadge>
        <span class="text-sm text-fg-muted">
          {{ mau.loaiVanBan === 'PHU_LUC' ? t('vanBan.mau.loaiVanBan.PHU_LUC')
            : mau.loaiHopDong ? t(`hopDong.loai.${mau.loaiHopDong}`) : t('vanBan.mau.moiLoai') }}
          · {{ t('vanBan.mau.cot.daIn') }}: <span class="tabular-nums">{{ mau.soLanDaIn }}</span>
        </span>
      </header>
      <p v-if="mau.ghiChu" class="max-w-3xl text-sm text-fg-muted">{{ mau.ghiChu }}</p>

      <div class="grid items-start gap-4 xl:grid-cols-[24rem_minmax(0,1fr)]">
        <div class="flex flex-col gap-4">
          <WinCard :title="t('vanBan.mau.chiTiet.phienBan')" padding="sm">
            <ol class="flex flex-col divide-y divide-stroke">
              <li v-for="pb in dsPhienBan" :key="pb.id" class="flex items-start gap-3 px-1 py-2.5">
                <div class="min-w-0 flex-1">
                  <div class="flex items-center gap-1.5">
                    <span class="font-semibold tabular-nums text-fg">{{ t('vanBan.mau.phienBanSo', { so: pb.phienBan }) }}</span>
                    <WinBadge v-if="pb.id === hienTai?.id" variant="accent" size="sm">{{ t('vanBan.mau.chiTiet.hienTai') }}</WinBadge>
                    <WinBadge v-if="pb.truongKhongNhanDien.length" variant="warning" size="sm">⚠ {{ pb.truongKhongNhanDien.length }}</WinBadge>
                  </div>
                  <p class="truncate text-xs text-fg-muted">{{ pb.tenFile }}</p>
                  <p class="text-xs text-fg-muted">
                    {{ dinhDangNgayGio(pb.ngayTao) }}<template v-if="pb.nguoiTao"> · {{ t('vanBan.mau.chiTiet.nguoiTao', { ten: pb.nguoiTao }) }}</template>
                    · {{ t('vanBan.mau.chiTiet.truongDung', { n: pb.truongHopLe.length }) }}
                  </p>
                  <p v-if="pb.ghiChuThayDoi" class="text-xs text-fg">{{ pb.ghiChuThayDoi }}</p>
                </div>
                <WinButton
                  variant="subtle" size="sm" icon-only :icon="Download" :aria-label="t('vanBan.mau.chiTiet.taiVe')"
                  :title="t('vanBan.mau.chiTiet.taiVe')" @click="tai(pb.duongDanTai, pb.tenFile)"
                />
              </li>
            </ol>
          </WinCard>

          <WinCard v-if="coQuyen('MAU_VAN_BAN.QUAN_LY')" :title="t('vanBan.mau.chiTiet.taiPhienBan')" padding="sm">
            <div class="flex flex-col gap-3 px-1">
              <WinFileUpload
                v-model="tep" :duoi-cho-phep="DUOI_MAU_VAN_BAN" :dung-luong-toi-da-m-b="DUNG_LUONG_MAU_TOI_DA_MB" :error="loiTep"
              />
              <WinTextBox v-model="ghiChu" :label="t('vanBan.mau.chiTiet.ghiChuThayDoi')" :maxlength="500" />
              <WinInfoBar severity="info" :message="t('vanBan.mau.form.moTa', { mb: DUNG_LUONG_MAU_TOI_DA_MB })" />
              <div class="flex justify-end">
                <WinButton variant="accent" :icon="Upload" :loading="ghi.dangLuu.value" @click="taiPhienBan">
                  {{ t('vanBan.mau.form.taiLen') }}
                </WinButton>
              </div>
            </div>
          </WinCard>
        </div>

        <BangTruongTron :loai-van-ban="mau.loaiVanBan" :truong-dang-dung="hienTai?.truongHopLe ?? []" :truong-la="hienTai?.truongKhongNhanDien ?? []" />
      </div>
    </template>
  </div>
</template>
