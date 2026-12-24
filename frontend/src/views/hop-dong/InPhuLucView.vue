<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft, Printer, ShieldAlert } from 'lucide-vue-next'
import { WinButton, WinCard, WinComboBox, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import BadgeTrangThaiHopDong from '@/components/hop-dong/BadgeTrangThaiHopDong.vue'
import BanInHopDong from '@/components/hop-dong/in-van-ban/BanInHopDong.vue'
import KiemTraDuLieuIn from '@/components/hop-dong/in-van-ban/KiemTraDuLieuIn.vue'
import { useNguoiKyDaiDien } from '@/composables/useCauHinhHopDong'
import { useChiTietPhuLuc, useGhiPhuLuc, useLichSuInPhuLuc, useThongTinInPhuLuc } from '@/composables/usePhuLuc'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import type { DinhDangIn } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { nguoiKyConHieuLuc } from '@/utils/hopDong'
import { chuanHoaLoi, LoiUngDung } from '@/utils/loi'

/**
 * In trình ký phụ lục – như trang in HĐ (05 §3.5) nhưng dùng mẫu loại "Phụ lục" (`thongTinInPhuLuc`, `inTrinhKyPhuLuc`).
 * Chỉ in được khi phụ lục "Chờ ký"; footer bản in mang số phụ lục + lần in + mã tra cứu.
 */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const ghi = useGhiPhuLuc()

const mauId = ref<number | null>(null)
const nguoiKyId = ref<number | null>(null)
const dinhDang = ref<DinhDangIn>('DOCX')
const { phuLuc, error: loiPhuLuc } = useChiTietPhuLuc(() => props.id)
const { thongTin, loading, error } = useThongTinInPhuLuc(() => props.id, mauId, nguoiKyId)
const banIn = useLichSuInPhuLuc(() => props.id)
const hd = computed(() => phuLuc.value?.hopDong ?? null)
const { danhSach: dsNguoiKy } = useNguoiKyDaiDien()
const loi = computed(() => (error.value ?? loiPhuLuc.value ? chuanHoaLoi(error.value ?? loiPhuLuc.value) : null))

watch(thongTin, (tt) => {
  if (!tt) return
  if (mauId.value === null) mauId.value = tt.mauMacDinhId ?? null
  if (nguoiKyId.value === null) nguoiKyId.value = tt.nguoiKyMacDinhId ?? null
  if (!tt.coXuatPdf) dinhDang.value = 'DOCX'
}, { immediate: true })

const luaChonMau = computed<LuaChon<number>[]>(() => (thongTin.value?.dsMau ?? []).map((m) => ({
  value: m.id,
  label: `${m.ten}${m.laMacDinh ? ' ★' : ''}`,
  moTa: t('vanBan.mau.phienBanSo', { so: m.phienBanHienTai }),
})))
const luaChonNguoiKy = computed<LuaChon<number>[]>(() => dsNguoiKy.value
  .filter((nk) => !phuLuc.value || nguoiKyConHieuLuc(nk, phuLuc.value.ngayKy))
  .map((nk) => ({ value: nk.id, label: `${nk.hoTen}${nk.laMacDinh ? ' ★' : ''}`, moTa: nk.chucVu })))
const luaChonDinhDang = computed<LuaChon<DinhDangIn>[]>(() => [
  { value: 'DOCX', label: t('vanBan.in.dinhDang.DOCX') },
  { value: 'PDF', label: t('vanBan.in.dinhDang.PDF'), disabled: !thongTin.value?.coXuatPdf },
])

const choKy = computed(() => phuLuc.value?.trangThai === 'CHO_KY')
const truongThieu = computed(() => thongTin.value?.truongThieu ?? [])
const coTheIn = computed(() => choKy.value && mauId.value !== null && nguoiKyId.value !== null && truongThieu.value.length === 0)
const chiTietLoi = ref<readonly string[]>([])

async function inTrinhKy(): Promise<void> {
  if (!coTheIn.value || mauId.value === null || nguoiKyId.value === null) return
  chiTietLoi.value = []
  try {
    const kq = await ghi.inTrinhKyAsync(props.id, mauId.value, nguoiKyId.value, dinhDang.value)
    thongBao.thanhCong(t('thongBao.N6007', { lan: kq.lichSuIn.lanIn, ma: kq.lichSuIn.maTraCuu }), t('vanBan.in.buocKe'))
    if (kq.canhBao.includes('KHONG_CHUYEN_DUOC_PDF')) thongBao.canhBao(t('thongBao.W6006'))
    await taiXuongTep(kq.duongDanTai, kq.tenFile)
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l instanceof LoiUngDung) chiTietLoi.value = l.chiTiet
    thongBao.loi(l.message)
  }
}

