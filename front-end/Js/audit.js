renderShell("audit.html");

document.querySelector("#auditForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  const tableName = document.querySelector("#tableName").value.trim();
  const from = document.querySelector("#from").value;
  const to = document.querySelector("#to").value;

  let path = "/api/audit-logs";
  if (tableName) {
    path = `/api/audit-logs/table/${encodeURIComponent(tableName)}`;
  } else if (from && to) {
    path = `/api/audit-logs/date-range${toQuery({ from, to })}`;
  }

  const rows = await apiFetch(path);
  renderObjectTable("#auditTable", rows, [
    { key: "auditId", title: "ID" },
    { key: "tableName", title: "Table" },
    { key: "operationType", title: "Operation" },
    { key: "performedBy", title: "User" },
    { key: "changedAt", title: "Changed", render: (row) => formatDate(row.changedAt) },
    { key: "oldValue", title: "Old Value" },
    { key: "newValue", title: "New Value" }
  ]);
});
