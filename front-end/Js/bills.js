renderShell("bills.html");

let page = 1;
let totalPages = 1;

const billColumns = [
  { key: "billId", title: "ID" },
  { key: "patientName", title: "Patient" },
  { key: "totalAmount", title: "Amount", render: (row) => formatMoney(row.totalAmount) },
  { key: "paymentStatus", title: "Status" },
  { key: "issuedDate", title: "Issued", render: (row) => formatDate(row.issuedDate) }
];

async function loadBills() {
  const pageSize = document.querySelector("#pageSize").value;
  const result = await apiFetch(`/api/bills${toQuery({ page, pageSize })}`);
  totalPages = result.totalPages || 1;
  renderObjectTable("#billsTable", result.data || [], billColumns);
  document.querySelector("#pageText").textContent = `Page ${result.page} of ${totalPages} (${result.totalCount} rows)`;
}

document.querySelector("#createBillForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  await apiFetch("/api/sp/generate-bill", {
    method: "POST",
    body: JSON.stringify(getFormData(event.target))
  });
  event.target.reset();
  showMessage("#message", "Bill created.", true);
  loadBills();
});

document.querySelector("#payBillForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const payload = getFormData(event.target);
  const id = payload.billId;
  delete payload.billId;
  await apiFetch(`/api/bills/${id}/pay`, {
    method: "PATCH",
    body: JSON.stringify(payload)
  });
  showMessage("#message", "Payment status updated.", true);
  loadBills();
});

document.querySelector("#pageSize").addEventListener("change", () => {
  page = 1;
  loadBills();
});
document.querySelector("#prevPage").addEventListener("click", () => {
  page = Math.max(1, page - 1);
  loadBills();
});
document.querySelector("#nextPage").addEventListener("click", () => {
  page = Math.min(totalPages, page + 1);
  loadBills();
});

loadBills().catch((error) => showMessage("#message", error.message));
