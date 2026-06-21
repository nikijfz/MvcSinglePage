
// API LAYER
// ============================================
const api = {
    async request(url, options = {}) {
        try {
            const response = await fetch(url, {
                headers: {
                    "Content-Type": "application/json",
                    ...options.headers
                },
                ...options
            });

            const data = await response.json().catch(() => null);

            if (!response.ok) {
                throw new Error(`Request Failed: ${response.status} ${response.statusText}`);
            }

            return data;
        } catch (error) {
            console.error("API Error:", error);
            throw error;
        }
    },

    get(url) {
        return this.request(url, { method: "GET" });
    },

    post(url, body) {
        return this.request(url, {
            method: "POST",
            body: JSON.stringify(body)
        });
    },

    delete(url, body = null) {
        const options = { method: "DELETE" };
        if (body) {
            options.body = JSON.stringify(body);
        }
        return this.request(url, options);
    }
};


// ELEMENTS
// ============================================
const elements = {
    wizardModal: document.getElementById("wizardOrderModal"),
    wizardTitle: document.getElementById("wizardTitle"),
    nextStepBtn: document.getElementById("nextStepBtn"),
    prevStepBtn: document.getElementById("prevStepBtn"),

    step1: document.getElementById("step1Container"),
    step2: document.getElementById("step2Container"),
    step3: document.getElementById("step3Container"),

    buyerFirstName: document.getElementById("buyerFirstName"),
    buyerLastName: document.getElementById("buyerLastName"),

    catalogContainer: document.getElementById("catalogProductsContainer"),
    invoiceContainer: document.getElementById("invoiceDetailsContainer"),
    orderContainer: document.getElementById("orderContainer"),

    summaryBuyerName: document.getElementById("summaryBuyerName"),
    grandTotal: document.getElementById("invoiceGrandTotal"),

    refreshBtn: document.getElementById("refreshBtn"),
    startWizardBtn: document.getElementById("startWizardBtn")
};


// VARIABLES
// ============================================
const CONFIG = {
    BASE_URLS: {
        PERSON: "http://localhost:5157/Person",
        PRODUCT: "http://localhost:5157/Product",
        ORDER: "http://localhost:5157/Order"
    },
    RETRY: {
        MAX_ATTEMPTS: 5,
        DELAY_MS: 500
    },
    VALIDATION: {
        MIN_NAME_LENGTH: 3
    },
    SELLER: {
        DEFAULT_NAME: "Central System Architecture"
    }
};

const { BASE_URLS, RETRY, VALIDATION, SELLER } = CONFIG;
const { PERSON: personBaseUrl, PRODUCT: productBaseUrl, ORDER: orderBaseUrl } = BASE_URLS;
const { DEFAULT_NAME: DEFAULT_SELLER_NAME } = SELLER;

const state = {
    currentStep: 1,
    registeredBuyerId: null,
    registeredBuyerName: "",
    basketItems: [],
    systemSellerId: null,
    systemSellerName: null
};


// FETCH PRODUCTS
// ============================================
const productService = {
    async getAll() {
        return await api.get(`${productBaseUrl}/GetAll`);
    },

    async getById(id) {
        return await api.get(`${productBaseUrl}/GetProductById?id=${id}`);
    },

    async getProductsMap() {
        const response = await this.getAll();
        const products = response.value || response || [];
        const map = new Map();

        products.forEach(p => {
            const pid = p.id || p.Id;
            const pname = p.title || p.Title || p.name || p.Name || 'Unknown';
            if (pid) map.set(pid, pname);
        });

        return map;
    }
};


// FETCH ORDERS
// ============================================
const orderService = {
    async getAll() {
        return await api.get(`${orderBaseUrl}/GetAll`);
    },

    async getById(id) {
        return await api.get(`${orderBaseUrl}/GetById?Id=${id}`);
    },

    async create(order) {
        return await api.post(`${orderBaseUrl}/PostOrderHeaderDto`, order);
    },

    async delete(orderId) {
        const payload = { Id: orderId };
        return await api.delete(`${orderBaseUrl}/Delete`, payload);
    },

    async getOrdersWithDetails() {
        const [ordersRes, personsRes] = await Promise.all([
            this.getAll(),
            personService.getAll()
        ]);

        return {
            orders: Array.isArray(ordersRes) ? ordersRes : (ordersRes?.value || []),
            persons: Array.isArray(personsRes) ? personsRes : (personsRes?.value || [])
        };
    },

    calculateTotal(details) {
        let total = 0;
        details.forEach(item => {
            const price = Number(item.UnitPrice ?? item.unitPrice ?? 0);
            const qty = Number(item.Amount ?? item.amount ?? 0);
            total += price * qty;
        });
        return total;
    }
};


