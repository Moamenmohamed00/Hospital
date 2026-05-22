const form = document.querySelector("#loginForm");
const message = document.querySelector("#message");
const apiBaseInput = document.querySelector("#apiBaseUrl");

apiBaseInput.value = localStorage.getItem("apiBaseUrl") || API_BASE_URL;

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  message.textContent = "";

  const apiBaseUrl = apiBaseInput.value.trim().replace(/\/$/, "");
  localStorage.setItem("apiBaseUrl", apiBaseUrl);

  const payload = {
    username: document.querySelector("#username").value.trim(),
    password: document.querySelector("#password").value
  };

  try {
    const response = await fetch(`${apiBaseUrl}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });

    const data = await response.json();
    if (!response.ok) {
      throw new Error(data?.message || "Login failed");
    }

    localStorage.setItem("hospitalToken", data.token);
    localStorage.setItem("hospitalUser", JSON.stringify(data));
    window.location.href = "dashboard.html";
  } catch (error) {
    message.textContent = error.message;
  }
});
