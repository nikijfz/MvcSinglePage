// API LAYER
// ========================
const api = {
    async request(url, options = {}) {
        try {
            const response = await fetch(url, {
                headers: { "Content-Type": "application/json", ...options.headers },
                ...options
            });
            const data = options.method !== "DELETE" ? await response.json().catch(() => null) : true;
            if (!response.ok) throw new Error("Request Failed");
            return data;
        } catch (error) { console.error("API Error:", error); throw error; }
    },
    get: (url) => api.request(url, { method: "GET" }),
    post: (url, body) => api.request(url, { method: "POST", body: JSON.stringify(body) }),
    put: (url, body) => api.request(url, { method: "PUT", body: JSON.stringify(body) }),
    delete: (url) => api.request(url, { method: "DELETE" })
};

// HELPER: GENERATE GUID
// ========================
const generateGuid = () => {
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        var r = Math.random() * 16 | 0, v = c == 'x' ? r : (r & 0x3 | 0x8);
        return v.toString(16);
    });
};

// ELEMENTS
// ========================
const firstNameInput = document.querySelector("#firstNameInput");
const lastNameInput = document.querySelector("#lastNameInput");
const selectedPersonId = document.querySelector("#selectedPersonId");
const personContainer = document.querySelector("#personContainer");
const refreshBtn = document.querySelector("#refreshBtn");
const saveBtn = document.querySelector("#saveBtn");
const updateBtn = document.querySelector("#updateBtn");
const removeBtn = document.querySelector("#removeBtn");
const baseUrl = "http://localhost:5157/Person";

// VALIDATION LOGIC
// ========================
const validate = (first, last) => {
    const regex = /^[a-zA-Zآ-ی\s]+$/;
    if (!first.trim() || !last.trim()) return "First and Last Name are required.";
    if (first.length < 3 || last.length < 3) return "Minimum length is 3 characters.";
    if (!regex.test(first) || !regex.test(last)) return "Only Persian and English letters allowed.";
    return null;
};

// HELPERS
// ========================
const resetForm = () => {
    selectedPersonId.value = "";
    firstNameInput.value = "";
    lastNameInput.value = "";
};

window.selectPerson = (id, first, last) => {
    selectedPersonId.value = id;
    firstNameInput.value = first;
    lastNameInput.value = last;
};

// RENDER LOGIC
// ========================
const fetchPersons = async () => {
    const persons = await api.get(`${baseUrl}/GetAll`);

    personContainer.innerHTML = persons.map(p => {
        const first = p.firstName || p.FirstName || "";
        const last = p.lastName || p.LastName || "";

        return `
        <tr>
            <td>${first}</td>
            <td>${last}</td>
            <td>
                <button class="btn btn-sm btn-outline-info" 
                    onclick="selectPerson('${p.id}', '${first}', '${last}')">
                    Select
                </button>
            </td>
        </tr>
        `;
    }).join('');
};

// CREATE LOGIC
// ========================
saveBtn.addEventListener("click", async () => {
    const error = validate(firstNameInput.value, lastNameInput.value);
    if (error) return alert(error);

    const newPerson = {
        guidKey: generateGuid(),
        firstName: firstNameInput.value.trim(),
        lastName: lastNameInput.value.trim()
    };

    await api.post(`${baseUrl}/PostPerson`, newPerson);
    resetForm();
    fetchPersons();
});

// UPDATE LOGIC
// ========================
updateBtn.addEventListener("click", async () => {
    if (!selectedPersonId.value) return alert("Select a person first!");
    const error = validate(firstNameInput.value, lastNameInput.value);
    if (error) return alert(error);
    await api.put(`${baseUrl}/PutPerson`, { id: selectedPersonId.value, firstName: firstNameInput.value, lastName: lastNameInput.value });
    resetForm();
    fetchPersons();
});

// DELETE LOGIC
// ========================
removeBtn.addEventListener("click", async () => {
    if (!selectedPersonId.value) return alert("Select a person first!");
    await api.delete(`${baseUrl}/DeletePerson?id=${selectedPersonId.value}`);
    resetForm();
    fetchPersons();
});

// INIT EVENTS
// ========================
refreshBtn.addEventListener("click", () => {
    resetForm();
    fetchPersons();
});
window.addEventListener("load", fetchPersons);