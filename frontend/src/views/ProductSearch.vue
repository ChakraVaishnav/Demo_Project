<template>
  <div class="product-search">
    
    <!-- Search Filters Card -->
    <b-card no-body class="shadow border-0 mb-4 rounded-4" style="border-radius: 1rem !important; overflow: hidden;">
      <template #header>
        <div class="bg-white py-2 d-flex justify-content-between align-items-center cursor-pointer" @click="toggleFilters">
          <h6 class="mb-0 text-dark fw-bold d-flex align-items-center">
            <i class="bi bi-funnel text-muted me-2"></i> Search Filters
          </h6>
          <span class="text-muted small">
            <i class="bi" :class="showFilters ? 'bi-chevron-up' : 'bi-chevron-down'"></i> 
            {{ showFilters ? 'Hide Filters' : 'Show Filters' }}
          </span>
        </div>
      </template>
      
      <b-card-body class="bg-white border-top pt-3" v-show="showFilters">
        <b-form @submit.prevent="performSearch" class="row g-3">
          <b-form-group label="Product ID" label-class="text-muted small fw-bold text-uppercase" class="col-md-2">
            <b-form-input type="number" size="sm" class="border-light-subtle" v-model.number="search.productId"></b-form-input>
          </b-form-group>
          
          <b-form-group label="Product Name" label-class="text-muted small fw-bold text-uppercase" class="col-md-4">
            <b-form-input size="sm" class="border-light-subtle" v-model="search.productName"></b-form-input>
          </b-form-group>
          
          <b-form-group label="Supplier" label-class="text-muted small fw-bold text-uppercase" class="col-md-3">
            <b-form-select size="sm" class="border-light-subtle" v-model.number="search.supplierId">
              <b-form-select-option value="">All Suppliers</b-form-select-option>
              <b-form-select-option v-for="s in suppliers" :key="s.supplierId" :value="s.supplierId">
                {{ s.companyName }}
              </b-form-select-option>
            </b-form-select>
          </b-form-group>
          
          <b-form-group label="Category" label-class="text-muted small fw-bold text-uppercase" class="col-md-3">
            <b-form-select size="sm" class="border-light-subtle" v-model.number="search.categoryId">
              <b-form-select-option value="">All Categories</b-form-select-option>
              <b-form-select-option v-for="c in categories" :key="c.categoryId" :value="c.categoryId">
                {{ c.categoryName }}
              </b-form-select-option>
            </b-form-select>
          </b-form-group>

          <b-form-group label="Qty / Unit" label-class="text-muted small fw-bold text-uppercase" class="col-md-2">
            <b-form-input size="sm" class="border-light-subtle" v-model="search.quantityPerUnit"></b-form-input>
          </b-form-group>
          
          <b-form-group label="Unit Price" label-class="text-muted small fw-bold text-uppercase" class="col-md-2">
            <b-form-input type="number" step="0.01" size="sm" class="border-light-subtle" v-model.number="search.unitPrice"></b-form-input>
          </b-form-group>
          
          <b-form-group label="In Stock" label-class="text-muted small fw-bold text-uppercase" class="col-md-2">
            <b-form-input type="number" size="sm" class="border-light-subtle" v-model.number="search.unitsInStock"></b-form-input>
          </b-form-group>
          
          <b-form-group label="On Order" label-class="text-muted small fw-bold text-uppercase" class="col-md-2">
            <b-form-input type="number" size="sm" class="border-light-subtle" v-model.number="search.unitsOnOrder"></b-form-input>
          </b-form-group>
          
          <b-form-group label="Reorder Level" label-class="text-muted small fw-bold text-uppercase" class="col-md-2">
            <b-form-input type="number" size="sm" class="border-light-subtle" v-model.number="search.reorderLevel"></b-form-input>
          </b-form-group>
          
          <b-form-group label="Status" label-class="text-muted small fw-bold text-uppercase" class="col-md-2">
            <b-form-select size="sm" class="border-light-subtle" v-model="search.discontinued">
              <b-form-select-option value="">Any</b-form-select-option>
              <b-form-select-option value="false">Active</b-form-select-option>
              <b-form-select-option value="true">Discontinued</b-form-select-option>
            </b-form-select>
          </b-form-group>

          <div class="col-12 text-end mt-3">
            <b-button variant="light" size="sm" class="border me-2 text-muted fw-medium" @click="clearSearch">
              Clear
            </b-button>
            <b-button type="submit" variant="success" size="sm" class="px-4 fw-medium text-white" style="background-color: #10b981; border: none;">
              Search
            </b-button>
          </div>
        </b-form>
      </b-card-body>
    </b-card>

    <!-- Results Table Card -->
    <b-card no-body class="shadow border-0 mb-5 rounded-4" style="border-radius: 1rem !important; overflow: hidden;">
      <template #header>
        <div class="bg-white py-2 d-flex justify-content-between align-items-center">
          <h6 class="mb-0 text-dark fw-bold">Results Table</h6>
          <b-badge variant="light" class="text-secondary rounded-pill fw-normal px-3 py-2 border">
            Showing {{ paginationStart }}-{{ paginationEnd }} of {{ totalRecords }} products
          </b-badge>
        </div>
      </template>
      
      <b-card-body class="p-0">
        <b-table 
          hover 
          :items="products" 
          :fields="fields" 
          :busy="loading"
          class="mb-0 custom-b-table"
          responsive
          show-empty
          empty-text="No products found."
          head-variant="light"
        >
          <template #table-busy>
            <div class="text-center text-theme-green my-5">
              <b-spinner class="align-middle"></b-spinner>
              <strong class="ms-2">Loading...</strong>
            </div>
          </template>

          <template #cell(productId)="data">
            <span class="text-muted">#{{ data.value }}</span>
          </template>

          <template #cell(productName)="data">
            <span class="fw-bold text-dark">{{ data.value }}</span>
          </template>

          <template #cell(supplierName)="data">
            <span class="text-muted small">{{ data.value }}</span>
          </template>

          <template #cell(categoryName)="data">
            <b-badge pill class="custom-badge-category" variant="light">{{ data.value || '-' }}</b-badge>
          </template>

          <template #cell(quantityPerUnit)="data">
            <span class="text-muted small">{{ data.value }}</span>
          </template>

          <template #cell(unitPrice)="data">
            <span class="fw-bold text-dark">{{ formatCurrency(data.value) }}</span>
          </template>

          <template #cell(unitsInStock)="data">
            <b-badge pill class="px-2 border" :class="getStockBadgeClass(data.value)" variant="light">
              {{ data.value || 0 }}
            </b-badge>
          </template>
          
          <template #cell(unitsOnOrder)="data">
            <span class="text-muted">{{ data.value || 0 }}</span>
          </template>
          
          <template #cell(reorderLevel)="data">
            <span class="text-muted">{{ data.value || 0 }}</span>
          </template>

          <template #cell(discontinued)="data">
            <b-badge pill v-if="data.value" class="custom-badge-danger" variant="light">Discontinued</b-badge>
            <b-badge pill v-else class="custom-badge-success" variant="light">Active</b-badge>
          </template>

          <template #cell(actions)="data">
            <div class="d-flex justify-content-center gap-2">
              <b-button :to="'/product/edit/' + data.item.productId" size="sm" variant="outline-light" class="text-primary border action-btn">
                <i class="bi bi-pencil"></i>
              </b-button>
              <b-button size="sm" variant="outline-light" class="text-danger border action-btn" @click="confirmDelete(data.item.productId, data.item.productName)">
                <i class="bi bi-trash"></i>
              </b-button>
            </div>
          </template>
        </b-table>
      </b-card-body>
      
      <!-- Pagination -->
      <template #footer v-if="totalPages > 1">
        <div class="bg-white py-2 d-flex justify-content-center">
          <b-pagination
            v-model="search.page"
            :total-rows="totalRecords"
            :per-page="search.pageSize"
            @update:modelValue="performSearch"
            size="sm"
            class="mb-0 custom-b-pagination"
            hide-goto-end-buttons
          ></b-pagination>
        </div>
      </template>
    </b-card>
  </div>