function quayLai(): void {
  void router.push({ name: 'nhan-su.hop-dong.phu-luc.chi-tiet', params: { id: props.id } })
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="quayLai">{{ phuLuc?.soPhuLuc ?? t('phuLuc.lap.quayLai') }}</WinButton>
    </div>

    <WinEmptyState v-if="loi && !thongTin" :icon="ShieldAlert" :title="t('phuLuc.chiTiet.khongTimThay')" :description="loi.message" />
    <WinSkeleton v-else-if="!thongTin || !phuLuc" class="h-64 w-full" />

    <template v-else>
      <header class="flex flex-wrap items-center gap-2">
        <h1 class="text-2xl font-semibold text-fg">{{ t('vanBan.in.tieuDe') }}</h1>
        <span class="font-mono text-lg text-fg">{{ phuLuc.soPhuLuc }}</span>
        <BadgeTrangThaiHopDong :trang-thai="phuLuc.trangThai" />
        <span v-if="hd" class="text-sm text-fg-muted">
          {{ hd.nhanVien.hoTen }} · <span class="font-mono">{{ hd.nhanVien.maNhanVien }}</span>
        </span>
      </header>

      <WinInfoBar v-if="!choKy" severity="warning" :message="t('vanBan.in.khongInDuoc')" />
      <WinInfoBar
        v-if="thongTin.canhBao.includes('CHUA_CO_MAU')" severity="warning"
        :message="t('thongBao.W6004', { loai: t('vanBan.mau.loaiVanBan.PHU_LUC') })"
      />

      <div class="grid items-start gap-4 lg:grid-cols-[minmax(0,1fr)_22rem]">
        <WinCard padding="md">
          <ol class="flex flex-col gap-5">
            <li class="flex gap-3">
              <span class="grid size-6 shrink-0 place-items-center rounded-full bg-accent-soft text-xs font-semibold text-accent">1</span>
              <WinComboBox v-model="mauId" class="flex-1" :options="luaChonMau" :label="t('vanBan.in.buocMau')" required />
            </li>
            <li class="flex gap-3">
              <span class="grid size-6 shrink-0 place-items-center rounded-full bg-accent-soft text-xs font-semibold text-accent">2</span>
              <WinComboBox v-model="nguoiKyId" class="flex-1" :options="luaChonNguoiKy" :label="t('vanBan.in.buocNguoiKy')" required />
            </li>
            <li class="flex gap-3">
              <span class="grid size-6 shrink-0 place-items-center rounded-full bg-accent-soft text-xs font-semibold text-accent">3</span>
              <WinComboBox
                v-model="dinhDang" class="flex-1" :options="luaChonDinhDang" :label="t('vanBan.in.buocDinhDang')" required
                :hint="thongTin.coXuatPdf ? undefined : t('thongBao.W6006')"
              />
            </li>
          </ol>
          <div class="mt-6 flex justify-end border-t border-stroke pt-4">
            <WinButton variant="accent" :icon="Printer" :disabled="!coTheIn" :loading="ghi.dangLuu.value" @click="inTrinhKy">
              {{ t('vanBan.in.nut') }}
            </WinButton>
          </div>
        </WinCard>

        <div class="flex flex-col gap-4">
          <KiemTraDuLieuIn
            :truong-thieu="chiTietLoi.length ? chiTietLoi : truongThieu" :nhan-vien-id="hd?.nhanVien.id ?? 0" :loading="loading"
          />
          <BanInHopDong :danh-sach="banIn.danhSach.value" :loading="banIn.loading.value" cho-tai />
        </div>
      </div>
    </template>
  </div>
</template>
