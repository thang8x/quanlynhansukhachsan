<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { onBeforeRouteLeave, useRouter, type RouteLocationRaw } from 'vue-router'
import { ArrowLeft, ShieldAlert } from 'lucide-vue-next'
import { WinButton, WinDialog, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import KhungTruocKhiLuu, { type PhieuTomTat } from '@/components/tuyen-dung/form-ho-so/KhungTruocKhiLuu.vue'
import MucHocVan from '@/components/tuyen-dung/form-ho-so/MucHocVan.vue'
import MucUngTuyen from '@/components/tuyen-dung/form-ho-so/MucUngTuyen.vue'
import MucUngVien from '@/components/tuyen-dung/form-ho-so/MucUngVien.vue'
import { useFormHoSo } from '@/composables/useFormHoSo'
import { useChiTietHoSo } from '@/composables/useHoSoTuyenDung'
import { usePhieuDangTuyen } from '@/composables/useTuyenDung'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang thêm / sửa hồ sơ ứng viên (F2E.2 – thay drawer theo yêu cầu người dùng 2026-12-21).
 * Form chính bên trái theo khối; cột phải là khung "trước khi lưu" (vị trí, kiểm tra trùng, đồng ý dữ liệu, lưu).
 * `id` có ⇒ sửa; tạo mới nhận phiếu mặc định qua `?phieu=`. Rời trang khi còn thay đổi chưa lưu ⇒ hỏi lại.
 */
const props = defineProps<{ id?: number; phieu?: number | null }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()

const laSua = computed(() => props.id !== undefined)
const { hoSo, error: loiTai } = useChiTietHoSo(() => props.id ?? 0, laSua)
const loiTaiChuan = computed(() => (loiTai.value ? chuanHoaLoi(loiTai.value) : null))
const { form, loi, laGioiThieu, daDoi, dangLuu, homNay, luuAsync } = useFormHoSo(hoSo, () => props.phieu ?? null, laSua)
const { danhSach: dsPhieu, luaChon: luaChonPhieu } = usePhieuDangTuyen(() => !laSua.value)

const phieuChon = computed<PhieuTomTat | null>(() =>
  laSua.value ? (hoSo.value?.phieuNhuCau ?? null) : (dsPhieu.value.find((p) => p.id === form.value.phieuNhuCauTuyenDungId) ?? null))
const loiChung = ref('')
const khoaHoSo = computed(() => laSua.value && hoSo.value !== null && !hoSo.value.hanhDongDuocPhep.includes('CAP_NHAT'))

const veDanhSach: RouteLocationRaw = { name: 'nhan-su.tuyen-dung', query: { tab: 'ho-so' } }
const veTruoc = computed<RouteLocationRaw>(() => (props.id ? { name: 'nhan-su.tuyen-dung.ho-so', params: { id: props.id } } : veDanhSach))

async function luu(): Promise<void> {
  loiChung.value = ''
  try {
    const kq = await luuAsync()
    if (!kq) {
      loiChung.value = t('thongBao.E5115')
      window.scrollTo({ top: 0, behavior: 'smooth' })
      return
    }
    thongBao.thanhCong(laSua.value ? t('thongBao.N5006') : t('thongBao.N5005', { ma: kq.maHoSo }))
    void router.replace({ name: 'nhan-su.tuyen-dung.ho-so', params: { id: kq.id } })
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }
}

/** Hỏi trước khi rời trang khi còn thay đổi chưa lưu (điều hướng trong app + đóng tab). */
const dichCho = ref<RouteLocationRaw | null>(null)
const moRoiTrang = computed({ get: () => dichCho.value !== null, set: (v) => { if (!v) dichCho.value = null } })
let choPhepRoi = false
onBeforeRouteLeave((den) => {
  if (choPhepRoi || !daDoi.value) return true
  dichCho.value = den.fullPath
  return false
})
function roiTrang(): void {
  choPhepRoi = true
  const den = dichCho.value
  dichCho.value = null
  if (den) void router.push(den)
}
const chanDongTab = (e: BeforeUnloadEvent) => { if (daDoi.value) e.preventDefault() }
onMounted(() => window.addEventListener('beforeunload', chanDongTab))
onBeforeUnmount(() => window.removeEventListener('beforeunload', chanDongTab))
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="router.push(veTruoc)">
        {{ laSua ? (hoSo?.hoTen ?? t('tuyenDung.hoSo.chiTiet.quayLai')) : t('tuyenDung.hoSo.chiTiet.quayLai') }}
      </WinButton>
    </div>

    <WinEmptyState v-if="loiTaiChuan?.ma === 'KHONG_DU_QUYEN'" :icon="ShieldAlert" :title="t('tuyenDung.hoSo.chiTiet.khongTimThay')" :description="loiTaiChuan.message" />
    <WinSkeleton v-else-if="laSua && !hoSo" class="h-64 w-full" />
    <WinInfoBar v-else-if="khoaHoSo" severity="info" :message="t('thongBao.E5016')" />

    <template v-else>
      <header class="flex max-w-3xl flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">{{ t(laSua ? 'tuyenDung.hoSo.form.sua' : 'tuyenDung.hoSo.form.tao') }}</h1>
        <p class="text-sm text-fg-muted">{{ t(laSua ? 'tuyenDung.hoSo.form.moTaSua' : 'tuyenDung.hoSo.form.moTaTao') }}</p>
      </header>

      <div class="grid items-start gap-4 lg:grid-cols-[minmax(0,1fr)_20rem]">
        <form id="form-ho-so-trang" class="flex min-w-0 flex-col gap-4" novalidate @submit.prevent="luu">
          <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
          <MucUngTuyen v-model:form="form" :loi="loi" :lua-chon-phieu="luaChonPhieu" :khoa-phieu="laSua" :la-gioi-thieu="laGioiThieu" :hom-nay="homNay" />
          <MucUngVien v-model:form="form" :loi="loi" :hom-nay="homNay" />
          <MucHocVan v-model:form="form" :loi="loi" />
        </form>
        <KhungTruocKhiLuu
          v-model:form="form" :phieu="phieuChon" :ho-so-id="props.id ?? null" :loi-dong-y="loi.dongYXuLyDuLieu"
          :dang-luu="dangLuu" :la-sua="laSua" @huy="router.push(veTruoc)"
        />
      </div>
    </template>
  </div>

  <WinDialog
    v-model:open="moRoiTrang" :title="t('tuyenDung.hoSo.form.roiTrang')" :message="t('thongBao.Q5007')" tone="danger"
    :confirm-text="t('tuyenDung.hoSo.form.boThayDoi')" :cancel-text="t('tuyenDung.hoSo.form.oLai')" @confirm="roiTrang"
  />
</template>
