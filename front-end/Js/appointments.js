renderShell("appointments.html");

let page = 1;
let totalPages = 1;

const appointmentColumns = [
  { key: "appointmentId", title: "ID" },
  { key: "patientName", title: "Patient" },
  { key: "doctorName", title: "Doctor" },
  { key: "appointmentDate", title: "Date", render: (row) => formatDate(row.appointmentDate) },
  { key: "status", title: "Status" },
  { key: "notes", title: "Notes" }
];

async function loadAppointments() {
  const pageSize = document.querySelector("#pageSize").value;
  const result = await apiFetch(`/api/appointments${toQuery({ page, pageSize })}`);
  totalPages = result.totalPages || 1;
  renderObjectTable("#appointmentsTable", result.data || [], appointmentColumns);
  document.querySelector("#pageText").textContent = `Page ${result.page} of ${totalPages} (${result.totalCount} rows)`;
}

document.querySelector("#createAppointmentForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  await apiFetch("/api/sp/book-appointment", {
    method: "POST",
    body: JSON.stringify(getFormData(event.target))
  });
  event.target.reset();
  showMessage("#message", "Appointment created.", true);
  loadAppointments();
});

document.querySelector("#updateAppointmentForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const payload = getFormData(event.target);
  const id = payload.appointmentId;
  delete payload.appointmentId;
  await apiFetch(`/api/appointments/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload)
  });
  showMessage("#message", "Appointment updated.", true);
  loadAppointments();
});

document.querySelector("#deleteAppointmentForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const id = document.querySelector("#deleteAppointmentId").value;
  await apiFetch(`/api/appointments/${id}`, { method: "DELETE" });
  showMessage("#message", "Appointment deleted.", true);
  loadAppointments();
});

document.querySelector("#pageSize").addEventListener("change", () => {
  page = 1;
  loadAppointments();
});
document.querySelector("#prevPage").addEventListener("click", () => {
  page = Math.max(1, page - 1);
  loadAppointments();
});
document.querySelector("#nextPage").addEventListener("click", () => {
  page = Math.min(totalPages, page + 1);
  loadAppointments();
});

loadAppointments().catch((error) => showMessage("#message", error.message));
