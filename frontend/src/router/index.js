import { createRouter, createWebHistory } from 'vue-router'
import ProductSearch from '../views/ProductSearch.vue'
import ProductForm from '../views/ProductForm.vue'

const routes = [
  {
    path: '/',
    name: 'Search',
    component: ProductSearch
  },
  {
    path: '/product/add',
    name: 'AddProduct',
    component: ProductForm
  },
  {
    path: '/product/edit/:id',
    name: 'EditProduct',
    component: ProductForm,
    props: true
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
