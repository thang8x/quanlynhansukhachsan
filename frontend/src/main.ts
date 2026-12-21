import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { DefaultApolloClient } from '@vue/apollo-composable'
import App from './App.vue'
import { router } from './router'
import { apolloClient } from './plugins/apollo'
import { i18n } from './i18n'
import { caiDatZod } from './plugins/zod'
import { useTheme } from './composables/useTheme'
import './assets/main.css'

useTheme().apply() // áp dụng Sáng/Tối trước khi render để tránh nháy màn hình
caiDatZod()

createApp(App).provide(DefaultApolloClient, apolloClient).use(createPinia()).use(i18n).use(router).mount('#app')
