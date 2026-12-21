<script setup lang="ts">
import { ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { CheckCheck, Undo2 } from 'lucide-vue-next'
import { WinButton } from '@/components/ui'
import DialogYKien from './DialogYKien.vue'
import { useDeNghiChoDuyet } from '@/composables/useHoSoTuyenDung'
import { useQuyTrinhTuyenDung } from '@/composables/useQuyTrinhTuyenDung'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Đề nghị lương vượt khung chờ GM duyệt (BR-23) – nằm trong nhóm "Cần tôi xử lý" của GM. */
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { danhSach } = useDeNghiChoDuyet(true)
const { dangLuu, duyetDeNghiAsync, traLaiDeNghiAsync } = useQuyTrinhTuyenDung()

type DeNghi = (typeof danhSach.value)[number]
const traLai = ref<DeNghi | null>(null)
const moTraLai = ref(false)

async function duyet(d: DeNghi): Promise<void> {
  try {
    await duyetDeNghiAsync(d)
    thongBao.thanhCong(t('thongBao.N5015', { trangThai: t('tuyenDung.enum.trangThaiDeNghi.DA_GUI') }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
async function xacNhanTraLai(yKien: string | null): Promise<void> {
  await traLaiDeNghiAsync(traLai.value!, yKien ?? '')
  thongBao.thanhCong(t('thongBao.N5015', { trangThai: t('tuyenDung.enum.trangThaiDeNghi.NHAP') }))
}
</script>

<template>
  <section v-if="danhSach.length > 0" class="win-layer flex flex-col gap-2 p-4" :aria-label="t('tuyenDung.deNghi.choDuyet')">
    <h3 class="text-base font-semibold text-fg">{{ t('tuyenDung.deNghi.choDuyet') }}</h3>
    <ul class="flex flex-col divide-y divide-stroke">
      <li v-for="d in danhSach" :key="d.id" class="flex flex-wrap items-center gap-3 py-2.5">
        <div class="min-w-0 flex-1">
          <RouterLink :to="{ name: 'nhan-su.tuyen-dung.ho-so', params: { id: d.hoSo.id } }" class="font-semibold text-fg hover:text-accent hover:underline">
            {{ d.hoSo.hoTen }}
          </RouterLink>
          <p class="text-sm text-fg-muted">
            {{ d.chucDanh.ten }}, {{ d.boPhan.ten }} – <span class="tabular-nums text-fg">{{ dinhDangTien(d.luongChinhThuc) }}</span>
          </p>
          <p class="text-xs text-warning-fg">{{ d.lyDoCanDuyet.map((x) => t(`tuyenDung.deNghi.lyDoCanDuyet.${x}`)).join('; ') }}</p>
        </div>
        <WinButton size="sm" variant="accent" :icon="CheckCheck" :loading="dangLuu" @click="duyet(d)">{{ t('tuyenDung.deNghi.hanhDong.duyet') }}</WinButton>
        <WinButton size="sm" :icon="Undo2" @click="traLai = d; moTraLai = true">{{ t('tuyenDung.deNghi.hanhDong.traLai') }}</WinButton>
      </li>
    </ul>
  </section>
  <DialogYKien
    v-model:open="moTraLai" :title="t('tuyenDung.deNghi.dialog.traLai')" :xac-nhan="t('tuyenDung.deNghi.hanhDong.traLai')"
    bat-buoc :thuc-hien="xacNhanTraLai"
  />
</template>
