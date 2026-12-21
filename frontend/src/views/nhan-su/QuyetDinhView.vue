<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinTabs } from '@/components/ui'
import BangQuyetDinh from '@/components/quyet-dinh/BangQuyetDinh.vue'
import FormQuyetDinh from '@/components/quyet-dinh/FormQuyetDinh.vue'
import { useQuyen } from '@/composables/useQuyen'
import { DS_LOAI_QUYET_DINH, DS_TRANG_THAI_QUYET_DINH, useDanhSachQuyetDinh } from '@/composables/useQuyetDinh'
import type { LoaiQuyetDinh, TrangThaiQuyetDinh } from '@/graphql/generated/graphql'
import type { TheTab } from '@/types/ui'
import type { GiaTriKhoiTaoQuyetDinh } from '@/utils/formQuyetDinh'

/**
 * Danh sách quyết định nhân sự (F2D.1 – module-2/05 §3.6). Tab theo trạng thái kèm số đếm.
 * `?tao=BO_NHIEM&nhanVienId=…&boPhanId=…` mở sẵn form tạo (lối tắt từ Tổ chức / hồ sơ NV).
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()
const duocTao = computed(() => coQuyen('QUYET_DINH.QUAN_LY'))

const ds = useDanhSachQuyetDinh()
const tabHienTai = computed({
  get: () => ds.tab.value as string,
  set: (v: string) => (ds.tab.value = v as 'tat-ca' | TrangThaiQuyetDinh),
})
const tabs = computed<TheTab[]>(() => [
  { key: 'tat-ca', label: t('chung.tatCa'), badge: ds.tongTatCa.value },
  ...DS_TRANG_THAI_QUYET_DINH.map((tt) => ({ key: tt, label: t(`quyetDinh.trangThai.${tt}`), badge: ds.soLuong.value[tt] })),
])

const moForm = ref(false)
const khoiTao = ref<GiaTriKhoiTaoQuyetDinh | null>(null)
function taoMoi(gt: GiaTriKhoiTaoQuyetDinh | null = null): void {
  khoiTao.value = gt
  moForm.value = true
}
function daTao(id: number): void {
  void router.push({ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id } })
}

onMounted(() => {
  const q = route.query
  const loai = typeof q.tao === 'string' ? (q.tao as LoaiQuyetDinh) : null
  if (!duocTao.value || !loai || !DS_LOAI_QUYET_DINH.includes(loai)) return
  const so = (v: unknown) => (typeof v === 'string' && /^\d+$/.test(v) ? Number(v) : null)
  taoMoi({ loai, nhanVienId: so(q.nhanVienId), boPhanId: so(q.boPhanId) })
  void router.replace({ query: {} })
})
</script>

<template>
  <div class="flex flex-col gap-2">
    <p class="text-sm text-fg-muted">{{ t('quyetDinh.moTa') }}</p>
    <WinTabs v-model="tabHienTai" :tabs="tabs" :aria-label="t('quyetDinh.tieuDe')">
      <template v-for="tab in tabs" :key="tab.key" #[`panel-${tab.key}`]>
        <BangQuyetDinh :ds="ds" :duoc-tao="duocTao" @tao-moi="taoMoi()" />
      </template>
    </WinTabs>
  </div>
  <FormQuyetDinh v-model:open="moForm" :quyet-dinh="null" :khoi-tao="khoiTao" @da-luu="daTao" />
</template>
