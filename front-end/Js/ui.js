const roleLinks = [
  { href: "dashboard.html", label: "Dashboard", roles: ["Admin", "Receptionist", "Doctor", "Accountant"] },
  { href: "views.html", label: "Views", roles: ["Admin", "Receptionist", "Doctor", "Accountant"] },
  { href: "patients.html", label: "Patients", roles: ["Admin", "Receptionist", "Doctor"] },
  { href: "appointments.html", label: "Appointments", roles: ["Admin", "Receptionist", "Doctor"] },
  { href: "bills.html", label: "Bills", roles: ["Admin", "Receptionist", "Accountant"] },
  { href: "functions.html", label: "Functions", roles: ["Admin", "Receptionist", "Doctor", "Accountant"] },
  { href: "audit.html", label: "Audit Logs", roles: ["Admin"] },
  { href: "users.html", label: "Users", roles: ["Admin"] }
];

function hasRole(link, role) {
  return link.roles.includes(role);
}

function renderShell(activePage) {
  requireAuth();

  const user = getUser();
  const role = user?.roleName || "";
  const nav = document.querySelector("#appNav");
  const userName = document.querySelector("#userName");
  const userRole = document.querySelector("#userRole");
  const logoutBtn = document.querySelector("#logoutBtn");

  if (nav) {
    nav.innerHTML = roleLinks
      .filter((link) => hasRole(link, role))
      .map((link) => `<a class="${link.href === activePage ? "active" : ""}" href="${link.href}">${link.label}</a>`)
      .join("");
  }

  if (userName) {
    userName.textContent = user?.fullName || user?.username || "User";
  }

  if (userRole) {
    userRole.textContent = role;
  }

  if (logoutBtn) {
    logoutBtn.addEventListener("click", logout);
  }
}

function showMessage(id, text, isOk = false) {
  const element = document.querySelector(id);
  if (!element) return;
  element.textContent = text;
  element.classList.toggle("ok", isOk);
}

function getFormData(form) {
  const data = {};
  Array.from(form.elements).forEach((element) => {
    if (!element.name || element.disabled) return;
    const value = element.value;
    if (value === "") {
      data[element.name] = null;
    } else if (element.type === "number") {
      data[element.name] = Number(value);
    } else {
      data[element.name] = value;
    }
  });
  return data;
}

function renderObjectTable(selector, rows, columns) {
  const table = document.querySelector(selector);
  table.innerHTML = `
    <thead>
      <tr>${columns.map((column) => `<th>${column.title}</th>`).join("")}</tr>
    </thead>
    <tbody>
      ${rows.map((row) => `
        <tr>
          ${columns.map((column) => `<td>${column.render ? column.render(row) : getValue(row, column.key) ?? ""}</td>`).join("")}
        </tr>
      `).join("")}
    </tbody>
  `;
}

function getValue(row, key) {
  if (!row) return "";
  if (row[key] !== undefined) return row[key];
  const snakeKey = key.replace(/[A-Z]/g, (letter) => `_${letter.toLowerCase()}`);
  if (row[snakeKey] !== undefined) return row[snakeKey];
  const pascalKey = key.charAt(0).toUpperCase() + key.slice(1);
  if (row[pascalKey] !== undefined) return row[pascalKey];
  return "";
}

function wireTabs() {
  document.querySelectorAll("[data-tab-button]").forEach((button) => {
    button.addEventListener("click", () => {
      document.querySelectorAll("[data-tab-button]").forEach((item) => item.classList.remove("active"));
      document.querySelectorAll("[data-tab-panel]").forEach((panel) => panel.hidden = true);
      button.classList.add("active");
      document.querySelector(`[data-tab-panel="${button.dataset.tabButton}"]`).hidden = false;
    });
  });
}
