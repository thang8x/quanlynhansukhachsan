<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { Lock } from 'lucide-vue-next'
import { WinButton, WinCheckbox, WinComboBox, WinInfoBar, WinSkeleton } from '@/components/ui'
import { useGhiVaiTro, useMaTranQuyen } from '@/composables/useVaiTro'
import type { PhamViDuLieu, QuyenCuaVaiTroFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'
import {
  LUA_CHON_PHAM_VI, datPhamVi, datQuyen, demThayDoi, nhomTheoPhanHe, quyenDaDoi, sangInputQuyen, taoBanNhap,
  type BanNhapQuyen,
} from '@/utils/maTranQuyen'

/**
 * Ma trận quyền của một vai trò (F2C.2 – module-2/05 §3.8): nhóm theo phân hệ, chọn phạm vi,
 * lưu theo lô. Quyền được bảo vệ của Admin hiển thị khóa 🔒.
 */
const props = defineProps<{ vaiTroId: number; tenVaiTro: string }>()
/** Số quyền đang đổi chưa lưu – view dùng để chặn rời trang / đổi vai trò. */
const soThayDoi = defineModel<number>('soThayDoi', { default: 0 })

const TOOLTIP_KHOA = 'Quyền quản trị bắt buộc của Admin – không thể gỡ để tránh mất quyền quản trị hệ thống.'

const { dong, loading, error } = useMaTranQuyen(() => props.vaiTroId)
const { dangLuu, capNhatQuyenAsync } = useGhiVaiTro()
const thongBao = useThongBaoStore()

const goc = ref<BanNhapQuyen>({})
const nhap = ref<BanNhapQuyen>({})
const loiLuu = ref('')
watch(dong, (ds) => {
  goc.value = taoBanNhap(ds)
  nhap.value = taoBanNhap(ds)
  loiLuu.value = ''
}, { immediate: true })

const nhom = computed(() => nhomTheoPhanHe(dong.value))
watch([goc, nhap], () => (soThayDoi.value = demThayDoi(goc.value, nhap.value)), { immediate: true, deep: true })

const daCap = (d: QuyenCuaVaiTroFieldsFragment): boolean => nhap.value[d.quyen.id]?.duocCap ?? false
const daDoi = (d: QuyenCuaVaiTroFieldsFragment): boolean => quyenDaDoi(goc.value, nhap.value, d.quyen.id)
const soCapTrongNhom = (ds: QuyenCuaVaiTroFieldsFragment[]): number => ds.filter(daCap).length

function bat(d: QuyenCuaVaiTroFieldsFragment, giaTri: boolean): void {
  if (d.khoaKhongGo) return
  nhap.value = datQuyen(nhap.value, d, giaTri)
}
function doiPhamVi(d: QuyenCuaVaiTroFieldsFragment, phamVi: PhamViDuLieu | null): void {
  if (d.khoaKhongGo || !phamVi) return
  nhap.value = datPhamVi(nhap.value, d.quyen.id, phamVi)
}

function huy(): void {
  nhap.value = { ...goc.value }
  loiLuu.value = ''
}

async function luu(): Promise<void> {
  loiLuu.value = ''
  try {
    await capNhatQuyenAsync(props.vaiTroId, sangInputQuyen(dong.value, nhap.value))
    thongBao.thanhCong('Đã lưu phân quyền', `${props.tenVaiTro}: ${soThayDoi.value} thay đổi`)
  } catch (e) {
    loiLuu.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinInfoBar severity="info" message="Thay đổi có hiệu lực ở lần làm mới phiên kế tiếp (tối đa 15 phút)." />
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinInfoBar v-if="loiLuu" severity="error" :message="loiLuu" />
    <WinSkeleton v-if="loading && !dong.length" :lines="10" />

    <section v-for="n in nhom" :key="n.phanHe" class="win-layer overflow-hidden" :aria-label="`Phân hệ ${n.phanHe}`">
      <header class="flex items-center justify-between border-b border-stroke bg-subtle px-4 py-2.5">
        <h3 class="text-sm font-semibold">{{ n.phanHe }}</h3>
        <span class="text-xs text-fg-muted">{{ soCapTrongNhom(n.dong) }}/{{ n.dong.length }} quyền</span>
      </header>
      <ul>
        <li
          v-for="d in n.dong"
          :key="d.quyen.id"
          class="flex flex-wrap items-center gap-3 border-b border-stroke px-4 py-2 transition-colors duration-150 last:border-b-0 hover:bg-subtle-hover"
          :class="{ 'bg-accent-soft/40': daDoi(d) }"
        >
          <span class="flex min-w-0 flex-1 items-center gap-2">
            <WinCheckbox
              :model-value="daCap(d)"
              :disabled="d.khoaKhongGo || dangLuu"
              :label="d.quyen.ten"
              @update:model-value="bat(d, $event)"
            />
            <span v-if="d.khoaKhongGo" class="flex shrink-0 items-center" :title="TOOLTIP_KHOA">
              <Lock :size="14" :stroke-width="1.75" class="text-fg-muted" aria-hidden="true" />
              <span class="sr-only">{{ TOOLTIP_KHOA }}</span>
            </span>
            <code class="hidden text-xs text-fg-muted sm:inline">{{ d.quyen.ma }}</code>
          </span>
          <WinComboBox
            v-if="d.quyen.coPhamVi && daCap(d)"
            :model-value="nhap[d.quyen.id]?.phamVi ?? null"
            :options="LUA_CHON_PHAM_VI"
            :disabled="d.khoaKhongGo || dangLuu"
            class="w-44"
            :aria-label="`Phạm vi dữ liệu của ${d.quyen.ten}`"
            @update:model-value="doiPhamVi(d, $event)"
          />
          <span v-else-if="daCap(d)" class="w-44 text-xs text-fg-muted">Không phân phạm vi</span>
        </li>
      </ul>
    </section>

    <div
      v-if="soThayDoi > 0"
      class="sticky bottom-0 flex items-center justify-between gap-3 rounded-lg border border-stroke bg-acrylic px-4 py-3 shadow-flyout backdrop-blur-xl"
      role="status"
    >
      <span class="text-sm font-semibold">Đã đổi {{ soThayDoi }} quyền</span>
      <span class="flex gap-2">
        <WinButton :disabled="dangLuu" @click="huy">Hủy</WinButton>
        <WinButton variant="accent" :loading="dangLuu" @click="luu">Lưu</WinButton>
      </span>
    </div>
  </div>
</template>