</template>

<script>
import api from '../services/api'

export default {
  name: 'ProductSearch',
  data() {
    return {
      search: {
        productId: '',
        productName: '',
        supplierId: '',
        categoryId: '',
        quantityPerUnit: '',
        unitPrice: '',
        unitsInStock: '',
        unitsOnOrder: '',
        reorderLevel: '',
        discontinued: '',
        page: 1,
        pageSize: 10
      },
      showFilters: true,
      products: [],
      suppliers: [],
      categories: [],
      totalRecords: 0,
      totalPages: 0,
      loading: false,
      fields: [
        { key: 'productId', label: 'ID' },
        { key: 'productName', label: 'PRODUCT NAME' },
        { key: 'supplierName', label: 'SUPPLIER' },
        { key: 'categoryName', label: 'CATEGORY' },
        { key: 'quantityPerUnit', label: 'QTY / UNIT' },
        { key: 'unitPrice', label: 'UNIT PRICE' },
        { key: 'unitsInStock', label: 'IN STOCK' },
        { key: 'unitsOnOrder', label: 'ON ORDER' },
        { key: 'reorderLevel', label: 'REORDER' },
        { key: 'discontinued', label: 'STATUS' },
        { key: 'actions', label: 'ACTIONS', class: 'text-center' }
      ]
    }
  },
  computed: {
    paginationStart() {
      if (this.totalRecords === 0) return 0;
      return (this.search.page - 1) * this.search.pageSize + 1;
    },
    paginationEnd() {
      const end = this.search.page * this.search.pageSize;
      return end > this.totalRecords ? this.totalRecords : end;
    }
  },
  mounted() {
    this.loadDropdowns();
    this.performSearch();
  },
  methods: {
    toggleFilters() {
      this.showFilters = !this.showFilters;
    },
    async loadDropdowns() {
      try {
        const [catRes, supRes] = await Promise.all([
          api.getCategories(),
          api.getSuppliers()
        ]);
        this.categories = catRes.data;
        this.suppliers = supRes.data;
      } catch (err) {
        console.error('Error loading dropdowns:', err);
      }
    },
    async performSearch() {
      this.loading = true;
      try {
        const params = {};
        for (const [key, value] of Object.entries(this.search)) {
          if (value !== '' && value !== null && value !== undefined) {
            params[key] = value;
          }
        }
        
        const res = await api.searchProducts(params);
        this.products = res.data.items;
        this.totalRecords = res.data.totalRecords;
        this.totalPages = res.data.totalPages;
        this.search.page = res.data.currentPage;
      } catch (err) {
        console.error('Error searching products:', err);
      } finally {
        this.loading = false;
      }
    },
    clearSearch() {
      this.search = {
        productId: '',
        productName: '',
        supplierId: '',
        categoryId: '',
        quantityPerUnit: '',
        unitPrice: '',
        unitsInStock: '',
        unitsOnOrder: '',
        reorderLevel: '',
        discontinued: '',
        page: 1,
        pageSize: 10
      };
      this.performSearch();
    },
    async confirmDelete(id, name) {
      if (confirm(`Are you sure you want to delete product "${name}"?`)) {
        try {
          await api.deleteProduct(id);
          this.performSearch();
        } catch (err) {
          console.error('Delete error:', err);
          alert('Failed to delete product.');
        }
      }
    },
    formatCurrency(value) {
      if (value === null || value === undefined) return '-';
      return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
    },
    getStockBadgeClass(stock) {
      if (!stock || stock === 0) return 'custom-badge-danger-soft';
      if (stock < 20) return 'custom-badge-warning-soft';
      return 'custom-badge-success-soft';
    }
  }
}
</script>