// RENDER PRODUCTS
// ============================================
const loadCatalogProducts = async () => {
    const container = elements.catalogContainer;
    container.innerHTML = "<tr><td colspan='4' class='text-center'>Loading Catalogue...</td></tr>";

    try {
        const response = await productService.getAll();
        container.innerHTML = "";

        const products = response.value || response;

        if (!products || products.length === 0) {
            container.innerHTML = "<tr><td colspan='4' class='text-center'>No products available.</td></tr>";
            return;
        }

        products.forEach(prod => {
            const pId = prod.id || prod.Id;
            const pName = prod.title || prod.Title || "Unknown";
            const pPrice = prod.price || prod.unitPrice || prod.UnitPrice || 0;

            container.insertAdjacentHTML("beforeend", `
                <tr>
                    <td>${pName}</td>
                    <td>${parseFloat(pPrice).toFixed(2)}</td>
                    <td>
                        <input type="number" id="qty_${pId}" value="1" min="1" style="width: 50px;">
                    </td>
                    <td>
                        <button type="button" class="btn btn-primary btn-sm"
                                onclick="window.addItemToBasket('${pId}', ${pPrice}, '${pName}')">
                            Add
                        </button>
                    </td>
                </tr>
            `);
        });
    } catch (err) {
        console.error("Error loading products:", err);
        container.innerHTML = "<tr><td colspan='4' class='text-center text-danger'>Error loading products.</td></tr>";
    }
};


// RENDER ORDERS
// ============================================
const loadSavedOrders = async () => {
    const grid = elements.orderContainer;
    if (!grid) return;

    try {
        const { orders, persons } = await orderService.getOrdersWithDetails();

        grid.innerHTML = "";

        if (!orders || orders.length === 0) {
            grid.innerHTML = `
                <div class="list-group-item text-center text-muted py-4">
                    No orders found.
                </div>
            `;
            return;
        }

        orders.forEach(o => {
            const orderId = o.id || o.Id;
            const buyerId = o.buyerId || o.BuyerId;
            const sellerId = o.sellerId || o.SellerId;

            const details = o.orderDetails || o.OrderDetails || [];
            const total = orderService.calculateTotal(details);

            const buyer = persons.find(p => (p.id || p.Id) === buyerId);
            const seller = persons.find(p => (p.id || p.Id) === sellerId);

            const buyerName = buyer
                ? `${buyer.firstName || buyer.FirstName || ''} ${buyer.lastName || buyer.LastName || ''}`.trim()
                : "Unknown";

            const sellerName = seller
                ? `${seller.firstName || seller.FirstName || ''} ${seller.lastName || seller.LastName || ''}`.trim()
                : DEFAULT_SELLER_NAME;

            grid.insertAdjacentHTML("beforeend", `
                <div class="list-group-item d-flex justify-content-between align-items-center">
                    <div>
                        <strong>Buyer:</strong> ${buyerName} <br>
                        <strong>Seller:</strong> ${sellerName}
                    </div>
                    <div class="text-end">
                        <div class="fw-bold fs-5 text-success">${total.toFixed(2)} $</div>
                        <button class="btn btn-sm btn-info me-2" onclick="window.showOrderDetails('${orderId}')">
                            <i class="bi bi-eye"></i> Details
                        </button>
                        <button class="btn btn-sm btn-outline-danger" onclick="window.deleteOrder('${orderId}')">
                            <i class="bi bi-trash"></i> Delete
                        </button>
                    </div>
                </div>
            `);
        });
    } catch (e) {
        console.error("Error loading orders:", e);
        grid.innerHTML = `
            <div class="list-group-item text-center text-danger py-4">
                Error loading orders. Please refresh.
            </div>
        `;
    }
};

const renderInvoiceSummary = () => {
    elements.summaryBuyerName.textContent = state.registeredBuyerName;
    const container = elements.invoiceContainer;
    container.innerHTML = "";

    let grandTotal = 0;
    state.basketItems.forEach((item, index) => {
        const total = item.unitPrice * item.amount;
        grandTotal += total;

        const pName = item.name || "Unknown Product";

        container.insertAdjacentHTML("beforeend", `
            <tr>
                <td class="fw-bold">${pName}</td>
                <td>${item.unitPrice.toFixed(2)}</td>
                <td>${item.amount}</td>
                <td class="fw-bold">${total.toFixed(2)}</td>
                <td class="text-center">
                    <button type="button" class="btn btn-outline-danger btn-sm" onclick="window.decreaseItem(${index})">
                        <i class="bi bi-trash"></i>
                    </button>
                </td>
            </tr>
        `);
    });

    elements.grandTotal.textContent = grandTotal.toFixed(2);
};

