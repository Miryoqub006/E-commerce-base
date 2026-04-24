// API Configuration
const API_BASE_URL = 'http://localhost:5048/api';

/**
 * Api Service for interacting with the .NET Backend
 */
const ApiService = {
    
    // Setup fetch wrapper with default headers
    async request(endpoint, options = {}) {
        const url = `${API_BASE_URL}${endpoint}`;
        
        const headers = {
            'Content-Type': 'application/json',
            ...options.headers
        };

        // Add JWT token if available
        const token = localStorage.getItem('jwt_token');
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        try {
            const response = await fetch(url, {
                ...options,
                headers
            });

            if (!response.ok) {
                // Return a structured error
                const errorData = await response.text();
                throw new Error(errorData || `HTTP error! status: ${response.status}`);
            }

            // Return empty object for 204 No Content
            if (response.status === 204) return {};
            
            return await response.json();
        } catch (error) {
            console.error(`API Error on ${endpoint}:`, error);
            throw error;
        }
    },

    // Auth
    async login(loginDto) {
        return this.request('/Authentication/login', {
            method: 'POST',
            body: JSON.stringify(loginDto)
        });
    },

    async register(registerDto) {
        return this.request('/Authentication/register', {
            method: 'POST',
            body: JSON.stringify(registerDto)
        });
    },

    // Categories
    async getCategories() {
        return this.request('/Category/all');
    },

    async getCategoryById(id) {
        return this.request(`/Category/${id}`);
    },

    // Products (Assuming there is a product controller based on previous context)
    async getProducts() {
        // Fallback to mock data if API is not available or product controller is empty
        try {
            return await this.request('/Product/all');
        } catch (error) {
            console.warn("Using fallback mock products, real API failed", error);
            return this.getMockProducts();
        }
    },

    // Cart / Checkout
    async checkout(checkoutDto) {
        return this.request('/Cart/checkout', {
            method: 'POST',
            body: JSON.stringify(checkoutDto)
        });
    },

    // Mock Data for development UI
    getMockProducts() {
        return new Promise(resolve => {
            setTimeout(() => {
                resolve([
                    {
                        id: 'p1',
                        name: 'Evolvine Pro Max Headphones',
                        description: 'Active noise cancellation with 40-hour battery life and premium spatial audio.',
                        price: 299.99,
                        categoryId: 'c1',
                        categoryName: 'Audio'
                    },
                    {
                        id: 'p2',
                        name: 'Quantum X Smartwatch',
                        description: 'Health tracking, ECG, and seamless connectivity in an aerospace-grade titanium case.',
                        price: 349.50,
                        categoryId: 'c2',
                        categoryName: 'Wearables'
                    },
                    {
                        id: 'p3',
                        name: 'Aura Mechanical Keyboard',
                        description: 'Custom hot-swappable switches with RGB underglow and aluminum chassis.',
                        price: 159.00,
                        categoryId: 'c3',
                        categoryName: 'Accessories'
                    },
                    {
                        id: 'p4',
                        name: 'Vision VR Headset',
                        description: 'Next-gen virtual reality with 4K per eye resolution and eye-tracking.',
                        price: 599.00,
                        categoryId: 'c4',
                        categoryName: 'Gaming'
                    },
                    {
                        id: 'p5',
                        name: 'Sonic Wireless Earbuds',
                        description: 'Ultra-compact earbuds with dynamic drivers and sweat resistance.',
                        price: 129.99,
                        categoryId: 'c1',
                        categoryName: 'Audio'
                    },
                    {
                        id: 'p6',
                        name: 'Studio 4K Monitor',
                        description: '27-inch color accurate display perfect for creative professionals.',
                        price: 699.00,
                        categoryId: 'c5',
                        categoryName: 'Displays'
                    }
                ]);
            }, 800); // simulate network delay
        });
    },

    getMockCategories() {
        return new Promise(resolve => {
            setTimeout(() => {
                resolve([
                    { id: 'c1', name: 'Audio' },
                    { id: 'c2', name: 'Wearables' },
                    { id: 'c3', name: 'Accessories' },
                    { id: 'c4', name: 'Gaming' },
                    { id: 'c5', name: 'Displays' }
                ]);
            }, 300);
        });
    }
};
