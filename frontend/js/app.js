// App State
const state = {
    products: [],
    categories: [],
    cart: [],
    currentCategory: 'all'
};

// DOM Elements
const elements = {
    productGrid: document.getElementById('productGrid'),
    categoryList: document.getElementById('categoryList'),
    cartBtn: document.getElementById('cartBtn'),
    cartCount: document.getElementById('cartCount'),
    cartOverlay: document.getElementById('cartOverlay'),
    closeCartBtn: document.getElementById('closeCartBtn'),
    cartItemsContainer: document.getElementById('cartItemsContainer'),
    cartTotalValue: document.getElementById('cartTotalValue'),
    checkoutBtn: document.getElementById('checkoutBtn'),
    searchInput: document.getElementById('searchInput'),
    loginBtn: document.getElementById('loginBtn'),
    authOverlay: document.getElementById('authOverlay'),
    closeAuthBtn: document.getElementById('closeAuthBtn'),
    authTabs: document.querySelectorAll('.auth-tab'),
    loginForm: document.getElementById('loginForm'),
    registerForm: document.getElementById('registerForm')
};

// Icons map for products
const iconsMap = {
    'Audio': 'fa-headphones',
    'Wearables': 'fa-clock',
    'Accessories': 'fa-keyboard',
    'Gaming': 'fa-gamepad',
    'Displays': 'fa-desktop',
    'default': 'fa-box'
};

// Initialize App
document.addEventListener('DOMContentLoaded', async () => {
    initAuthUI();
    initEventListeners();
    await loadData();
    renderCart();
});

// Check JWT on load
function initAuthUI() {
    const token = localStorage.getItem('jwt_token');
    if (token) {
        elements.loginBtn.innerHTML = '<i class="fa-solid fa-right-from-bracket"></i>';
        elements.loginBtn.title = 'Logout';
    } else {
        elements.loginBtn.innerHTML = '<i class="fa-solid fa-user"></i>';
        elements.loginBtn.title = 'Account';
    }
}

// Event Listeners
function initEventListeners() {
    // Auth Modal Toggle
    elements.loginBtn.addEventListener('click', () => {
        if (localStorage.getItem('jwt_token')) {
            localStorage.removeItem('jwt_token');
            initAuthUI();
            alert('Logged out successfully.');
        } else {
            elements.authOverlay.classList.add('active');
        }
    });

    elements.closeAuthBtn.addEventListener('click', () => {
        elements.authOverlay.classList.remove('active');
    });

    // Auth Tabs Toggle
    elements.authTabs.forEach(tab => {
        tab.addEventListener('click', (e) => {
            elements.authTabs.forEach(t => t.classList.remove('active'));
            e.target.classList.add('active');
            
            if (e.target.dataset.tab === 'login') {
                elements.loginForm.classList.remove('hidden');
                elements.registerForm.classList.add('hidden');
            } else {
                elements.loginForm.classList.add('hidden');
                elements.registerForm.classList.remove('hidden');
            }
        });
    });

    // Handle Forms
    elements.loginForm.addEventListener('submit', handleLogin);
    elements.registerForm.addEventListener('submit', handleRegister);

    // Cart Toggle
    elements.cartBtn.addEventListener('click', () => {
        elements.cartOverlay.classList.add('active');
    });

    elements.closeCartBtn.addEventListener('click', () => {
        elements.cartOverlay.classList.remove('active');
    });

    // Close overlays when clicking outside
    document.addEventListener('click', (e) => {
        if (e.target === elements.cartOverlay) elements.cartOverlay.classList.remove('active');
        if (e.target === elements.authOverlay) elements.authOverlay.classList.remove('active');
    });

    // Search functionality
    elements.searchInput.addEventListener('input', (e) => {
        const searchTerm = e.target.value.toLowerCase();
        filterProducts(state.currentCategory, searchTerm);
    });

    // Checkout
    elements.checkoutBtn.addEventListener('click', handleCheckout);
}

// Auth Handlers
async function handleLogin(e) {
    e.preventDefault();
    const btn = e.target.querySelector('button[type="submit"]');
    const originalText = btn.innerHTML;
    btn.innerHTML = '<i class="fa-solid fa-spinner fa-spin"></i>';
    btn.disabled = true;

    try {
        const email = document.getElementById('loginEmail').value;
        const password = document.getElementById('loginPassword').value;

        const response = await ApiService.login({ Email: email, Password: password });
        
        if (response && response.message) {
            localStorage.setItem('jwt_token', response.message);
            elements.authOverlay.classList.remove('active');
            initAuthUI();
            alert("Login successful!");
        } else {
            alert("Login failed. Check your credentials.");
        }
    } catch (error) {
        alert("Error during login: " + error.message);
    } finally {
        btn.innerHTML = originalText;
        btn.disabled = false;
    }
}

