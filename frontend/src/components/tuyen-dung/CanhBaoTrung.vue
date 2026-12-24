<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { CircleCheck } from 'lucide-vue-next'
import { WinInfoBar } from '@/components/ui'
import { useKiemTraTrung } from '@/composables/useHoSoTuyenDung'
import { chuanSdt, RE_CCCD, RE_EMAIL, RE_SDT } from '@/utils/formHoSoTuyenDung'

/**
 * Cảnh báo trùng ứng viên (BR-22) khi gõ SĐT / email / CCCD – trễ 500 ms, chỉ gửi giá trị đúng định dạng.
 * CCCD của NV đang làm ⇒ báo lỗi (backend sẽ chặn); NV đã nghỉ ⇒ gợi ý tái tuyển.
 */
/** `luonHien`: hiện cả trạng thái chưa nhập / không trùng (khung "trước khi lưu" của trang hồ sơ). */
const props = defineProps<{ soDienThoai: string; email: string; soCCCD: string; boQuaHoSoId: number | null; luonHien?: boolean }>()
const { t } = useI18n()

const bien = ref({ soCCCD: null as string | null, soDienThoai: null as string | null, email: null as string | null, boQuaHoSoId: props.boQuaHoSoId })
let hen: number | undefined
watch(() => [props.soDienThoai, props.email, props.soCCCD], () => {
  window.clearTimeout(hen)
  hen = window.setTimeout(() => {
    const sdt = chuanSdt(props.soDienThoai)
    bien.value = {
      soDienThoai: RE_SDT.test(sdt) ? sdt : null,
      email: RE_EMAIL.test(props.email.trim()) ? props.email.trim() : null,
      soCCCD: RE_CCCD.test(props.soCCCD.trim()) ? props.soCCCD.trim() : null,
      boQuaHoSoId: props.boQuaHoSoId,
    }
  }, 500)
}, { immediate: true })

const { ketQua } = useKiemTraTrung(bien)
const daCoGiaTri = computed(() => !!(bien.value.soDienThoai || bien.value.email || bien.value.soCCCD))
const soTrung = computed(() => (ketQua.value ? ketQua.value.hoSoTrung.length + ketQua.value.nhanVienTrung.length : 0))
</script>

<template>
  <template v-if="ketQua">
    <WinInfoBar v-if="ketQua.chan" severity="error" :message="t('thongBao.E5008')" />
    <WinInfoBar
      v-else-if="ketQua.laTaiTuyen && ketQua.nhanVienCu" severity="warning"
      :message="t('thongBao.W5002', { ten: ketQua.nhanVienCu.hoTen, ma: ketQua.nhanVienCu.maNhanVien })"
    />
    <div v-if="!ketQua.chan && soTrung > 0" class="rounded-lg border border-stroke bg-warning-bg/60 px-3 py-2 text-sm" role="status">
      <p class="font-semibold text-warning-fg">{{ t('tuyenDung.hoSo.trung.tieuDe') }}</p>
      <p class="text-fg-muted">{{ t('thongBao.W5001', { so: soTrung }) }}</p>
      <ul class="mt-1 list-disc pl-5 text-fg">
        <li v-for="h in ketQua.hoSoTrung" :key="`h${h.id}`">
          <RouterLink :to="{ name: 'nhan-su.tuyen-dung.ho-so', params: { id: h.id } }" class="text-accent hover:underline" target="_blank">
            {{ t('tuyenDung.hoSo.trung.hoSo', { ma: h.maHoSo, ten: h.hoTen, trangThai: t(`tuyenDung.enum.trangThaiHoSo.${h.trangThai}`) }) }}
          </RouterLink>
        </li>
        <li v-for="nv in ketQua.nhanVienTrung" :key="`n${nv.id}`">{{ t('tuyenDung.hoSo.trung.nhanVien', { ma: nv.maNhanVien, ten: nv.hoTen }) }}</li>
      </ul>
    </div>
  </template>
  <template v-if="props.luonHien">
    <p v-if="!daCoGiaTri" class="text-sm text-fg-muted">{{ t('tuyenDung.hoSo.trung.goiY') }}</p>
    <p v-else-if="ketQua && !ketQua.chan && !ketQua.laTaiTuyen && soTrung === 0" class="flex items-center gap-1.5 text-sm text-success-fg">
      <CircleCheck :size="15" :stroke-width="2" aria-hidden="true" />{{ t('tuyenDung.hoSo.trung.khongTrung') }}
    </p>
  </template>
</template>
