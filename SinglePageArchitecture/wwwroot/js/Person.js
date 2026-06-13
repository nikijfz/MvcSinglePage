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
const firstNameInput = document.querySelector("#firstNameInput");
const lastNameInput = document.querySelector("#lastNameInput");

const createBtn = document.querySelector(".create-btn");
const updateBtn = document.querySelector(".update-btn");
const removeBtn = document.querySelector(".remove-btn");

const refreshBtn = document.querySelector("#refreshBtn");

const personContainer = document.querySelector("#personContainer");

const firstNameUpdateModalInput = document.querySelector(".firstName-update-modal");
const lastNameUpdateModalInput = document.querySelector(".lastName-update-modal");

const detailId = document.querySelector("#detailId");
const detailFirstName = document.querySelector("#detailFirstName");
const detailLastName = document.querySelector("#detailLastName");

const baseUrl = "http://localhost:5157/Person";

let selectedPersonId = null;


// ========================
// GET ALL
// ========================
const fetchPersons = async () => {
    try {
        const persons = await api.get(`${baseUrl}/GetAll`);
        renderPersons(persons);
    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// RENDER
// ========================
const renderPersons = (persons) => {

    personContainer.innerHTML = "";

    if (persons.length === 0) {

        personContainer.innerHTML = `
            <div class="list-group-item text-center text-muted py-4">
                No Data Found
            </div>
        `;
        return;
    }

    // ========================
    // HEADER (مثل جدول واقعی)
    // ========================
    personContainer.insertAdjacentHTML("beforeend", `
        <div class="list-group-item bg-light fw-bold">
            <div class="d-flex align-items-center">

                <div style="width: 30%;">FirstName</div>
                <div style="width: 30%;">LastName</div>
                <div style="width: 40%;" class="text-end">Actions</div>

            </div>
        </div>
    `);

    // ========================
    // ROWS
    // ========================
    persons.forEach(person => {

        personContainer.insertAdjacentHTML(
            "beforeend",
            `
            <div class="list-group-item">

                <div class="d-flex align-items-center">

                    <!-- FIRST -->
                    <div style="width: 30%;">
                        ${person.firstName}
                    </div>

                    <!-- LAST -->
                    <div style="width: 30%;">
                        ${person.lastName}
                    </div>

                    <!-- ACTIONS -->
                    <div style="width: 40%;" class="text-end">

                        <button class="btn btn-outline-warning btn-sm"
                                data-action="details"
                                data-id="${person.id}">
                            Details
                        </button>

                        <button class="btn btn-outline-primary btn-sm"
                                data-action="edit"
                                data-id="${person.id}"
                                data-first="${person.firstName}"
                                data-last="${person.lastName}">
                            Edit
                        </button>

                        <button class="btn btn-outline-danger btn-sm"
                                data-action="delete"
                                data-id="${person.id}">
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
const createPerson = async () => {
    try {

        const validation = validationInput(
            firstNameInput.value,
            lastNameInput.value
        );

        if (!validation.isValid) {
            alert(validation.message);
            return;
        }

        const newPerson = {
            firstName: firstNameInput.value.trim(),
            lastName: lastNameInput.value.trim()
        };

        await api.post(`${baseUrl}/PostPerson`, newPerson);

        await fetchPersons();

        firstNameInput.value = "";
        lastNameInput.value = "";

        hideModal("createPersonModal");
    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// UPDATE
// ========================
const updatePerson = async () => {
    try {

        const validation = validationInput(
            firstNameUpdateModalInput.value,
            lastNameUpdateModalInput.value
        );

        if (!validation.isValid) {
            alert(validation.message);
            return;
        }

        const updatedPerson = {
            id: selectedPersonId,
            firstName: firstNameUpdateModalInput.value.trim(),
            lastName: lastNameUpdateModalInput.value.trim()
        };

        await api.put(`${baseUrl}/PutPerson`, updatedPerson);

        await fetchPersons();

        hideModal("updateModal");
    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// DELETE
// ========================
const removePerson = async () => {
    try {

        await api.delete(`${baseUrl}/DeletePerson?id=${selectedPersonId}`);

        await fetchPersons();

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

        const person = await api.get(`${baseUrl}/GetPersonById?id=${id}`);

        detailId.textContent = person.id;
        detailFirstName.textContent = person.firstName;
        detailLastName.textContent = person.lastName;

    }
    catch (error) {
        console.error(error);
    }
};


// ========================
// EVENT DELEGATION
// ========================
personContainer.addEventListener("click", async (e) => {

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

    else if (action === "edit") {

        selectedPersonId = id;

        firstNameUpdateModalInput.value = btn.dataset.first;
        lastNameUpdateModalInput.value = btn.dataset.last;

        bootstrap.Modal.getOrCreateInstance(
            document.getElementById("updateModal")
        ).show();
    }

    else if (action === "delete") {

        selectedPersonId = id;

        bootstrap.Modal.getOrCreateInstance(
            document.getElementById("deleteModal")
        ).show();
    }
});


// ========================
// VALIDATION
// ========================
const validationInput = (firstName, lastName) => {

    const nameRegex = /^[a-zA-Zآ-ی\s]+$/;

    firstName = firstName.trim();
    lastName = lastName.trim();

    if (!firstName || !lastName) {
        return {
            isValid: false,
            message: "First Name and Last Name are required."
        };
    }

    if (firstName.length < 3 || lastName.length < 3) {
        return {
            isValid: false,
            message: "Minimum length is 3 characters."
        };
    }

    if (!nameRegex.test(firstName) || !nameRegex.test(lastName)) {
        return {
            isValid: false, message: "Only Persian and English letters are allowed."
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
// INIT EVENTS
// ========================
window.addEventListener("load", fetchPersons);
refreshBtn.addEventListener("click", fetchPersons);
createBtn.addEventListener("click", createPerson);
updateBtn.addEventListener("click", updatePerson);
removeBtn.addEventListener("click", removePerson);