<style>
/* 
  Notice this is NOT scoped, because b-table classes are injected by bootstrap-vue-next 
  and we want our styles to hit the nested elements.
*/
.cursor-pointer {
  cursor: pointer;
}

.custom-b-table th {
  font-size: 0.7rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  color: #8c98a4;
  border-bottom: 1px solid #edf2f7 !important;
  padding: 1rem !important;
}

.custom-b-table td {
  padding: 1rem !important;
  font-size: 0.85rem;
  vertical-align: middle;
  border-bottom: 1px solid #f8f9fa;
}

.custom-badge-category {
  background-color: #f1f3f9 !important;
  color: #4a5568 !important;
  font-weight: 500;
  padding: 0.4rem 0.8rem !important;
}

.custom-badge-success {
  background-color: #d1fae5 !important;
  color: #065f46 !important;
  font-weight: 500;
  padding: 0.4rem 0.8rem !important;
}

.custom-badge-danger {
  background-color: #fee2e2 !important;
  color: #991b1b !important;
  font-weight: 500;
  padding: 0.4rem 0.8rem !important;
}

.custom-badge-success-soft {
  background-color: #d1fae5 !important;
  color: #059669 !important;
  font-weight: 600;
}

.custom-badge-warning-soft {
  background-color: #fef3c7 !important;
  color: #d97706 !important;
  font-weight: 600;
}

.custom-badge-danger-soft {
  background-color: #fee2e2 !important;
  color: #dc2626 !important;
  font-weight: 600;
}

.action-btn {
  width: 30px;
  height: 30px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 6px;
  background-color: white;
}
.action-btn:hover {
  background-color: #f8f9fa;
}

.custom-b-pagination .page-item .page-link {
  color: #6c757d;
  margin: 0 2px;
  border-radius: 6px !important;
  border: none;
}
.custom-b-pagination .page-item.active .page-link {
  background-color: #10b981 !important;
  color: white !important;
}
</style>
