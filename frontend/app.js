/* Datos de ejemplo (equivalen a las tablas empresas, stands y eventos) y utilidades comunes */
const LS = {
  get: (k, d) => { try { const v = JSON.parse(localStorage.getItem(k)); return v ?? d; } catch { return d; } },
  set: (k, v) => { try { localStorage.setItem(k, JSON.stringify(v)); } catch {} }
};
const esc = t => String(t ?? "").replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));

async function apiFetch(endpoint, options = {}) {
  const token = localStorage.getItem("token");
  const headers = {
    "Content-Type": "application/json",
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
    ...options.headers
  };

  const res = await fetch(`${API_URL}${endpoint}`, { ...options, headers });
  const text = await res.text();
  const data = text ? JSON.parse(text) : null;

  if (!res.ok) {
    // Extrae errores de validación de ASP.NET Core (data.errors) o mensajes (data.message / data.detail)
    const msg = data?.errors
      ? Object.values(data.errors).flat().join(" · ")
      : (data?.message || data?.detail || `Error (${res.status})`);
    throw new Error(msg);
  }
  return data;
}

function cerrarSesion() {
  localStorage.removeItem("token");
  LS.set("sesion", null);
}

const EMPRESAS = [
  ["Empresa 1", "Tecnología", "España", "Software y soluciones digitales para empresas.", "Mejor innovación"],
  ["Empresa 2", "Educación", "México", "Formación online y programas de empleabilidad.", "Mejor propuesta"],
  ["Empresa 3", "Energía", "Portugal", "Soluciones de energía renovable y eficiencia.", "Mejor stand"],
  ["Empresa 4", "Salud", "Colombia", "Dispositivos y servicios de salud digital.", "Mejor innovación"],
  ["Empresa 5", "Logística", "España", "Transporte y cadena de suministro internacional.", "Mejor stand"],
  ["Empresa 6", "Tecnología", "Chile", "Inteligencia artificial y análisis de datos.", "Mejor innovación"],
  ["Empresa 7", "Finanzas", "Perú", "Servicios financieros y pagos electrónicos.", "Mejor propuesta"],
  ["Empresa 8", "Alimentación", "Italia", "Productos agroalimentarios y exportación.", "Mejor propuesta"]
].map((e, i) => ({
  id: "e" + (i + 1), nombre: e[0], area: e[1], pais: e[2], descripcion: e[3], categoria: e[4],
  telefono: "+34 600 000 00" + (i + 1), meet: "https://meet.google.com/feria-empresa-" + (i + 1),
  stand: "Stand " + (i < 4 ? "A" : "B") + (i % 4 + 1)
}));

const EVENTOS = [
  ["2027-02-03T09:30:00+01:00", "El futuro de los negocios virtuales", "Ana Martínez: cómo las ferias online cambian la forma de hacer negocios."],
  ["2027-02-03T10:30:00+01:00", "Inteligencia artificial para pymes", "Carlos Ruiz: casos prácticos para empezar a usar IA en tu empresa."],
  ["2027-02-03T11:30:00+01:00", "Cómo cerrar acuerdos por videollamada", "Lucía Fernández: de una reunión virtual a una colaboración real."],
  ["2027-02-03T15:00:00+01:00", "Financiación para emprendedores", "Miguel Torres: opciones de financiación y ayudas disponibles."],
  ["2027-02-03T16:00:00+01:00", "Sostenibilidad y competitividad", "Elena Navarro: la sostenibilidad como ventaja competitiva."],
  ["2027-02-03T17:00:00+01:00", "Exportar con éxito en 2027", "Jorge Pérez: claves para abrir mercados internacionales."]
].map((e, i) => ({ id: i + 1, datetime: e[0], nombre: e[1], descripcion: e[2], meet: "https://meet.google.com/feria-evento-" + (i + 1) }));

/* Empresas de ejemplo + empresas registradas en este navegador */
function todasEmpresas() {
  const reg = LS.get("usuarios", []).filter(u => u.tipo === "empresa").map(u => ({
    id: "u" + u.id, nombre: u.nombre, area: "Otras", pais: "—", descripcion: u.descripcion || "",
    telefono: u.telefono, meet: u.meet || "", stand: "Por asignar", categoria: "Mejor propuesta"
  }));
  return EMPRESAS.concat(reg);
}

/* Menú: añade Votaciones y Iniciar sesión / Salir */
function pintarSesion() {
  const li = document.getElementById("li-sesion"); if (!li) return;
  const s = LS.get("sesion", null); li.innerHTML = "";
  const a = document.createElement("a");
  if (s) {
    a.href = "#";
    a.textContent = "Salir (" + s.nombre + ")";
    a.onclick = e => { e.preventDefault(); cerrarSesion(); location.href = "index.html"; };
  } else {
    a.href = "login.html";
    a.textContent = "Iniciar sesión";
    if (location.pathname.endsWith("login.html")) a.className = "active";
  }
  li.appendChild(a);
}

async function verificarSesionActiva() {
  if (!localStorage.getItem("token")) return;
  try {
    const usuario = await apiFetch("/api/auth/me");
    LS.set("sesion", usuario);
  } catch {
    // Si el token caducó o es inválido (401), limpiamos la sesión local
    cerrarSesion();
  }
  pintarSesion();
}

document.addEventListener("DOMContentLoaded", () => {
  const ul = document.querySelector(".nav ul"); if (!ul) return;
  const enlace = (href, texto) => {
    const li = document.createElement("li");
    li.innerHTML = '<a href="' + href + '"' + (location.pathname.endsWith(href) ? ' class="active"' : "") + ">" + texto + "</a>";
    return li;
  };
  const s = document.createElement("li"); s.id = "li-sesion";
  ul.append(enlace("votaciones.html", "Votaciones"), enlace("nosotros.html", "Nosotros"), s);
  pintarSesion();
  verificarSesionActiva();
});