const updateWizardUI = () => {
    const { currentStep } = state;

    [elements.step1, elements.step2, elements.step3].forEach(el => {
        if (el) el.classList.add("d-none");
    });

    elements.prevStepBtn.disabled = (currentStep === 1);
    elements.nextStepBtn.textContent = (currentStep === 3) ? "Confirm & Save Order" : "Next Step";
    elements.nextStepBtn.className = (currentStep === 3) ? "btn btn-success btn-sm" : "btn btn-primary btn-sm";

    if (currentStep === 1) {
        elements.wizardTitle.textContent = "Step 1: Buyer Information";
        elements.step1.classList.remove("d-none");
    } else if (currentStep === 2) {
        elements.wizardTitle.textContent = "Step 2: Choose Products";
        elements.step2.classList.remove("d-none");
        loadCatalogProducts();
    } else if (currentStep === 3) {
        elements.wizardTitle.textContent = "Step 3: Invoice Preview";
        elements.step3.classList.remove("d-none");
        renderInvoiceSummary();
    }
};


// CREATE BUYER
// ============================================
const personService = {
    async getAll() {
        return await api.get(`${personBaseUrl}/GetAll`);
    },

    async getById(id) {
        return await api.get(`${personBaseUrl}/GetPersonById?id=${id}`);
    },

    async create(person) {
        return await api.post(`${personBaseUrl}/PostPerson`, person);
    },

    async delete(id) {
        return await api.delete(`${personBaseUrl}/DeletePerson?id=${id}`);
    },

    async findByName(firstName, lastName) {
        const response = await this.getAll();
        const persons = response || [];

        return persons.find(p => {
            const pFirstName = p.firstName || p.FirstName;
            const pLastName = p.lastName || p.LastName;
            return pFirstName === firstName && pLastName === lastName;
        }) || null;
    },

    async findByNameWithRetry(firstName, lastName, maxRetries = RETRY.MAX_ATTEMPTS) {
        for (let i = 0; i < maxRetries; i++) {
            const person = await this.findByName(firstName, lastName);
            if (person) return person;

            console.log(`Waiting for database... Attempt ${i + 1}/${maxRetries}`);
            await new Promise(resolve => setTimeout(resolve, RETRY.DELAY_MS));
        }
        return null;
    }
};


// CREATE ORDER
// ============================================
const sellerService = {
    DEFAULT_SELLER_NAME: DEFAULT_SELLER_NAME,

    async findByName(name) {
        const response = await personService.getAll();
        const persons = response.value || response || [];

        return persons.find(p => {
            const fullName = `${p.firstName || p.FirstName || ''} ${p.lastName || p.LastName || ''}`.trim();
            return fullName === name;
        }) || null;
    },

    async createSeller(name) {
        const [firstName, ...lastNameParts] = name.split(' ');
        const lastName = lastNameParts.join(' ') || 'System';

        const personData = {
            FirstName: firstName,
            LastName: lastName || 'System'
        };

        const res = await personService.create(personData);

        if (res?.firstName || res?.FirstName) {
            await new Promise(resolve => setTimeout(resolve, RETRY.DELAY_MS));
            return await this.findByName(name);
        }

        return null;
    },

    async getOrCreateDefaultSeller() {
        const sellerName = this.DEFAULT_SELLER_NAME;

        let seller = await this.findByName(sellerName);

        if (seller) {
            console.log(`Seller found: ${sellerName} (ID: ${seller.id || seller.Id})`);
            return seller;
        }

        console.log(`Seller "${sellerName}" not found. Creating...`);
        seller = await this.createSeller(sellerName);

        if (seller) {
            console.log(`Seller created: ${sellerName} (ID: ${seller.id || seller.Id})`);
            return seller;
        }

        throw new Error(`Cannot create seller "${sellerName}".`);
    },

    async getSellerId() {
        if (state.systemSellerId) {
            return state.systemSellerId;
        }

        try {
            const seller = await this.getOrCreateDefaultSeller();
            const sellerId = seller.id || seller.Id;
            state.systemSellerId = sellerId;
            state.systemSellerName = `${seller.firstName || seller.FirstName || ''} ${seller.lastName || seller.LastName || ''}`.trim();
            return sellerId;
        } catch (error) {
            console.error("Error getting seller:", error);
            throw error;
        }
    }
};


