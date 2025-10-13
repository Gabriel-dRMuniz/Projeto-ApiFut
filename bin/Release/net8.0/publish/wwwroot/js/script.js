const apibaseurl = "https://cadastro-ligas-e-times-app-cph3f5gaeqftdhf5.canadacentral-01.azurewebsites.net/api";

// Seletores Ligas
const btnListarLigas = document.getElementById("btnListarLigas");
const listaLigasDiv = document.getElementById("listaLigas");
const ligaForm = document.getElementById("ligaForm");
const ligaIdInput = document.getElementById("ligaId");
const nomeLigaInput = document.getElementById("nomeLiga");
const paisLigaInput = document.getElementById("paisLiga");
const mensagemLigaP = document.getElementById("mensagemLiga");

// Seletores Times
const btnListarTimes = document.getElementById("btnListarTimes");
const listaTimesDiv = document.getElementById("listaTimes");
const timeForm = document.getElementById("timeForm");
const timeIdInput = document.getElementById("timeId");
const nomeTimeInput = document.getElementById("nomeTime");
const paisTimeInput = document.getElementById("paisTime");
const ligaSelect = document.getElementById("ligaSelect");
const mensagemTimeP = document.getElementById("mensagemTime");

// Helper fetch
async function fetchJson(url, options) {
  const res = await fetch(url, options);
  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || "Erro de requisição");
  }
  try { return await res.json(); } catch { return null; }
}

function mostrarMensagem(texto, tipo="success", elemento=mensagemLigaP) {
  if (!elemento) return;
  elemento.textContent = texto;
  elemento.className = `mensagem ${tipo}`;
  setTimeout(()=>elemento.textContent="",3000);
}

// Listar Ligas
async function listarLigas() {
  const ligas = await fetchJson(`${apibaseurl}/liga`);
  listaLigasDiv.innerHTML = "";
  ligas.forEach(liga => {
    const div = document.createElement("div");
    div.classList.add("list-item");
    div.textContent = `Nome: ${liga.nome} | País: ${liga.pais}`;
    listaLigasDiv.appendChild(div);
  });
}

// Inicialização
btnListarLigas.addEventListener("click", listarLigas);
btnListarTimes.addEventListener("click", ()=>{/* Implementar listagem de times */});

window.addEventListener("DOMContentLoaded", ()=>{ listarLigas(); });
