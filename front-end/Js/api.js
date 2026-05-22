const API_BASE_URL = localStorage.getItem("apiBaseUrl") || "http://localhost:5258";

function getToken() {
  return localStorage.getItem("hospitalToken");
}

function getUser() {
  const raw = localStorage.getItem("hospitalUser");
  return raw ? JSON.parse(raw) : null;
}

function requireAuth() {
  if (!getToken()) {
    window.location.href = "login.html";
  }
}

function logout() {
  localStorage.removeItem("hospitalToken");
  localStorage.removeItem("hospitalUser");
  window.location.href = "login.html";
}

function toQuery(params) {
  const query = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== "") {
      query.append(key, value);
    }
  });
  const text = query.toString();
  return text ? `?${text}` : "";
}

async function apiFetch(path, options = {}) {
  const headers = {
    "Content-Type": "application/json",
    ...(options.headers || {})
  };

  const token = getToken();
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers
  });

  if (response.status === 401) {
    logout();
    return null;
  }

  const text = await response.text();
  const data = text ? JSON.parse(text) : null;

  if (!response.ok) {
    const message = data?.message || data?.title || `Request failed: ${response.status}`;
    throw new Error(message);
  }

  return data;
}

function formatDate(value) {
  if (!value) return "";
  return new Date(value).toLocaleString();
}

function formatMoney(value) {
  if (value === null || value === undefined) return "";
  return Number(value).toLocaleString(undefined, {
    style: "currency",
    currency: "USD"
  });
}

window.addEventListener("unhandledrejection", (event) => {
  const message = document.querySelector("#message");
  if (message) {
    message.textContent = event.reason?.message || "Request failed.";
    message.classList.remove("ok");
  }
});
