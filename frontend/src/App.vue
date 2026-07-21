<template>
  <div id="app">
    <b-navbar toggleable="lg" variant="white" class="shadow-sm py-3 px-4">
      <b-navbar-brand to="/" class="d-flex align-items-center fw-bold text-dark">
        <div class="logo-box me-2 d-flex align-items-center justify-content-center text-white bg-theme-green rounded">
          <i class="bi bi-box-seam"></i>
        </div>
        Nothwind DB Admin
      </b-navbar-brand>
      
      <b-navbar-nav class="ms-auto d-flex flex-row align-items-center">
        <b-button to="/" variant="light" class="btn-light-green text-theme-green rounded-pill px-3 py-1 me-3 fw-medium d-flex align-items-center" style="font-size: 0.9rem;">
          <i class="bi bi-search me-2"></i> Search Products
        </b-button>
        <b-button to="/product/add" variant="link" class="text-secondary text-decoration-none fw-medium d-flex align-items-center btn-hover-light" style="font-size: 0.9rem;">
          <i class="bi bi-plus me-1 fs-5"></i> Add Product
        </b-button>
      </b-navbar-nav>
    </b-navbar>

    <b-container fluid class="px-4 py-4">
      <router-view></router-view>
    </b-container>
  </div>
</template>

<script>
export default {
  name: 'App'
}
</script>

<style>
@import url('https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap');

body {
  background-color: #f4f6f8;
  font-family: 'Inter', -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif;
  color: #333;
}

.bg-theme-green {
  background-color: #10b981;
}

.text-theme-green {
  color: #10b981;
}

.btn-light-green {
  background-color: #ecfdf5;
  border: none;
}
.btn-light-green:hover {
  background-color: #d1fae5;
  color: #059669;
}

.logo-box {
  width: 32px;
  height: 32px;
  font-size: 1.1rem;
}

.btn-hover-light:hover {
  background-color: #f8f9fa;
  color: #333 !important;
}

.card {
  border-radius: 8px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.04);
}
</style>
