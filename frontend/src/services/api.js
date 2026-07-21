import axios from 'axios';

// We could use environment variables for this in a real app
const API_BASE_URL = 'http://localhost:5019/api';

const api = axios.create({
    baseURL: API_BASE_URL,
    headers: {
        'Content-Type': 'application/json'
    }
});

export default {
    searchProducts(params) {
        return api.get('/products/search', { params });
    },
    getProduct(id) {
        return api.get(`/products/${id}`);
    },
    createProduct(data) {
        return api.post('/products', data);
    },
    updateProduct(id, data) {
        return api.put(`/products/${id}`, data);
    },
    deleteProduct(id) {
        return api.delete(`/products/${id}`);
    },
    getCategories() {
        return api.get('/categories');
    },
    getSuppliers() {
        return api.get('/suppliers');
    }
}
