// ========================
// API LAYER
// ========================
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
                throw new Error("Request Failed");
            }

            return data;
        }
        catch (error) {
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

    put(url, body) {
        return this.request(url, {
            method: "PUT",
            body: JSON.stringify(body)
        });
    },

    delete(url) {
        return this.request(url, {
            method: "DELETE"
        });
    }
};


// ========================
// ELEMENTS
// ========================
const titleInput = document.querySelector("#titleInput");
const recordDescriptionInput = document.querySelector("#recordDescriptionInput");
const unitPriceInput = document.querySelector("#unitPriceInput");

const createBtn = document.querySelector(".create-btn");
const updateBtn = document.querySelector(".update-btn");
const removeBtn = document.querySelector(".remove-btn");

const refreshBtn = document.querySelector("#refreshBtn");

const productContainer = document.querySelector("#productContainer");

const titleUpdateModalInput = document.querySelector(".title-update-modal");
const descriptionUpdateModalInput = document.querySelector(".description-update-modal");
const unitPriceUpdateModalInput = document.querySelector(".unitPrice-update-modal");

const detailId = document.querySelector("#detailId");
const detailTitle = document.querySelector("#detailTitle");
const detailDescription = document.querySelector("#detailDescription");
const detailUnitPrice = document.querySelector("#detailUnitPrice");

const baseUrl = "http://localhost:5157/Product";

let selectedProductId = null;


// ========================
// GET ALL
// ========================
const fetchProducts = async () => {
    try {
        const products = await api.get(`${baseUrl}/GetAll`);
        renderProducts(products);
    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// RENDER
// ========================
const renderProducts = (products) => {

    productContainer.innerHTML = "";

    if (products.length === 0) {

        productContainer.innerHTML = `
            <div class="list-group-item text-center text-muted py-4">
                No Products Found
            </div>
        `;
        return;
    }

    // HEADER ROW
    productContainer.insertAdjacentHTML("beforeend", `
        <div class="list-group-item bg-light fw-bold">
            <div class="row align-items-center">

                <div class="col-3">Title</div>
                <div class="col-4">Description</div>
                <div class="col-2">Price</div>
                <div class="col-3 text-end">Actions</div>

            </div>
        </div>
    `);

    products.forEach(product => {

        productContainer.insertAdjacentHTML(
            "beforeend",
            `
            <div class="list-group-item">

                <div class="row align-items-center">

                    <!-- TITLE -->
                    <div class="col-3">
                        <i class="bi bi-box-seam me-1"></i>
                        ${product.title}
                    </div>

                    <!-- DESCRIPTION -->
                    <div class="col-4 text-muted small">
                        ${product.recordDescription}
                    </div>

                    <!-- PRICE -->
                   <div class="col-2 fw-bold">
                       ${new Intl.NumberFormat('en-US', {
                       minimumFractionDigits: 2,
                       maximumFractionDigits: 2
                       }).format(product.unitPrice)}
                    </div>

                    <!-- ACTIONS -->
                    <div class="col-3 text-end">

                        <button
                            class="btn btn-outline-warning btn-sm"
                            data-action="details"
                            data-id="${product.id}">
                            Details
                        </button>

                        <button
                            class="btn btn-outline-primary btn-sm"
                            data-action="edit"
                            data-id="${product.id}"
                            data-title="${product.title}"
                            data-desc="${product.recordDescription}"
                            data-price="${product.unitPrice}">
                            Edit
                        </button>

                        <button
                            class="btn btn-outline-danger btn-sm"
                            data-action="delete"
                            data-id="${product.id}">
                            Delete
                        </button>

                    </div>

                </div>

            </div>
            `
        );
    });
};


// ========================
// CREATE
// ========================
const createProduct = async () => {
    try {

        const validation = validationProduct(
            titleInput.value,
            recordDescriptionInput.value,
            unitPriceInput.value
        );

        if (!validation.isValid) {
            alert(validation.message);
            return;
        }

        const newProduct = {
            title: titleInput.value.trim(),
            recordDescription: recordDescriptionInput.value.trim(),
            unitPrice: Number(unitPriceInput.value)
        };

        await api.post(`${baseUrl}/PostProduct`, newProduct);

        await fetchProducts();

        titleInput.value = "";
        recordDescriptionInput.value = "";
        unitPriceInput.value = "";

        hideModal("createProductModal");

    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// UPDATE
// ========================
const updateProduct = async () => {
    try {

        const validation = validationProduct(
            titleUpdateModalInput.value,
            descriptionUpdateModalInput.value,
            unitPriceUpdateModalInput.value
        );

        if (!validation.isValid) {
            alert(validation.message);
            return;
        }

        const updatedProduct = {
            id: selectedProductId,
            title: titleUpdateModalInput.value.trim(),
            recordDescription: descriptionUpdateModalInput.value.trim(),
            unitPrice: Number(unitPriceUpdateModalInput.value)
        };

        await api.put(`${baseUrl}/PutProduct`, updatedProduct);

        await fetchProducts();

        hideModal("updateModal");
    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// DELETE
// ========================
const removeProduct = async () => {
    try {

        await api.delete(`${baseUrl}/DeleteProduct?id=${selectedProductId}`);

        await fetchProducts();

        hideModal("deleteModal");
    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// DETAILS
// ========================
const showDetail = async (id) => {
    try {

        const product = await api.get(`${baseUrl}/GetProductById?id=${id}`);

        detailId.textContent = product.id;
        detailTitle.textContent = product.title;
        detailDescription.textContent = product.recordDescription;
        detailUnitPrice.textContent = product.unitPrice;

    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// EVENT DELEGATION
// ========================
productContainer.addEventListener("click", async (e) => {

    const btn = e.target.closest("button");
    if (!btn) return;

    const action = btn.dataset.action;
    const id = btn.dataset.id;

    if (action === "details") {

        await showDetail(id);

        bootstrap.Modal.getOrCreateInstance(
            document.getElementById("detailsModal")
        ).show();
    }

    if (action === "edit") {

        selectedProductId = id;

        titleUpdateModalInput.value = btn.dataset.title;
        descriptionUpdateModalInput.value = btn.dataset.desc;
        unitPriceUpdateModalInput.value = btn.dataset.price; bootstrap.Modal.getOrCreateInstance(
            document.getElementById("updateModal")
        ).show();
    }

    if (action === "delete") {

        selectedProductId = id;

        bootstrap.Modal.getOrCreateInstance(
            document.getElementById("deleteModal")
        ).show();
    }
});


// ========================
// VALIDATION
// ========================
const validationProduct = (title, description, unitPrice) => {

    title = title.trim();
    description = description.trim();

    if (!title || !description || !unitPrice) {
        return {
            isValid: false,
            message: "All fields are required."
        };
    }

    if (title.length < 2) {
        return {
            isValid: false,
            message: "Title must be at least 2 characters."
        };
    }

    if (description.length < 5) {
        return {
            isValid: false,
            message: "Description must be at least 5 characters."
        };
    }

    if (Number(unitPrice) <= 0) {
        return {
            isValid: false,
            message: "Unit Price must be greater than zero."
        };
    }

    return { isValid: true };
};


// ========================
// MODAL HELPER
// ========================
const hideModal = (id) => {
    bootstrap.Modal.getOrCreateInstance(
        document.getElementById(id)
    ).hide();
};


// ========================
// INIT
// ========================
window.addEventListener("load", fetchProducts);

createBtn.addEventListener("click", createProduct);
updateBtn.addEventListener("click", updateProduct);
removeBtn.addEventListener("click", removeProduct);
refreshBtn.addEventListener("click", fetchProducts);