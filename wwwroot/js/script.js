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

function mostrarMensagem(texto, tipo="success", elemento) {
  if (!elemento) return;
  elemento.textContent = texto;
  elemento.className = `mensagem ${tipo}`;
  setTimeout(()=>elemento.textContent="",3000);
}

// Listar Ligas
async function listarLigas() {
  try {
    const ligas = await fetchJson(`${apibaseurl}/liga`);
    listaLigasDiv.innerHTML = "";
    ligaSelect.innerHTML = "";
    ligas.forEach(liga => {
      const div = document.createElement("div");
      div.classList.add("list-item");
      div.textContent = `Nome: ${liga.nome} | País: ${liga.pais}`;
      listaLigasDiv.appendChild(div);

      const option = document.createElement("option");
      option.value = liga.id;
      option.textContent = liga.nome;
      ligaSelect.appendChild(option);
    });
  } catch (err) {
    mostrarMensagem("Erro ao carregar ligas", "error", mensagemLigaP);
    console.error(err);
  }
}

// Criar/Atualizar Liga
ligaForm.addEventListener("submit", async (e) => {
  e.preventDefault();
  const id = ligaIdInput.value;
  const dto = { nome: nomeLigaInput.value, pais: paisLigaInput.value };

  try {
    if (id) {
      await fetchJson(`${apibaseurl}/liga/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dto)
      });
      mostrarMensagem("Liga atualizada com sucesso", "success", mensagemLigaP);
    } else {
      await fetchJson(`${apibaseurl}/liga`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dto)
      });
      mostrarMensagem("Liga criada com sucesso", "success", mensagemLigaP);
    }
    ligaForm.reset();
    await listarLigas();
  } catch (err) {
    mostrarMensagem("Erro ao salvar liga", "error", mensagemLigaP);
    console.error(err);
  }
});

// Listar Times
async function listarTimes() {
  try {
    const times = await fetchJson(`${apibaseurl}/time`);
    listaTimesDiv.innerHTML = "";
    times.forEach(time => {
      const div = document.createElement("div");
      div.classList.add("list-item");
      div.textContent = `Nome: ${time.nome} | País: ${time.pais} | Ligas: ${time.ligas.map(l => l.nome).join(", ")}`;
      listaTimesDiv.appendChild(div);
    });
  } catch (err) {
    mostrarMensagem("Erro ao carregar times", "error", mensagemTimeP);
    console.error(err);
  }
}

// Criar/Atualizar Time
timeForm.addEventListener("submit", async (e) => {
  e.preventDefault();
  const id = timeIdInput.value;
  const selectedLigas = Array.from(ligaSelect.selectedOptions).map(o => parseInt(o.value));
  const dto = { nome: nomeTimeInput.value, pais: paisTimeInput.value, ligaIds: selectedLigas };

  try {
    if (id) {
      await fetchJson(`${apibaseurl}/time/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dto)
      });
      mostrarMensagem("Time atualizado com sucesso", "success", mensagemTimeP);
    } else {
      await fetchJson(`${apibaseurl}/time`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dto)
      });
      mostrarMensagem("Time criado com sucesso", "success", mensagemTimeP);
    }
    timeForm.reset();
    await listarTimes();
  } catch (err) {
    mostrarMensagem("Erro ao salvar time", "error", mensagemTimeP);
    console.error(err);
  }
});

// Inicialização
btnListarLigas.addEventListener("click", listarLigas);
btnListarTimes.addEventListener("click", listarTimes);
window.addEventListener("DOMContentLoaded", () => {
  listarLigas();
  listarTimes();
});