async function handleRegister(e) {
    e.preventDefault();
    const btn = e.target.querySelector('button[type="submit"]');
    const originalText = btn.innerHTML;
    
    const fullName = document.getElementById('regName').value;
    const email = document.getElementById('regEmail').value;
    const password = document.getElementById('regPassword').value;
    const confirmPassword = document.getElementById('regConfirmPassword').value;

    if(password !== confirmPassword) {
        alert("Passwords do not match!");
        return;
    }

    btn.innerHTML = '<i class="fa-solid fa-spinner fa-spin"></i>';
    btn.disabled = true;

    try {
        const response = await ApiService.register({
            FullName: fullName,
            Email: email,
            Password: password,
            ConfirmPassword: confirmPassword
        });
        
        alert("Registration successful! You can now log in.");
        
        // Switch to login tab automatically
        document.querySelector('.auth-tab[data-tab="login"]').click();
        document.getElementById('loginEmail').value = email;
    } catch (error) {
        alert("Error during registration: " + error.message);
    } finally {
        btn.innerHTML = originalText;
        btn.disabled = false;
    }
}

// Load Data
async function loadData() {
    try {
        // Fetch categories and products in parallel
        const [categories, products] = await Promise.all([
            ApiService.getCategories().catch(() => ApiService.getMockCategories()),
            ApiService.getProducts()
        ]);

        state.categories = categories;
        state.products = products;

        renderCategories();
        renderProducts(state.products);
    } catch (error) {
        console.error("Failed to load app data:", error);
        elements.productGrid.innerHTML = `
            <div class="error-state">
                <i class="fa-solid fa-triangle-exclamation"></i>
                <p>Failed to load store data. Backend might be offline.</p>
            </div>
        `;
    }
}

// Render Categories
function renderCategories() {
    // Keep the "All" pill
    const allPill = elements.categoryList.firstElementChild;
    elements.categoryList.innerHTML = '';
    elements.categoryList.appendChild(allPill);

    allPill.addEventListener('click', () => {
        setActiveCategory('all', allPill);
    });

    state.categories.forEach(cat => {
        const pill = document.createElement('div');
        pill.className = 'category-pill';
        pill.dataset.id = cat.id;
        pill.textContent = cat.name;
        
        pill.addEventListener('click', () => {
            setActiveCategory(cat.id, pill);
        });

        elements.categoryList.appendChild(pill);
    });
}

function setActiveCategory(categoryId, pillElement) {
    state.currentCategory = categoryId;
    
    // Update active class
    document.querySelectorAll('.category-pill').forEach(el => el.classList.remove('active'));
    pillElement.classList.add('active');

    filterProducts(categoryId, elements.searchInput.value.toLowerCase());
}

// Filter and Render Products
function filterProducts(categoryId, searchTerm = '') {
    let filtered = state.products;

    if (categoryId !== 'all') {
        filtered = filtered.filter(p => p.categoryId === categoryId);
    }

    if (searchTerm) {
        filtered = filtered.filter(p => p.name.toLowerCase().includes(searchTerm) || p.description.toLowerCase().includes(searchTerm));
    }

    renderProducts(filtered);
}

function renderProducts(products) {
    if (products.length === 0) {
        elements.productGrid.innerHTML = `
            <div style="grid-column: 1/-1; text-align: center; padding: 3rem; color: var(--text-secondary);">
                <i class="fa-solid fa-box-open" style="font-size: 3rem; margin-bottom: 1rem; opacity: 0.5;"></i>
                <p>No products found.</p>
            </div>
        `;
        return;
    }

    elements.productGrid.innerHTML = products.map(product => {
        const icon = iconsMap[product.categoryName] || iconsMap['default'];
        return `
            <div class="product-card">
                <div class="product-category">${product.categoryName || 'Tech'}</div>
                <div class="product-image-container">
                    <i class="fa-solid ${icon}"></i>
                </div>
                <div class="product-info">
                    <h3>${product.name}</h3>
                    <p>${product.description}</p>
                </div>
                <div class="product-footer">
                    <div class="product-price">$${product.price.toFixed(2)}</div>
                    <button class="add-to-cart-btn" onclick="addToCart('${product.id}')" title="Add to Cart">
                        <i class="fa-solid fa-plus"></i>
                    </button>
                </div>
            </div>
        `;
    }).join('');
}

