<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute } from 'vue-router'
import { ChevronDown } from 'lucide-vue-next'
import { layMenuHienThi, type NhomMenu } from '@/config/menu'
import { useXacThucStore } from '@/stores/useXacThucStore'
import SidebarMucMenu from './SidebarMucMenu.vue'
import SidebarTimKiem from './SidebarTimKiem.vue'

/**
 * Sidebar Win11 (NavigationView): Acrylic, ô tìm trên cùng, nhóm "tren" cuộn được, cụm "chan" (Hệ thống) ở đáy.
 * `thuGon`: thanh icon 48px (tooltip tên mục). Nhóm toàn mục "Sắp có" thu gọn mặc định, nhớ trong localStorage.
 */
const props = defineProps<{ thuGon?: boolean }>()
const emit = defineEmits<{ chon: [] }>()

const xacThuc = useXacThucStore()
const route = useRoute()
const tuKhoa = ref('')

const menu = computed(() => layMenuHienThi(xacThuc.nguoiDung))
const nhomTren = computed(() => menu.value.filter((n) => n.viTri === 'tren'))
const nhomChan = computed(() => menu.value.filter((n) => n.viTri === 'chan'))

const KHOA_NHOM_MO = 'hotelhr.nhomMenuMo'
function docNhomMo(): Record<string, boolean> {
  try {
    const giaTri: unknown = JSON.parse(localStorage.getItem(KHOA_NHOM_MO) ?? '{}')
    return typeof giaTri === 'object' && giaTri !== null ? (giaTri as Record<string, boolean>) : {}
  } catch {
    return {}
  }
}
const nhomMo = ref<Record<string, boolean>>(docNhomMo())

function dangMo(nhom: NhomMenu): boolean {
  if (props.thuGon || !nhom.ten) return true
  if (nhom.muc.some((m) => m.routeName === route.name)) return true
  return nhomMo.value[nhom.ma] ?? nhom.muc.some((m) => m.trangThai === 'san-sang')
}

function batTatNhom(nhom: NhomMenu): void {
  nhomMo.value = { ...nhomMo.value, [nhom.ma]: !dangMo(nhom) }
  try {
    localStorage.setItem(KHOA_NHOM_MO, JSON.stringify(nhomMo.value))
  } catch {
    /* bỏ qua */
  }
}
</script>

<template>
  <nav
    aria-label="Menu chính"
    class="win-acrylic flex h-full flex-col border-r border-stroke"
    :class="props.thuGon ? 'w-12 items-center px-1.5' : 'w-[260px] px-2'"
  >
    <div v-if="!props.thuGon" class="pt-3 pb-2">
      <SidebarTimKiem v-model="tuKhoa" :menu="menu" @chon="emit('chon')" />
    </div>

    <template v-if="!tuKhoa || props.thuGon">
      <div class="flex min-h-0 flex-1 flex-col gap-0.5 overflow-y-auto py-2" :class="{ 'items-center': props.thuGon }">
        <section v-for="nhom in nhomTren" :key="nhom.ma" class="flex flex-col gap-0.5" :aria-label="nhom.ten">
          <template v-if="nhom.ten">
            <hr v-if="props.thuGon" class="my-1.5 w-6 border-stroke" />
            <button
              v-else
              type="button"
              class="mt-3 flex h-7 items-center justify-between rounded-md px-3 text-xs font-semibold text-fg-muted hover:bg-subtle"
              :aria-expanded="dangMo(nhom)"
              @click="batTatNhom(nhom)"
            >
              {{ nhom.ten }}
              <ChevronDown
                :size="14"
                :stroke-width="1.75"
                class="transition-transform duration-150"
                :class="{ '-rotate-90': !dangMo(nhom) }"
                aria-hidden="true"
              />
            </button>
          </template>
          <template v-if="dangMo(nhom)">
            <SidebarMucMenu v-for="muc in nhom.muc" :key="muc.ma" :muc="muc" :thu-gon="props.thuGon" @chon="emit('chon')" />
          </template>
        </section>
      </div>

      <div v-if="nhomChan.length" class="flex flex-col gap-0.5 border-t border-stroke py-2" :class="{ 'items-center': props.thuGon }">
        <section v-for="nhom in nhomChan" :key="nhom.ma" class="flex flex-col gap-0.5" :aria-label="nhom.ten">
          <button
            v-if="nhom.ten && !props.thuGon"
            type="button"
            class="flex h-7 items-center justify-between rounded-md px-3 text-xs font-semibold text-fg-muted hover:bg-subtle"
            :aria-expanded="dangMo(nhom)"
            @click="batTatNhom(nhom)"
          >
            {{ nhom.ten }}
            <ChevronDown
              :size="14"
              :stroke-width="1.75"
              class="transition-transform duration-150"
              :class="{ '-rotate-90': !dangMo(nhom) }"
              aria-hidden="true"
            />
          </button>
          <template v-if="dangMo(nhom)">
            <SidebarMucMenu v-for="muc in nhom.muc" :key="muc.ma" :muc="muc" :thu-gon="props.thuGon" @chon="emit('chon')" />
          </template>
        </section>
      </div>
    </template>
  </nav>
</template>