// DELETE ORDER
// ============================================
window.deleteOrder = async (orderId) => {
    if (!confirm("Are you sure you want to delete this invoice?\nThis action cannot be undone!")) {
        return;
    }

    try {
        const res = await orderService.delete(orderId);

        if (res?.isSuccessful || res?.IsSuccessful) {
            alert("Invoice deleted successfully.");
            await loadSavedOrders();
        } else {
            alert("Failed to delete invoice: " + (res?.message || "Unknown error"));
        }
    } catch (err) {
        console.error("Delete Error:", err);
        alert("Server error while deleting invoice. Check console (F12).");
    }
};


// SHOW DETAILS
// ============================================
const showOrderDetails = async (orderId) => {
    try {
        const res = await orderService.getById(orderId);

        if (!res?.isSuccessful) {
            alert("Error retrieving order details.");
            console.error("GetById Response:", res);
            return;
        }

        const order = res.value || res;
        const details = order.orderDetails || order.OrderDetails || [];

        const [productMap, persons] = await Promise.all([
            productService.getProductsMap(),
            personService.getAll()
        ]);

        const buyer = (persons.value || persons || []).find(p =>
            (p.id || p.Id) === (order.buyerId || order.BuyerId)
        );

        const buyerName = buyer
            ? `${buyer.firstName || buyer.FirstName || ''} ${buyer.lastName || buyer.LastName || ''}`.trim()
            : "Unknown Buyer";

        let html = `
            <h5><strong>Buyer:</strong> ${buyerName}</h5>
            <hr>
            <table class="table table-striped">
                <thead>
                    <tr>
                        <th>Product</th>
                        <th>Unit Price</th>
                        <th>Quantity</th>
                        <th>Total</th>
                    </tr>
                </thead>
                <tbody>
        `;

        let grandTotal = 0;

        details.forEach(item => {
            const price = Number(item.UnitPrice ?? item.unitPrice ?? 0);
            const qty = Number(item.Amount ?? item.amount ?? 0);
            const itemTotal = price * qty;
            grandTotal += itemTotal;

            const productId = item.productId || item.ProductId;
            const productName = productMap.get(productId) || 'Unknown Product';

            html += `
                <tr>
                    <td>${productName}</td>
                    <td>${price.toFixed(2)}</td>
                    <td>${qty}</td>
                    <td>${itemTotal.toFixed(2)}</td>
                </tr>
            `;
        });

        html += `
                </tbody>
            </table>
            <h5 class="text-end fw-bold">Grand Total: ${grandTotal.toFixed(2)} $</h5>
        `;

        let modal = modalHelper.getInstance('orderDetailModal');
        if (!modal) {
            const modalHTML = `
                <div class="modal fade" id="orderDetailModal" tabindex="-1" aria-hidden="true">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title">Order Details</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body" id="orderDetailBody"></div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                            </div>
                        </div>
                    </div>
                </div>
            `;
            modal = modalHelper.createModal(modalHTML, 'orderDetailModal');
        }

        document.getElementById('orderDetailBody').innerHTML = html;
        modal.show();

    } catch (err) {
        console.error("Show Details Error:", err);
        alert("Error retrieving order details. Check console (F12).");
    }
};

window.showOrderDetails = showOrderDetails;


// VALIDATION
// ============================================
const validators = {
    name(firstName, lastName) {
        const trimmedFirst = firstName?.trim() || '';
        const trimmedLast = lastName?.trim() || '';

        if (!trimmedFirst || !trimmedLast) {
            return {
                isValid: false,
                message: "First Name and Last Name are required."
            };
        }

        if (trimmedFirst.length < VALIDATION.MIN_NAME_LENGTH ||
            trimmedLast.length < VALIDATION.MIN_NAME_LENGTH) {
            return {
                isValid: false,
                message: `Minimum length is ${VALIDATION.MIN_NAME_LENGTH} characters.`
            };
        }

        return { isValid: true };
    },

    quantity(value) {
        const num = Number(value);
        if (isNaN(num) || num <= 0) {
            return {
                isValid: false,
                message: "Please enter a valid quantity (greater than 0)."
            };
        }
        return { isValid: true };
    },

    basket(items) {
        if (!items || items.length === 0) {
            return {
                isValid: false,
                message: "Please add at least one item to your basket."
            };
        }
        return { isValid: true };
    }
};


// MODAL HELPER
// ============================================
const modalHelper = {
    getInstance(id) {
        return bootstrap.Modal.getInstance(document.getElementById(id));
    },

    show(id) {
        const modal = this.getInstance(id);
        if (modal) {
            modal.show();
        }
    },

    hide(id) {
        const modal = this.getInstance(id);
        if (modal) {
            modal.hide();
        }
    },

    createModal(html, id) {
        const container = document.createElement('div');
        container.innerHTML = html;
        document.body.appendChild(container.firstElementChild);
        return new bootstrap.Modal(document.getElementById(id));
    }
};


