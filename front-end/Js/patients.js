renderShell("patients.html");

const patientColumns = [
  { key: "patientId", title: "ID" },
  { key: "fullName", title: "Name" },
  { key: "dateOfBirth", title: "Birth Date" },
  { key: "gender", title: "Gender" },
  { key: "phoneNumber", title: "Phone" },
  { key: "address", title: "Address" },
  { key: "nationalId", title: "National ID" },
  { key: "bloodType", title: "Blood" },
  {
    key: "patientId",
    title: "Action",
    render: (row) => `<button class="secondary" type="button" data-edit-patient="${getValue(row, "patientId")}">Edit</button>`
  }
];

document.querySelector("#searchForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  showMessage("#message", "");
  const keyword = document.querySelector("#keyword").value.trim();
  const rows = await apiFetch(`/api/sp/search-patient${toQuery({ keyword })}`);
  renderObjectTable("#patientsTable", rows, patientColumns);
  wirePatientEditButtons(rows);
});

document.querySelector("#getByIdForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  showMessage("#message", "");
  const id = document.querySelector("#lookupPatientId").value;
  const patient = await apiFetch(`/api/patients/${id}`);
  renderObjectTable("#patientsTable", [patient], patientColumns);
  wirePatientEditButtons([patient]);
});

document.querySelector("#createPatientForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const payload = getFormData(event.target);
  await apiFetch("/api/sp/add-patient", {
    method: "POST",
    body: JSON.stringify(payload)
  });
  event.target.reset();
  showMessage("#message", "Patient created.", true);
});

document.querySelector("#updatePatientForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const payload = getFormData(event.target);
  const id = payload.patientId;
  delete payload.patientId;
  await apiFetch(`/api/patients/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload)
  });
  showMessage("#message", "Patient updated.", true);
});

document.querySelector("#deletePatientForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const id = document.querySelector("#deletePatientId").value;
  await apiFetch(`/api/patients/${id}`, { method: "DELETE" });
  showMessage("#message", "Patient deleted.", true);
});

function wirePatientEditButtons(rows) {
  document.querySelectorAll("[data-edit-patient]").forEach((button) => {
    button.addEventListener("click", () => {
      const patient = rows.find((row) => String(getValue(row, "patientId")) === button.dataset.editPatient);
      if (patient) {
        fillPatientUpdateForm(patient);
      }
    });
  });
}

function fillPatientUpdateForm(patient) {
  const form = document.querySelector("#updatePatientForm");
  form.elements.patientId.value = getValue(patient, "patientId") ?? "";
  form.elements.fullName.value = getValue(patient, "fullName") ?? "";
  form.elements.dateOfBirth.value = String(getValue(patient, "dateOfBirth") ?? "").slice(0, 10);
  form.elements.gender.value = getValue(patient, "gender") ?? "";
  form.elements.phoneNumber.value = getValue(patient, "phoneNumber") ?? "";
  form.elements.address.value = getValue(patient, "address") ?? "";
  form.elements.bloodType.value = getValue(patient, "bloodType") ?? "";
  showMessage("#message", "Patient loaded into update form.", true);
}
