<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { Search, X } from 'lucide-vue-next'
import { timMucMenu, type MucMenu, type NhomMenu } from '@/config/menu'
import { chuanHoaTimKiem } from '@/composables/useDataTable'

/**
 * Ô "Tìm chức năng": tìm không dấu theo tên + từ khóa, kết quả phẳng có highlight.
 * Phím tắt Ctrl+K hoặc `/` để focus; ↑↓ chọn, Enter mở, Esc xóa.
 */
const props = defineProps<{ menu: readonly NhomMenu[] }>()
const emit = defineEmits<{ chon: [] }>()
const tuKhoa = defineModel<string>({ default: '' })

const router = useRouter()
const oNhap = ref<HTMLInputElement | null>(null)
const viTri = ref(0)
const ketQua = computed(() => timMucMenu(props.menu, tuKhoa.value))
watch(tuKhoa, () => (viTri.value = 0))

/** Chuẩn hóa từng ký tự (tiếng Việt dựng sẵn ⇒ 1 ký tự → 1 ký tự) để highlight đúng vị trí trên chuỗi gốc. */
function tachHighlight(ten: string): [string, string, string] {
  const kyTu = [...ten]
  const chuan = kyTu.map((c) => chuanHoaTimKiem(c) || ' ').join('')
  const q = chuanHoaTimKiem(tuKhoa.value)
  const i = chuan.indexOf(q)
  if (i < 0 || !q) return [ten, '', '']
  return [kyTu.slice(0, i).join(''), kyTu.slice(i, i + q.length).join(''), kyTu.slice(i + q.length).join('')]
}

function mo(muc: MucMenu | undefined): void {
  if (!muc) return
  void router.push({ name: muc.routeName })
  tuKhoa.value = ''
  emit('chon')
}

function onKeydown(e: KeyboardEvent): void {
  const n = ketQua.value.length
  if (e.key === 'ArrowDown' && n) {
    e.preventDefault()
    viTri.value = (viTri.value + 1) % n
  } else if (e.key === 'ArrowUp' && n) {
    e.preventDefault()
    viTri.value = (viTri.value - 1 + n) % n
  } else if (e.key === 'Enter') {
    e.preventDefault()
    mo(ketQua.value[viTri.value])
  } else if (e.key === 'Escape') {
    tuKhoa.value = ''
  }
}

function phimTatToanCuc(e: KeyboardEvent): void {
  const dangGo = e.target instanceof HTMLElement && /^(INPUT|TEXTAREA|SELECT)$/.test(e.target.tagName)
  if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
    e.preventDefault()
    oNhap.value?.focus()
  } else if (e.key === '/' && !dangGo) {
    e.preventDefault()
    oNhap.value?.focus()
  }
}

onMounted(() => window.addEventListener('keydown', phimTatToanCuc))
onBeforeUnmount(() => window.removeEventListener('keydown', phimTatToanCuc))
</script>

<template>
  <div class="flex flex-col gap-1">
    <div
      class="flex h-8 items-center gap-2 rounded-md border border-stroke border-b-stroke-strong bg-control px-2.5 focus-within:border-b-2 focus-within:border-b-accent"
    >
      <Search :size="14" :stroke-width="1.75" class="shrink-0 text-fg-muted" aria-hidden="true" />
      <input
        ref="oNhap"
        v-model="tuKhoa"
        type="search"
        placeholder="Tìm chức năng"
        aria-label="Tìm chức năng"
        aria-controls="kq-tim-menu"
        :aria-activedescendant="ketQua.length ? `kq-tim-${viTri}` : undefined"
        class="min-w-0 flex-1 bg-transparent text-sm outline-none placeholder:text-fg-subtle [&::-webkit-search-cancel-button]:hidden"
        @keydown="onKeydown"
      />
      <button v-if="tuKhoa" type="button" class="text-fg-muted hover:text-fg" aria-label="Xóa tìm kiếm" @click="tuKhoa = ''">
        <X :size="14" :stroke-width="1.75" />
      </button>
      <kbd v-else class="hidden rounded border border-stroke px-1 text-[10px] text-fg-subtle sm:inline">Ctrl K</kbd>
    </div>

    <ul v-if="tuKhoa" id="kq-tim-menu" role="listbox" aria-label="Kết quả tìm chức năng" class="flex flex-col gap-0.5 py-1">
      <li
        v-for="(muc, i) in ketQua"
        :id="`kq-tim-${i}`"
        :key="muc.ma"
        role="option"
        :aria-selected="i === viTri"
        class="flex h-9 cursor-pointer items-center gap-3 rounded-md px-3 text-sm transition-colors duration-150"
        :class="i === viTri ? 'bg-subtle-hover' : 'hover:bg-subtle'"
        @mousedown.prevent="mo(muc)"
        @mouseenter="viTri = i"
      >
        <component :is="muc.icon" :size="16" :stroke-width="1.75" class="shrink-0" aria-hidden="true" />
        <span class="truncate">
          <template v-for="(phan, j) in tachHighlight(muc.ten)" :key="j">
            <mark v-if="j === 1" class="rounded-sm bg-accent-soft font-semibold text-accent">{{ phan }}</mark>
            <template v-else>{{ phan }}</template>
          </template>
        </span>
      </li>
      <li v-if="!ketQua.length" class="px-3 py-2 text-xs text-fg-muted">Không có chức năng phù hợp.</li>
    </ul>
  </div>
</template>
