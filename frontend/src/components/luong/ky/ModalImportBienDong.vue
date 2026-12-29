<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { CircleCheck } from 'lucide-vue-next'
import { WinBadge, WinButton, WinFileUpload, WinInfoBar, WinModal } from '@/components/ui'
import { useGhiBienDongLuong } from '@/composables/useBienDongLuong'
import type { ImportBienDongLuongMutation } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi, thongDiepTheoMa } from '@/utils/loi'

/**
 * Import biến động 2 bước (FR-BD-03, module-6/05 §3.4): chọn tệp ⇒ Kiểm tra (dry-run, bảng lỗi / cảnh báo theo dòng)
 * ⇒ Ghi (chỉ bật khi 0 lỗi). Backend all-or-nothing: còn lỗi thì `daGhi = false`, không dòng nào được ghi.
 */
type KetQua = NonNullable<NonNullable<ImportBienDongLuongMutation['importBienDongLuong']>['ketQua']>

const props = defineProps<{ kyLuongId: number }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiBienDongLuong()

const tep = ref<File[]>([])
const ketQua = ref<KetQua | null>(null)
const loiChung = ref('')
watch(open, (v) => {
  if (!v) return
  tep.value = []
  ketQua.value = null
  loiChung.value = ''
})
watch(tep, () => { ketQua.value = null })

const noiDung = (ma: string) => thongDiepTheoMa(ma, ma).noiDung
const coLoi = computed(() => (ketQua.value?.loi.length ?? 0) > 0)
const choGhi = computed(() => ketQua.value !== null && !coLoi.value && ketQua.value.soDongHopLe > 0)

async function goi(kiemTraTruoc: boolean): Promise<void> {
  const f = tep.value[0]
  if (!f) return
  loiChung.value = ''
  try {
    const kq = await ghi.importAsync(props.kyLuongId, f, kiemTraTruoc)
    if (!kiemTraTruoc && kq.daGhi) {
      thongBao.thanhCong(t('thongBao.N9015', { soDong: kq.soDongHopLe }))
      open.value = false
      return
    }
    ketQua.value = kq
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinModal v-model:open="open" :title="t('luong.import.tieuDe')" size="lg" :persistent="ghi.dangLuu.value">
    <div class="flex flex-col gap-4">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinFileUpload
        v-model="tep" :label="t('luong.import.chonTep')" :hint="t('luong.import.buoc1')" :duoi-cho-phep="['xlsx']"
        :dung-luong-toi-da-m-b="5" :disabled="ghi.dangLuu.value"
      />
      <template v-if="ketQua">
        <div class="flex flex-wrap items-center gap-2 text-sm">
          <span class="font-semibold tabular-nums">
            {{ t('luong.import.tomTat', { hopLe: ketQua.soDongHopLe, tong: ketQua.soDong }) }}
          </span>
          <WinBadge v-if="ketQua.loi.length" variant="danger" size="sm">{{ t('luong.import.soLoi', { n: ketQua.loi.length }) }}</WinBadge>
          <WinBadge v-if="ketQua.canhBao.length" variant="warning" size="sm">
            {{ t('luong.import.soCanhBao', { n: ketQua.canhBao.length }) }}
          </WinBadge>
        </div>
        <WinInfoBar v-if="coLoi" severity="error" :message="t('thongBao.E9017')" />
        <p v-else class="inline-flex items-center gap-2 text-sm text-success-fg">
          <CircleCheck class="size-4" :stroke-width="1.75" aria-hidden="true" />{{ t('luong.import.hopLeHet') }}
        </p>
        <section v-for="nhom in [{ ds: ketQua.loi, tieuDe: t('luong.import.bangLoi') }, { ds: ketQua.canhBao, tieuDe: t('luong.import.bangCanhBao') }]"
          v-show="nhom.ds.length" :key="nhom.tieuDe" class="flex flex-col gap-1"
        >
          <h3 class="text-sm font-semibold text-fg">{{ nhom.tieuDe }}</h3>
          <div class="max-h-56 overflow-auto rounded-lg border border-stroke">
            <table class="w-full text-sm">
              <thead class="sticky top-0 bg-card text-left text-xs text-fg-muted">
                <tr>
                  <th scope="col" class="w-16 px-3 py-2 text-right font-medium">{{ t('luong.import.dong') }}</th>
                  <th scope="col" class="w-32 px-3 py-2 font-medium">{{ t('luong.import.cot') }}</th>
                  <th scope="col" class="px-3 py-2 font-medium">{{ t('luong.import.noiDung') }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="(x, i) in nhom.ds" :key="i" class="border-t border-stroke">
                  <td class="px-3 py-1.5 text-right tabular-nums">{{ x.dong }}</td>
                  <td class="px-3 py-1.5 font-mono text-xs">{{ x.cot ?? '' }}</td>
                  <td class="px-3 py-1.5">{{ noiDung(x.ma) }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </section>
      </template>
    </div>
    <template #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.dong') }}</WinButton>
      <WinButton :disabled="!tep.length" :loading="ghi.dangLuu.value && !choGhi" @click="goi(true)">{{ t('luong.import.kiemTra') }}</WinButton>
      <WinButton variant="accent" :disabled="!choGhi" :loading="ghi.dangLuu.value && choGhi" @click="goi(false)">
        {{ t('luong.import.ghi', { soDong: ketQua?.soDongHopLe ?? 0 }) }}
      </WinButton>
    </template>
  </WinModal>
</template>
