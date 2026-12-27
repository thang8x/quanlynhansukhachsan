<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCheckbox, WinDatePicker, WinInfoBar, WinModal, WinSpinner } from '@/components/ui'
import { useGhiLich, useXemTruocPhanCaTuDong } from '@/composables/useLichLamViec'
import type { PhanCaTuDongInput } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay, dinhDangPhanTram, dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'
import { chenhLech, khoangHopLe, sapCongBang, tongThieu } from '@/utils/phanCaTuDong'

/**
 * Hộp thoại phân ca tự động (5F.2 – M5-AN-06 §5): chọn khoảng + tùy chọn ⇒ "Tính đề xuất" (xem trước, không ghi)
 * ⇒ xem tỷ lệ lấp định biên, ô thiếu, cân bằng ca đêm / cuối tuần ⇒ "Ghi bản nháp" (N8062, W8061 nếu còn thiếu).
 */
const props = defineProps<{
  boPhanId: number
  tuNgay: string
  denNgay: string
  nhanVien: readonly { nhanVienId: number; maNhanVien: string; hoTen: string }[]
  ca: readonly { id: number; ma: string }[]
}>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiLich()

const tu = ref('')
const den = ref('')
const dungKip = ref(true)
const ghiDe = ref(true)
const input = ref<PhanCaTuDongInput | null>(null)
watch(open, (v) => {
  if (!v) return
  tu.value = props.tuNgay
  den.value = props.denNgay
  dungKip.value = true
  ghiDe.value = true
  input.value = null
})
// Đổi tùy chọn ⇒ kết quả cũ không còn đúng, phải tính lại.
watch([tu, den, dungKip, ghiDe], () => { input.value = null })

const hopLe = computed(() => khoangHopLe(tu.value, den.value))
const loiKhoang = computed(() => (tu.value && den.value && !hopLe.value ? t('thongBao.E0011') : undefined))
function tinh(): void {
  input.value = { boPhanId: props.boPhanId, tuNgay: tu.value, denNgay: den.value, dungKipLamNen: dungKip.value, ghiDeNhapTuDong: ghiDe.value }
}
const { ketQua, loading, error } = useXemTruocPhanCaTuDong(input)

const tenNv = computed(() => new Map(props.nhanVien.map((n) => [n.nhanVienId, `${n.maNhanVien} – ${n.hoTen}`])))
const maCa = computed(() => new Map(props.ca.map((c) => [c.id, c.ma])))
const SO_DONG_THIEU = 8
const thieu = computed(() => ketQua.value?.oThieu ?? [])
const congBang = computed(() => sapCongBang(ketQua.value?.congBang ?? []))
const chenh = computed(() => chenhLech(congBang.value))