// WINDOW FUNCTIONS 
// ============================================
window.addItemToBasket = (productId, price, productName) => {
    const qtyInput = document.getElementById(`qty_${productId}`);
    const amount = parseFloat(qtyInput.value);

    const validation = validators.quantity(amount);
    if (!validation.isValid) {
        alert(validation.message);
        return;
    }

    const existingIndex = state.basketItems.findIndex(i => i.productId === productId);
    if (existingIndex > -1) {
        state.basketItems[existingIndex].amount += amount;
    } else {
        state.basketItems.push({
            productId: productId,
            unitPrice: price,
            amount: amount,
            name: productName
        });
    }

    console.log("Basket Updated:", state.basketItems);
    alert("Item added to basket!");
};

window.decreaseItem = (index) => {
    state.basketItems[index].amount -= 1;
    if (state.basketItems[index].amount <= 0) {
        state.basketItems.splice(index, 1);
    }
    renderInvoiceSummary();
};

const resetWizard = () => {
    state.currentStep = 1;
    state.registeredBuyerId = null;
    state.registeredBuyerName = "";
    state.basketItems = [];

    if (elements.buyerFirstName) elements.buyerFirstName.value = "";
    if (elements.buyerLastName) elements.buyerLastName.value = "";

    updateWizardUI();
};


// EVENTS
// ============================================
elements.nextStepBtn.addEventListener("click", async () => {
    if (state.currentStep === 1) {
        const firstName = elements.buyerFirstName.value.trim();
        const lastName = elements.buyerLastName.value.trim();

        const validation = validators.name(firstName, lastName);
        if (!validation.isValid) {
            alert(validation.message);
            return;
        }

        try {
            const personData = {
                FirstName: firstName,
                LastName: lastName
            };

            const res = await personService.create(personData);

            if (res?.firstName || res?.FirstName) {
                const person = await personService.findByNameWithRetry(firstName, lastName);

                if (person) {
                    state.registeredBuyerId = person.id || person.Id;
                    state.registeredBuyerName = `${firstName} ${lastName}`;
                    state.currentStep = 2;
                    updateWizardUI();
                } else {
                    alert("Person was saved but ID not found in database. Please try again.");
                }
            } else {
                alert("Person registration failed. Server response: " + JSON.stringify(res));
            }
        } catch (err) {
            console.error("Error during registration:", err);
            alert("Registration failed: " + (err.message || "Network error"));
        }
    }
    else if (state.currentStep === 2) {
        const validation = validators.basket(state.basketItems);
        if (!validation.isValid) {
            alert(validation.message);
            return;
        }
        state.currentStep = 3;
        updateWizardUI();
    }
    else if (state.currentStep === 3) {
        if (!state.registeredBuyerId) {
            alert("Buyer information is missing. Please restart.");
            return;
        }

        try {
            const sellerId = await sellerService.getSellerId();

            const orderPayload = {
                SellerId: sellerId,
                BuyerId: state.registeredBuyerId,
                OrderDetails: state.basketItems.map(item => ({
                    ProductId: item.productId,
                    UnitPrice: Number(item.unitPrice),
                    Amount: Number(item.amount)
                }))
            };

            const res = await orderService.create(orderPayload);

            if (res?.isSuccessful || res?.IsSuccessful || res?.statusCode === 200 || res?.StatusCode === 200) {
                alert("Invoice saved successfully!");
                modalHelper.hide('wizardOrderModal');
                resetWizard();
                await loadSavedOrders();
            } else {
                alert("Backend Service Error: " + (res?.message || "Check VS Console."));
            }
        } catch (err) {
            console.error("Submit Order Error:", err);
            alert("Server Error 500 or Network Crash. Check browser console (F12).");
        }
    }
});

elements.prevStepBtn.addEventListener("click", () => {
    if (state.currentStep > 1) {
        state.currentStep--;
        updateWizardUI();
    }
});

if (elements.startWizardBtn) {
    elements.startWizardBtn.addEventListener("click", resetWizard);
}

if (elements.refreshBtn) {
    elements.refreshBtn.addEventListener("click", loadSavedOrders);
}


// INIT
// ============================================
document.addEventListener("DOMContentLoaded", async () => {
    await loadSavedOrders();

    try {
        await sellerService.getOrCreateDefaultSeller();
        console.log("Seller system initialized successfully.");
    } catch (error) {
        console.error("Seller initialization error:", error);
    }
});