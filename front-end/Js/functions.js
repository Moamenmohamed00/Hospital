renderShell("functions.html");
wireTabs();

document.querySelector("#fnTotalBills").addEventListener("submit", async (event) => {
  event.preventDefault();
  const patientId = document.querySelector("#totalBillsPatientId").value;
  const result = await apiFetch(`/api/functions/total-bills/${patientId}`);
  renderObjectTable("#resultTable", [result], [
    { key: "patientId", title: "Patient ID" },
    { key: "totalBills", title: "Total Bills", render: (row) => formatMoney(row.totalBills) }
  ]);
});

document.querySelector("#fnDoctorCount").addEventListener("submit", async (event) => {
  event.preventDefault();
  const doctorId = document.querySelector("#countDoctorId").value;
  const result = await apiFetch(`/api/functions/doctor-appointment-count/${doctorId}`);
  renderObjectTable("#resultTable", [result], [
    { key: "doctorId", title: "Doctor ID" },
    { key: "appointmentCount", title: "Appointments" }
  ]);
});

document.querySelector("#fnPatientAge").addEventListener("submit", async (event) => {
  event.preventDefault();
  const dateOfBirth = document.querySelector("#ageDateOfBirth").value;
  const result = await apiFetch(`/api/functions/patient-age${toQuery({ dateOfBirth })}`);
  renderObjectTable("#resultTable", [result], [
    { key: "dateOfBirth", title: "Birth Date" },
    { key: "age", title: "Age" }
  ]);
});

document.querySelector("#fnPatientAppointments").addEventListener("submit", async (event) => {
  event.preventDefault();
  const patientId = document.querySelector("#appointmentsPatientId").value;
  const rows = await apiFetch(`/api/functions/patient-appointments/${patientId}`);
  renderObjectTable("#resultTable", rows, [
    { key: "appointmentId", title: "ID" },
    { key: "doctorName", title: "Doctor" },
    { key: "appointmentDate", title: "Date", render: (row) => formatDate(row.appointmentDate) },
    { key: "status", title: "Status" }
  ]);
});

document.querySelector("#fnDoctorPatients").addEventListener("submit", async (event) => {
  event.preventDefault();
  const doctorId = document.querySelector("#patientsDoctorId").value;
  const rows = await apiFetch(`/api/functions/doctor-patients/${doctorId}`);
  renderObjectTable("#resultTable", rows, [
    { key: "patientId", title: "Patient ID" },
    { key: "fullName", title: "Patient" },
    { key: "phoneNumber", title: "Phone" },
    { key: "bloodType", title: "Blood Type" }
  ]);
});
