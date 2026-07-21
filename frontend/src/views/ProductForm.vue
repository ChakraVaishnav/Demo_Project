<template>
  <div class="product-form">
    <b-card no-body class="shadow-sm border-0 max-w-800 mx-auto" style="max-width: 800px;">
      <template #header>
        <div class="bg-white py-2">
          <h5 class="mb-0 text-theme-green fw-bold">
            <i class="bi" :class="isEdit ? 'bi-pencil-square' : 'bi-plus-circle'"></i>
            {{ isEdit ? 'Edit Product' : 'Add New Product' }}
          </h5>
        </div>
      </template>

      <b-card-body class="bg-light p-4">
        
        <div v-if="loading" class="text-center py-5 text-muted">
          <div class="spinner-border mb-2" role="status"></div>
          <div>Loading product data...</div>
        </div>
        
        <b-form v-else @submit.prevent="saveProduct" class="row g-3">
          <!-- Product Name -->
          <b-form-group class="col-md-12" label-class="fw-bold">
            <template #label>Product Name <span class="text-danger">*</span></template>
            <b-form-input v-model="product.productName" required maxlength="40"></b-form-input>
            <b-form-text class="text-danger" v-if="errors.productName">{{ errors.productName[0] }}</b-form-text>
          </b-form-group>
          
          <!-- Supplier -->
          <b-form-group label="Supplier" label-class="fw-bold" class="col-md-6">
            <b-form-select v-model.number="product.supplierId">
              <b-form-select-option value="">-- Select Supplier --</b-form-select-option>
              <b-form-select-option v-for="s in suppliers" :key="s.supplierId" :value="s.supplierId">
                {{ s.companyName }}
              </b-form-select-option>
            </b-form-select>
          </b-form-group>
          
          <!-- Category -->
          <b-form-group label="Category" label-class="fw-bold" class="col-md-6">
            <b-form-select v-model.number="product.categoryId">
              <b-form-select-option value="">-- Select Category --</b-form-select-option>
              <b-form-select-option v-for="c in categories" :key="c.categoryId" :value="c.categoryId">
                {{ c.categoryName }}
              </b-form-select-option>
            </b-form-select>
          </b-form-group>
          
          <!-- Quantity Per Unit -->
          <b-form-group label="Quantity Per Unit" label-class="fw-bold" class="col-md-6">
            <b-form-input v-model="product.quantityPerUnit" maxlength="20"></b-form-input>
          </b-form-group>
          
          <!-- Unit Price -->
          <b-form-group label="Unit Price" label-class="fw-bold" class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">$</span>
              <b-form-input type="number" step="0.01" v-model.number="product.unitPrice"></b-form-input>
            </div>
          </b-form-group>
          
          <!-- Units In Stock -->
          <b-form-group label="Units In Stock" label-class="fw-bold" class="col-md-4">
            <b-form-input type="number" v-model.number="product.unitsInStock"></b-form-input>
          </b-form-group>
          
          <!-- Units On Order -->
          <b-form-group label="Units On Order" label-class="fw-bold" class="col-md-4">
            <b-form-input type="number" v-model.number="product.unitsOnOrder"></b-form-input>
          </b-form-group>
          
          <!-- Reorder Level -->
          <b-form-group label="Reorder Level" label-class="fw-bold" class="col-md-4">
            <b-form-input type="number" v-model.number="product.reorderLevel"></b-form-input>
          </b-form-group>
          
          <!-- Discontinued -->
          <b-form-group class="col-12 mt-4">
            <b-form-checkbox switch v-model="product.discontinued" size="lg">
              <span class="fw-bold" :class="product.discontinued ? 'text-danger' : ''">
                {{ product.discontinued ? 'Product is Discontinued' : 'Active Product' }}
              </span>
            </b-form-checkbox>
          </b-form-group>
          
          <hr class="my-4">
          
          <!-- Buttons -->
          <div class="col-12 text-end">
            <b-button variant="light" class="border me-2 px-4" @click="$router.push('/')">
              Cancel
            </b-button>
            <b-button type="submit" variant="success" class="px-5 text-white" style="background-color: #10b981; border: none;" :disabled="saving">
              <span class="spinner-border spinner-border-sm me-2" v-if="saving" role="status"></span>
              <i class="bi bi-save me-1" v-else></i>
              {{ saving ? 'Saving...' : 'Save Product' }}
            </b-button>
          </div>
        </b-form>
      </b-card-body>
    </b-card>
  </div>
</template>

<script>
import api from '../services/api'

export default {
  name: 'ProductForm',
  props: ['id'], // Captured from router for Edit
  data() {
    return {
      product: {
        productName: '',
        supplierId: '',
        categoryId: '',
        quantityPerUnit: '',
        unitPrice: null,
        unitsInStock: null,
        unitsOnOrder: null,
        reorderLevel: null,
        discontinued: false
      },
      suppliers: [],
      categories: [],
      isEdit: false,
      loading: false,
      saving: false,
      errors: {}
    }
  },
  async mounted() {
    this.isEdit = !!this.id;
    await this.loadDropdowns();
    
    if (this.isEdit) {
      await this.loadProduct();
    }
  },
  methods: {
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
    async loadProduct() {
      this.loading = true;
      try {
        const res = await api.getProduct(this.id);
        const p = res.data;
        // Map nulls appropriately or keep as is
        this.product = {
          productName: p.productName,
          supplierId: p.supplierId || '',
          categoryId: p.categoryId || '',
          quantityPerUnit: p.quantityPerUnit,
          unitPrice: p.unitPrice,
          unitsInStock: p.unitsInStock,
          unitsOnOrder: p.unitsOnOrder,
          reorderLevel: p.reorderLevel,
          discontinued: p.discontinued
        };
      } catch (err) {
        console.error('Error loading product:', err);
        alert('Failed to load product details.');
        this.$router.push('/');
      } finally {
        this.loading = false;
      }
    },
    async saveProduct() {
      this.saving = true;
      this.errors = {};
      
      // Clean up empty strings to null for integers/decimals
      const payload = { ...this.product };
      if (payload.supplierId === '') payload.supplierId = null;
      if (payload.categoryId === '') payload.categoryId = null;
      
      try {
        if (this.isEdit) {
          await api.updateProduct(this.id, payload);
        } else {
          await api.createProduct(payload);
        }
        this.$router.push('/');
      } catch (err) {
        console.error('Error saving product:', err);
        if (err.response && err.response.status === 400 && err.response.data.errors) {
          this.errors = err.response.data.errors;
        } else {
          alert('An error occurred while saving the product.');
        }
      } finally {
        this.saving = false;
      }
    }
  }
}
</script>
