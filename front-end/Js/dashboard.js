renderShell("dashboard.html");

async function loadDashboard() {
  const today = new Date();
  const from = new Date(today);
  from.setDate(today.getDate() - 14);

  const fromDate = from.toISOString().slice(0, 10);
  const toDate = today.toISOString().slice(0, 10);

  const [summaryResult, unpaidResult, completedResult] = await Promise.allSettled([
    apiFetch(`/api/views/daily-summary${toQuery({ fromDate, toDate })}`),
    apiFetch(`/api/views/unpaid-bills${toQuery({ page: 1, pageSize: 1 })}`),
    apiFetch(`/api/views/completed-appointments${toQuery({ page: 1, pageSize: 1, fromDate })}`)
  ]);

  const summary = summaryResult.status === "fulfilled" ? summaryResult.value : [];
  const unpaid = unpaidResult.status === "fulfilled" ? unpaidResult.value : null;
  const completed = completedResult.status === "fulfilled" ? completedResult.value : null;

  const totalAppointments = summary.reduce((sum, row) => sum + (row.totalAppointments || 0), 0);
  const cancelledCount = summary.reduce((sum, row) => sum + (row.cancelledAppointments || 0), 0);

  document.querySelector("#totalAppointments").textContent =
    summaryResult.status === "fulfilled" ? totalAppointments.toLocaleString() : "-";
  document.querySelector("#completedAppointments").textContent =
    completed ? completed.totalCount.toLocaleString() : "-";
  document.querySelector("#cancelledAppointments").textContent =
    summaryResult.status === "fulfilled" ? cancelledCount.toLocaleString() : "-";
  document.querySelector("#unpaidBills").textContent =
    unpaid ? unpaid.totalCount.toLocaleString() : "-";

  const errors = [summaryResult, unpaidResult, completedResult]
    .filter((result) => result.status === "rejected")
    .map((result) => result.reason.message);
  document.querySelector("#dashboardMessage").textContent = errors.join(" ");

  renderChart(summary);
}

function renderChart(rows) {
  const canvas = document.querySelector("#dailyChart");
  const rect = canvas.getBoundingClientRect();
  const scale = window.devicePixelRatio || 1;
  canvas.width = Math.max(640, rect.width) * scale;
  canvas.height = 320 * scale;

  const ctx = canvas.getContext("2d");
  ctx.scale(scale, scale);
  ctx.clearRect(0, 0, canvas.width, canvas.height);

  const width = canvas.width / scale;
  const height = canvas.height / scale;
  const padding = 38;
  const values = rows.map((row) => row.totalAppointments || 0);
  const max = Math.max(1, ...values);
  const barWidth = Math.max(10, (width - padding * 2) / Math.max(1, rows.length) - 8);

  ctx.fillStyle = "#66788a";
  ctx.font = "12px Segoe UI, Arial";
  ctx.fillText("Appointments", padding, 18);

  ctx.strokeStyle = "#d8e1ea";
  ctx.beginPath();
  ctx.moveTo(padding, height - padding);
  ctx.lineTo(width - padding, height - padding);
  ctx.stroke();

  rows.forEach((row, index) => {
    const value = row.totalAppointments || 0;
    const x = padding + index * (barWidth + 8);
    const barHeight = (value / max) * (height - padding * 2);
    const y = height - padding - barHeight;

    ctx.fillStyle = "#0f766e";
    ctx.fillRect(x, y, barWidth, barHeight);

    if (index % Math.ceil(rows.length / 7 || 1) === 0) {
      ctx.fillStyle = "#66788a";
      ctx.save();
      ctx.translate(x, height - 18);
      ctx.rotate(-0.55);
      ctx.fillText(String(row.appointmentDay).slice(5), 0, 0);
      ctx.restore();
    }
  });
}

loadDashboard().catch((error) => {
  document.querySelector("#dashboardMessage").textContent = error.message;
});