async function ghiNhap(): Promise<void> {
  if (!input.value) return
  try {
    const kq = await ghi.phanCaTuDongAsync(input.value)
    thongBao.thanhCong(t('thongBao.N8062', { n: kq.soOGhi }))
    const n = tongThieu(kq.oThieu)
    if (n) thongBao.canhBao(t('thongBao.W8061', { n: kq.oThieu.length }))
    open.value = false
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <WinModal v-model:open="open" :title="t('lich.tuDong.tieuDe')" size="lg" :persistent="ghi.dangLuu.value">
    <div class="flex flex-col gap-4">
      <p class="text-sm text-fg-muted">{{ t('lich.tuDong.moTa') }}</p>
      <div class="flex flex-wrap items-end gap-3">
        <WinDatePicker v-model="tu" :label="t('lich.tuDong.tuNgay')" required class="w-44" />
        <WinDatePicker v-model="den" :label="t('lich.tuDong.denNgay')" :error="loiKhoang" required class="w-44" />
        <WinButton :disabled="!hopLe || loading" @click="tinh">{{ t('lich.tuDong.tinh') }}</WinButton>
      </div>
      <div class="flex flex-wrap gap-x-6 gap-y-2">
        <WinCheckbox v-model="dungKip" :label="t('lich.tuDong.dungKip')" />
        <WinCheckbox v-model="ghiDe" :label="t('lich.tuDong.ghiDe')" />
      </div>

      <div v-if="input" class="flex min-h-16 flex-col gap-4" aria-live="polite">
        <WinSpinner v-if="loading" />
        <WinInfoBar v-else-if="error" severity="error" :message="chuanHoaLoi(error).message" />
        <template v-else-if="ketQua">
          <dl class="grid grid-cols-2 gap-px overflow-hidden rounded-lg border border-stroke bg-stroke sm:grid-cols-4">
            <div class="bg-card p-3">
              <dt class="text-xs text-fg-muted">{{ t('lich.tuDong.tyLe') }}</dt>
              <dd class="text-xl font-semibold tabular-nums" :class="ketQua.tyLeLapDinhBien < 100 ? 'text-warning-fg' : 'text-fg'">
                {{ dinhDangPhanTram(ketQua.tyLeLapDinhBien / 100) }}
              </dd>
            </div>
            <div class="bg-card p-3">
              <dt class="text-xs text-fg-muted">{{ t('lich.tuDong.soOGhi') }}</dt>
              <dd class="text-xl font-semibold tabular-nums text-fg">{{ dinhDangSo(ketQua.soOGhi) }}</dd>
            </div>
            <div class="bg-card p-3">
              <dt class="text-xs text-fg-muted">{{ t('lich.tuDong.soOBoQua') }}</dt>
              <dd class="text-xl font-semibold tabular-nums text-fg">{{ dinhDangSo(ketQua.soOBoQua) }}</dd>
            </div>
            <div class="bg-card p-3">
              <dt class="text-xs text-fg-muted">{{ t('lich.tuDong.soCanhBao') }}</dt>
              <dd class="text-xl font-semibold tabular-nums" :class="ketQua.canhBao.length ? 'text-warning-fg' : 'text-fg'">
                {{ dinhDangSo(ketQua.canhBao.length) }}
              </dd>
            </div>
          </dl>

          <section v-if="thieu.length" class="flex flex-col gap-1">
            <WinInfoBar severity="warning" :message="t('thongBao.W8061', { n: thieu.length })" />
            <h3 class="mt-1 text-sm font-semibold text-fg">{{ t('lich.tuDong.thieu') }}</h3>
            <ul class="grid gap-x-6 text-sm tabular-nums text-fg sm:grid-cols-2">
              <li v-for="o in thieu.slice(0, SO_DONG_THIEU)" :key="`${o.ngay}-${o.caId}`">
                {{ t('lich.tuDong.thieuDong', { ngay: dinhDangNgay(o.ngay), ca: maCa.get(o.caId) ?? o.caId, can: o.can, co: o.co }) }}
              </li>
            </ul>
            <p v-if="thieu.length > SO_DONG_THIEU" class="text-xs text-fg-muted">
              {{ t('lich.tuDong.xemThem', { n: thieu.length - SO_DONG_THIEU }) }}
            </p>
          </section>

          <section v-if="congBang.length" class="flex flex-col gap-2">
            <h3 class="text-sm font-semibold text-fg">{{ t('lich.tuDong.congBang') }}</h3>
            <div class="max-h-64 overflow-auto rounded-lg border border-stroke">
              <table class="w-full text-sm">
                <thead class="sticky top-0 bg-subtle text-left text-xs text-fg-muted">
                  <tr>
                    <th class="px-3 py-2 font-semibold">{{ t('lich.tuDong.cotNv') }}</th>
                    <th class="px-3 py-2 text-right font-semibold">{{ t('lich.tuDong.cotDem') }}</th>
                    <th class="px-3 py-2 text-right font-semibold">{{ t('lich.tuDong.cotCuoiTuan') }}</th>
                    <th class="px-3 py-2 text-right font-semibold">{{ t('lich.tuDong.cotGio') }}</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="c in congBang" :key="c.nhanVienId" class="border-t border-stroke transition-colors duration-150 hover:bg-subtle">
                    <td class="px-3 py-1.5 text-fg">{{ tenNv.get(c.nhanVienId) ?? c.nhanVienId }}</td>
                    <td class="px-3 py-1.5 text-right tabular-nums">{{ c.soCaDem }}</td>
                    <td class="px-3 py-1.5 text-right tabular-nums">{{ c.soNgayCuoiTuan }}</td>
                    <td class="px-3 py-1.5 text-right tabular-nums">{{ dinhDangSo(c.tongGio) }}</td>
                  </tr>
                </tbody>
                <tfoot class="border-t border-stroke-strong bg-subtle text-xs text-fg-muted">
                  <tr>
                    <td class="px-3 py-1.5">{{ t('lich.tuDong.chenh') }}</td>
                    <td class="px-3 py-1.5 text-right tabular-nums">{{ chenh.dem }}</td>
                    <td class="px-3 py-1.5 text-right tabular-nums">{{ chenh.cuoiTuan }}</td>
                    <td class="px-3 py-1.5 text-right tabular-nums">{{ dinhDangSo(chenh.gio) }}</td>
                  </tr>
                </tfoot>
              </table>
            </div>
          </section>
        </template>
      </div>
      <p v-if="input === null && hopLe" class="text-xs text-fg-muted">
        {{ dinhDangNgay(tu) }} – {{ dinhDangNgay(den) }}
      </p>
    </div>
    <template #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton
        variant="accent" :loading="ghi.dangLuu.value" :disabled="!input || loading || !ketQua || ketQua.soOGhi === 0"
        @click="ghiNhap"
      >
        {{ t('lich.tuDong.ghi') }}
      </WinButton>
    </template>
  </WinModal>
</template>
