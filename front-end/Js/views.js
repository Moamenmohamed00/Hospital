renderShell("views.html");

const state = {
  page: 1,
  pageSize: 50,
  endpoint: "doctor-schedule",
  totalPages: 1
};

const columns = {
  "doctor-schedule": [
    ["appointmentId", "ID"],
    ["doctorName", "Doctor"],
    ["patientName", "Patient"],
    ["appointmentDate", "Date"],
    ["status", "Status"],
    ["notes", "Notes"]
  ],
  "completed-appointments": [
    ["appointmentId", "ID"],
    ["doctorName", "Doctor"],
    ["patientName", "Patient"],
    ["appointmentDate", "Date"],
    ["status", "Status"],
    ["notes", "Notes"]
  ],
  "unpaid-bills": [
    ["billId", "Bill ID"],
    ["patientId", "Patient ID"],
    ["patientName", "Patient"],
    ["totalAmount", "Amount"],
    ["paymentStatus", "Status"],
    ["issuedDate", "Issued"]
  ],
  "patient-history": [
    ["patientName", "Patient"],
    ["doctorName", "Doctor"],
    ["diagnosis", "Diagnosis"],
    ["treatment", "Treatment"],
    ["visitNotes", "Notes"],
    ["createdAt", "Created"]
  ]
};

document.querySelector("#viewSelect").addEventListener("change", () => {
  state.endpoint = document.querySelector("#viewSelect").value;
  state.page = 1;
  updateFilterVisibility();
  loadRows();
});

document.querySelector("#filters").addEventListener("submit", (event) => {
  event.preventDefault();
  state.page = 1;
  state.pageSize = Number(document.querySelector("#pageSize").value || 50);
  loadRows();
});

document.querySelector("#prevPage").addEventListener("click", () => {
  state.page = Math.max(1, state.page - 1);
  loadRows();
});

document.querySelector("#nextPage").addEventListener("click", () => {
  state.page = Math.min(state.totalPages, state.page + 1);
  loadRows();
});

function updateFilterVisibility() {
  document.querySelector("#patientIdLabel").style.display =
    state.endpoint === "patient-history" ? "grid" : "none";
  document.querySelector("#doctorIdLabel").style.display =
    state.endpoint === "doctor-schedule" ? "grid" : "none";
  document.querySelector("#statusLabel").style.display =
    state.endpoint === "doctor-schedule" ? "grid" : "none";
  document.querySelector("#dateFromLabel").style.display =
    state.endpoint === "unpaid-bills" || state.endpoint === "patient-history" ? "none" : "grid";
  document.querySelector("#dateToLabel").style.display =
    state.endpoint === "unpaid-bills" || state.endpoint === "patient-history" ? "none" : "grid";
}

async function loadRows() {
  const message = document.querySelector("#message");
  message.textContent = "";

  const params = {
    page: state.page,
    pageSize: state.pageSize,
    doctorId: document.querySelector("#doctorId").value,
    fromDate: document.querySelector("#fromDate").value,
    toDate: document.querySelector("#toDate").value,
    status: document.querySelector("#status").value
  };

  let path = `/api/views/${state.endpoint}`;
  if (state.endpoint === "patient-history") {
    const patientId = document.querySelector("#patientId").value;
    if (!patientId) {
      message.textContent = "Patient ID is required.";
      renderTable([]);
      return;
    }
    path = `/api/views/patient-history/${patientId}`;
  }

  const result = await apiFetch(`${path}${toQuery(params)}`);
  const rows = result.data || [];
  state.totalPages = result.totalPages || 1;

  renderTable(rows);
  document.querySelector("#pageText").textContent =
    `Page ${result.page || state.page} of ${state.totalPages} (${(result.totalCount || 0).toLocaleString()} rows)`;
}

function renderTable(rows) {
  const table = document.querySelector("#dataTable");
  const selectedColumns = columns[state.endpoint];

  table.innerHTML = `
    <thead>
      <tr>${selectedColumns.map(([, title]) => `<th>${title}</th>`).join("")}</tr>
    </thead>
    <tbody>
      ${rows.map((row) => `
        <tr>
          ${selectedColumns.map(([key]) => `<td>${formatCell(key, row[key])}</td>`).join("")}
        </tr>
      `).join("")}
    </tbody>
  `;
}

function formatCell(key, value) {
  if (key.toLowerCase().includes("date") || key === "createdAt" || key === "issuedDate") {
    return formatDate(value);
  }
  if (key === "totalAmount") {
    return formatMoney(value);
  }
  return value ?? "";
}

updateFilterVisibility();
loadRows().catch((error) => {
  document.querySelector("#message").textContent = error.message;
});