// Cart Functionality
window.addToCart = function(productId) {
    const product = state.products.find(p => p.id === productId);
    if (!product) return;

    const existingItem = state.cart.find(item => item.productId === productId);
    
    if (existingItem) {
        existingItem.quantity += 1;
    } else {
        state.cart.push({
            productId: product.id,
            name: product.name,
            price: product.price,
            categoryName: product.categoryName,
            quantity: 1
        });
    }

    // Animation feedback
    const btn = document.querySelector(`button[onclick="addToCart('${productId}')"]`);
    if(btn) {
        const icon = btn.querySelector('i');
        icon.className = 'fa-solid fa-check';
        setTimeout(() => { icon.className = 'fa-solid fa-plus'; }, 1000);
    }

    renderCart();
    
    // Open sidebar briefly
    elements.cartOverlay.classList.add('active');
    setTimeout(() => { elements.cartOverlay.classList.remove('active'); }, 1500);
}

window.updateCartQuantity = function(productId, delta) {
    const itemIndex = state.cart.findIndex(item => item.productId === productId);
    if (itemIndex > -1) {
        state.cart[itemIndex].quantity += delta;
        
        if (state.cart[itemIndex].quantity <= 0) {
            state.cart.splice(itemIndex, 1);
        }
        renderCart();
    }
}

function renderCart() {
    // Update badge
    const totalItems = state.cart.reduce((sum, item) => sum + item.quantity, 0);
    elements.cartCount.textContent = totalItems;

    if (state.cart.length === 0) {
        elements.cartItemsContainer.innerHTML = `
            <div class="empty-cart">
                <i class="fa-solid fa-cart-arrow-down"></i>
                <p>Your cart is empty.</p>
            </div>
        `;
        elements.cartTotalValue.textContent = '$0.00';
        return;
    }

    // Render items
    elements.cartItemsContainer.innerHTML = state.cart.map(item => {
        const icon = iconsMap[item.categoryName] || iconsMap['default'];
        return `
            <div class="cart-item">
                <div class="cart-item-img">
                    <i class="fa-solid ${icon}" style="color: rgba(255,255,255,0.7); font-size: 1.5rem;"></i>
                </div>
                <div class="cart-item-info">
                    <div class="cart-item-title">${item.name}</div>
                    <div class="cart-item-price">$${(item.price * item.quantity).toFixed(2)}</div>
                </div>
                <div class="cart-item-actions">
                    <button class="remove-btn" onclick="updateCartQuantity('${item.productId}', -${item.quantity})">
                        <i class="fa-solid fa-trash"></i>
                    </button>
                    <div class="qty-controls">
                        <button class="qty-btn" onclick="updateCartQuantity('${item.productId}', -1)"><i class="fa-solid fa-minus"></i></button>
                        <span>${item.quantity}</span>
                        <button class="qty-btn" onclick="updateCartQuantity('${item.productId}', 1)"><i class="fa-solid fa-plus"></i></button>
                    </div>
                </div>
            </div>
        `;
    }).join('');

    // Update total
    const total = state.cart.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    elements.cartTotalValue.textContent = `$${total.toFixed(2)}`;
}

// Handle Checkout
async function handleCheckout() {
    if (state.cart.length === 0) return;

    elements.checkoutBtn.innerHTML = '<i class="fa-solid fa-spinner fa-spin"></i> Processing...';
    elements.checkoutBtn.disabled = true;

    try {
        // Map UI cart to Backend ProcessCart DTO
        const processCarts = state.cart.map(item => ({
            ProductId: item.productId,
            Quantity: item.quantity
        }));

        const checkoutData = {
            Carts: processCarts,
            PaymentMethodId: "00000000-0000-0000-0000-000000000000" // To be dynamically selected by user
        };

        const response = await ApiService.checkout(checkoutData);
        
        if (response && response.success && response.message) {
            // Usually returns a Stripe URL
            window.location.href = response.message;
        } else {
            alert("Checkout processed (Mock success)");
            state.cart = [];
            renderCart();
            elements.cartOverlay.classList.remove('active');
        }
    } catch (error) {
        console.error("Checkout failed:", error);
        alert("Proceeding to mock checkout since backend might be offline.");
        state.cart = [];
        renderCart();
        elements.cartOverlay.classList.remove('active');
    } finally {
        elements.checkoutBtn.innerHTML = 'Proceed to Checkout';
        elements.checkoutBtn.disabled = false;
    }
}
