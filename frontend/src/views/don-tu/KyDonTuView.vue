<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { FileSpreadsheet, Sheet } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinCursorPager, WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import BangTongHopThang from '@/components/don-tu/ky/BangTongHopThang.vue'
import ThanhKyDonTu from '@/components/don-tu/ky/ThanhKyDonTu.vue'
import { KICH_THUOC_TRANG_TONG_HOP, useThaoTacKyDonTu, useTongHopThang, useTrangThaiKyDonTu } from '@/composables/useKyDonTu'
import { useQuyen } from '@/composables/useQuyen'
import { useCayBoPhan } from '@/composables/useToChuc'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { sangLocalDate } from '@/utils/dinhDang'
import { kyKe, kyTuQuery, type Ky } from '@/utils/kyDonTu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Chốt kỳ & tổng hợp (F4E.1 – module-4/05 §3.8): trạng thái kỳ + việc dở, chốt / mở khóa (BANG_CONG.CHOT / MO_KHOA),
 * bảng tổng hợp nghỉ & OT theo NV, xuất Excel. Kỳ đọc từ `?nam=&thang=` (mặc định tháng trước).
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen } = useQuyen()

const ky = computed<Ky>(() => kyTuQuery(route.query.nam, route.query.thang, sangLocalDate(new Date())))
function doiKy(delta: number): void {
  const k = kyKe(ky.value, delta)
  void router.replace({ query: { ...route.query, nam: String(k.nam), thang: String(k.thang) } })
}

const tt = useTrangThaiKyDonTu(ky)
const th = useTongHopThang(ky)
const thaoTac = useThaoTacKyDonTu()
const { danhSach: dsBoPhan } = useCayBoPhan()
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))

const moChot = ref(false)
const moMoKhoa = ref(false)
const lyDo = ref('')
const loiLyDo = ref('')

async function chot(): Promise<void> {
  try {
    const kq = await thaoTac.chotAsync(ky.value)
    moChot.value = false
    thongBao.thanhCong(t('thongBao.N7012', ky.value))
    if (kq.canhBao.includes('W7004')) thongBao.canhBao(t('thongBao.W7004'))
  } catch (e) {
    moChot.value = false
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

function batDauMoKhoa(): void {
  lyDo.value = ''
  loiLyDo.value = ''
  moMoKhoa.value = true
}

async function moKhoa(): Promise<void> {
  if (!lyDo.value.trim()) {
    loiLyDo.value = t('thongBao.E7026')
    return
  }
  try {
    await thaoTac.moKhoaAsync(ky.value, lyDo.value)
    moMoKhoa.value = false
    thongBao.thanhCong(t('thongBao.N7013', ky.value))
  } catch (e) {
    loiLyDo.value = chuanHoaLoi(e).message
  }
}

async function xuat(): Promise<void> {
  try {
    await th.xuatExcel()
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('kyDonTu.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('kyDonTu.moTa') }}</p>
    </header>

    <WinInfoBar v-if="tt.error.value" severity="error" :message="chuanHoaLoi(tt.error.value).message" />
    <ThanhKyDonTu
      :ky="ky" :trang-thai="tt.trangThai.value" :loading="tt.loading.value"
      :co-quyen-chot="coQuyen('BANG_CONG.CHOT', 'TOAN_KHACH_SAN')" :co-quyen-mo-khoa="coQuyen('BANG_CONG.MO_KHOA', 'TOAN_KHACH_SAN')"
      @doi-ky="doiKy" @chot="moChot = true" @mo-khoa="batDauMoKhoa"
    >
      <template #hanh-dong>
        <WinButton
          v-if="coQuyen('BANG_CONG.XEM')" :icon="Sheet"
          @click="router.push({ name: 'cham-cong.bang-cong', query: { nam: String(ky.nam), thang: String(ky.thang) } })"
        >
          {{ t('bangCong.tieuDe') }}
        </WinButton>
      </template>
    </ThanhKyDonTu>

    <WinInfoBar v-if="tt.trangThai.value?.trangThai === 'MO'" severity="info" :message="t('kyDonTu.tamTinh')" />
    <WinInfoBar v-if="th.error.value" severity="error" :message="chuanHoaLoi(th.error.value).message" />

    <BangTongHopThang :ky="ky" :danh-sach="th.danhSach.value" :loading="th.loading.value">
      <template #toolbar>
        <WinComboBox
          v-model="th.boPhanId.value" :options="luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
          :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-56"
        />
        <WinButton class="ml-auto" :icon="FileSpreadsheet" :loading="th.dangXuat.value" @click="xuat">{{ t('kyDonTu.xuatExcel') }}</WinButton>
      </template>
    </BangTongHopThang>
    <WinCursorPager
      :trang="th.trang.value" :kich-thuoc="KICH_THUOC_TRANG_TONG_HOP" :so-dong="th.danhSach.value.length" :tong-so="th.tongSo.value"
      :co-trang-sau="th.coTrangSau.value" :loading="th.loading.value" :don-vi="t('kyDonTu.bang.donVi')"
      @trang-sau="th.trangSau" @trang-truoc="th.trangTruoc"
    />

    <WinDialog
      v-model:open="moChot" :title="t('kyDonTu.chot')" :message="t('thongBao.Q7004', ky)" :confirm-text="t('kyDonTu.chot')"
      :cancel-text="t('chung.huy')" :loading="thaoTac.dangLuu.value" @confirm="chot"
    />
    <WinDialog
      v-model:open="moMoKhoa" :title="t('kyDonTu.moKhoa')" :confirm-text="t('kyDonTu.moKhoa')" :cancel-text="t('chung.huy')"
      :loading="thaoTac.dangLuu.value" @confirm="moKhoa"
    >
      <div class="flex flex-col gap-3">
        <p class="text-fg-muted">{{ t('thongBao.Q7005', ky) }}</p>
        <WinTextArea v-model="lyDo" :label="t('kyDonTu.lyDoMoKhoa')" required :maxlength="500" :rows="3" :error="loiLyDo" />
      </div>
    </WinDialog>
  </div>
</template>
