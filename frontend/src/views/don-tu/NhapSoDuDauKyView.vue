<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft, Download, FileUp } from 'lucide-vue-next'
import { WinButton, WinFileUpload, WinInfoBar } from '@/components/ui'
import { useGhiSoDu } from '@/composables/useSoDuNghi'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { docLoiNhap, type DongLoiNhap } from '@/utils/formSoDu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Nhập số dư đầu kỳ (FR-PN-06 – module-4/05 §3.6): tải mẫu → chọn .xlsx → nhập. Tất cả hoặc không:
 * E7024 trả danh sách "dòng: MÃ" ⇒ bảng lỗi theo dòng. Nhập lại cùng tệp không ghi trùng (khóa nguồn DAUKY).
 */
const { t, te } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const ghi = useGhiSoDu()
const tep = ref<File[]>([])
const loiChung = ref('')
const dongLoi = ref<DongLoiNhap[]>([])
const ketQua = ref<{ soDong: number; moi: number } | null>(null)

const tenLoi = (ma: string) => (te(`soDu.nhap.maLoi.${ma}`) ? t(`soDu.nhap.maLoi.${ma}`) : ma)
const loiCapTep = computed(() => dongLoi.value.filter((d) => d.dong === 0))
const loiTheoDong = computed(() => dongLoi.value.filter((d) => d.dong > 0))

async function taiMau(): Promise<void> {
  try {
    await ghi.taiMauAsync()
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

async function nhap(): Promise<void> {
  const f = tep.value[0]
  if (!f) return
  loiChung.value = ''
  dongLoi.value = []
  ketQua.value = null
  try {
    const kq = await ghi.nhapDauKyAsync(f)
    ketQua.value = { soDong: kq.soDong, moi: kq.soButToanMoi }
    tep.value = []
    thongBao.thanhCong(t('thongBao.N7015', { n: kq.soDong }))
  } catch (e) {
    const l = chuanHoaLoi(e)
    dongLoi.value = l.ma === 'NHAP_SO_DU_LOI' ? docLoiNhap(l.chiTiet) : []
    loiChung.value = l.message
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="router.push({ name: 'don-tu.so-du' })">
        {{ t('soDu.chiTiet.quayLai') }}
      </WinButton>
    </div>
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('soDu.nhap.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('soDu.nhap.moTa') }}</p>
    </header>

    <ol class="grid max-w-3xl gap-3">
      <li class="win-layer flex flex-wrap items-center gap-4 p-4">
        <span class="flex size-7 shrink-0 items-center justify-center rounded-full bg-accent-soft text-sm font-semibold text-accent">1</span>
        <p class="min-w-0 flex-1 text-sm text-fg">{{ t('soDu.nhap.buoc1') }}</p>
        <WinButton :icon="Download" :loading="ghi.dangTaiMau.value" @click="taiMau">{{ t('soDu.nhap.taiMau') }}</WinButton>
      </li>
      <li class="win-layer flex flex-col gap-3 p-4">
        <div class="flex items-center gap-4">
          <span class="flex size-7 shrink-0 items-center justify-center rounded-full bg-accent-soft text-sm font-semibold text-accent">2</span>
          <p class="text-sm text-fg">{{ t('soDu.nhap.buoc2') }}</p>
        </div>
        <WinFileUpload v-model="tep" :label="t('soDu.nhap.chonTep')" :duoi-cho-phep="['xlsx']" :dung-luong-toi-da-m-b="5" />
        <div>
          <WinButton variant="accent" :icon="FileUp" :disabled="!tep.length" :loading="ghi.dangLuu.value" @click="nhap">
            {{ t('soDu.nhap.nhap') }}
          </WinButton>
        </div>
      </li>
    </ol>

    <WinInfoBar
      v-if="ketQua" severity="success" class="max-w-3xl"
      :message="t('soDu.nhap.ketQua', { soDong: ketQua.soDong, moi: ketQua.moi })"
    />
    <section v-if="loiChung" class="flex max-w-3xl flex-col gap-2">
      <WinInfoBar severity="error" :title="dongLoi.length ? t('soDu.nhap.loiTieuDe') : undefined" :message="dongLoi.length ? undefined : loiChung">
        <ul v-if="loiCapTep.length" class="mt-1 text-sm">
          <li v-for="d in loiCapTep" :key="d.ma">{{ tenLoi(d.ma) }}</li>
        </ul>
      </WinInfoBar>
      <div v-if="loiTheoDong.length" class="win-layer max-h-80 overflow-auto p-0">
        <ul class="divide-y divide-stroke text-sm" :aria-label="t('soDu.nhap.loiTieuDe')">
          <li v-for="(d, i) in loiTheoDong" :key="i" class="px-4 py-2 text-fg">
            {{ t('soDu.nhap.loiDong', { dong: d.dong, loi: tenLoi(d.ma) }) }}
          </li>
        </ul>
      </div>
    </section>
  </div>
</template>
