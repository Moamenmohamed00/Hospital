renderShell("users.html");

const userColumns = [
  { key: "userId", title: "User ID" },
  { key: "username", title: "Username" },
  { key: "fullName", title: "Full Name" },
  { key: "roleName", title: "Role" }
];

async function loadUsers() {
  const users = await apiFetch("/api/users");
  renderObjectTable("#usersTable", users || [], userColumns);
}

document.querySelector("#registerUserForm").addEventListener("submit", async (event) => {
  event.preventDefault();
  showMessage("#message", "");

  const payload = getFormData(event.target);

  try {
    await apiFetch("/api/users/register", {
      method: "POST",
      body: JSON.stringify(payload)
    });

    event.target.reset();
    showMessage("#message", "User account registered successfully!", true);
    await loadUsers();
  } catch (error) {
    showMessage("#message", error.message);
  }
});

loadUsers().catch((error) => showMessage("#message", error.message));
