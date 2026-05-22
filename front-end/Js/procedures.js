renderShell("procedures.html");
wireTabs();

document.querySelector("#spAddPatient").addEventListener("submit", async (event) => {
  event.preventDefault();
  const result = await apiFetch("/api/sp/add-patient", {
    method: "POST",
    body: JSON.stringify(getFormData(event.target))
  });
  showMessage("#message", result.message, true);
});

document.querySelector("#spBookAppointment").addEventListener("submit", async (event) => {
  event.preventDefault();
  const result = await apiFetch("/api/sp/book-appointment", {
    method: "POST",
    body: JSON.stringify(getFormData(event.target))
  });
  showMessage("#message", result.message, true);
});

document.querySelector("#spGenerateBill").addEventListener("submit", async (event) => {
  event.preventDefault();
  const result = await apiFetch("/api/sp/generate-bill", {
    method: "POST",
    body: JSON.stringify(getFormData(event.target))
  });
  showMessage("#message", result.message, true);
});

document.querySelector("#spDoctorSchedule").addEventListener("submit", async (event) => {
  event.preventDefault();
  const doctorId = document.querySelector("#spDoctorId").value;
  const rows = await apiFetch(`/api/sp/doctor-schedule/${doctorId}`);
  renderObjectTable("#resultTable", rows, [
    { key: "appointmentId", title: "ID" },
    { key: "patientName", title: "Patient" },
    { key: "appointmentDate", title: "Date", render: (row) => formatDate(row.appointmentDate) },
    { key: "status", title: "Status" },
    { key: "notes", title: "Notes" }
  ]);
});

document.querySelector("#spSearchPatient").addEventListener("submit", async (event) => {
  event.preventDefault();
  const keyword = document.querySelector("#spKeyword").value;
  const rows = await apiFetch(`/api/sp/search-patient${toQuery({ keyword })}`);
  renderObjectTable("#resultTable", rows, [
    { key: "patientId", title: "ID" },
    { key: "fullName", title: "Name" },
    { key: "dateOfBirth", title: "Birth Date" },
    { key: "gender", title: "Gender" },
    { key: "phoneNumber", title: "Phone" },
    { key: "address", title: "Address" },
    { key: "nationalId", title: "National ID" },
    { key: "bloodType", title: "Blood" }
  ]);
});
