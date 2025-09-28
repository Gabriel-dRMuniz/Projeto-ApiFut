const apibaseurl = "http://localhost:5111/api";

// Mensagens
const mensagemGeralP = document.getElementById("mensagem");
const mensagemLigaP = document.getElementById("mensagemLiga");
const mensagemTimeP = document.getElementById("mensagemTime");

// Liga
const btnListarLigas = document.getElementById("btnListarLigas");
const listaLigasDiv = document.getElementById("listaLigas");
const ligaForm = document.getElementById("ligaForm");
const ligaIdInput = document.getElementById("ligaId");
const nomeLigaInput = document.getElementById("nomeLiga");
const paisLigaInput = document.getElementById("paisLiga");

// Time
const btnListarTimes = document.getElementById("btnListarTimes");
const listaTimesDiv = document.getElementById("listaTimes");
const timeForm = document.getElementById("timeForm");
const timeIdInput = document.getElementById("timeId");
const nomeTimeInput = document.getElementById("nomeTime");
const paisTimeInput = document.getElementById("paisTime");
const ligaSelect = document.getElementById("ligaSelect");

// Ligas com Times
const btnListarLigasComTimes = document.getElementById("btnListarLigasComTimes");
const ligasComTimesContainer = document.getElementById("ligasComTimesContainer");

// Helper
async function fetchJson(url, options) {
  const res = await fetch(url, options);
  if (!res.ok) { const text = await res.text(); throw new Error(text || "Erro de requisição"); }
  try { return await res.json(); } catch { return null; }
}

function mostrarMensagem(texto, tipo="success", elemento=mensagemGeralP) {
  if (!elemento) return;
  elemento.textContent = texto;
  elemento.className = `mensagem ${tipo}`;
  setTimeout(()=>elemento.textContent="",3000);
}

// ----------------- LIGAS -----------------
async function listarLigas() {
  try {
    const ligas = await fetchJson(`${apibaseurl}/liga`);
    listaLigasDiv.innerHTML = "";
    ligas.forEach(liga => {
      const div = document.createElement("div");
      div.classList.add("list-item");
      div.innerHTML = `<span>Nome: ${liga.nome} | País: ${liga.pais}</span>`;

      const btnEditar = document.createElement("button");
      btnEditar.textContent="Editar";
      btnEditar.onclick = ()=>carregarLigaPorId(liga.id);

      const btnDeletar = document.createElement("button");
      btnDeletar.textContent="Deletar";
      btnDeletar.onclick = ()=>deletarLiga(liga.id);

      div.append(btnEditar, btnDeletar);
      listaLigasDiv.appendChild(div);
    });
    carregarLigasSelect();
  } catch(err) { mostrarMensagem("Erro ao listar ligas: "+err.message,"error",mensagemLigaP); }
}

async function carregarLigaPorId(id){
  const liga = await fetchJson(`${apibaseurl}/liga/${id}`);
  ligaIdInput.value = liga.id;
  nomeLigaInput.value = liga.nome;
  paisLigaInput.value = liga.pais;
  mostrarMensagem(`Editando Liga: ${liga.nome}`,"success",mensagemLigaP);
}

ligaForm.addEventListener("submit", async e=>{
  e.preventDefault();
  const id = ligaIdInput.value;
  const nome = nomeLigaInput.value.trim();
  const pais = paisLigaInput.value.trim();
  if(!nome||!pais)return mostrarMensagem("Informe nome e país da liga","error",mensagemLigaP);

  try{
    const method = id?"PUT":"POST";
    const url = id?`${apibaseurl}/liga/${id}`:`${apibaseurl}/liga`;
    await fetchJson(url,{method,headers:{"Content-Type":"application/json"},body:JSON.stringify({nome,pais})});
    mostrarMensagem(`Liga ${id?"atualizada":"criada"} com sucesso!`,"success",mensagemLigaP);
    ligaForm.reset(); ligaIdInput.value="";
    listarLigas();
  }catch(err){ mostrarMensagem(err.message,"error",mensagemLigaP);}
});

async function deletarLiga(id){
  if(!confirm("Tem certeza que quer deletar essa liga?")) return;
  await fetchJson(`${apibaseurl}/liga/${id}`,{method:"DELETE"});
  mostrarMensagem("Liga deletada com sucesso!","success",mensagemLigaP);
  listarLigas();
}

// ----------------- TIMES -----------------
async function listarTimes() {
  const times = await fetchJson(`${apibaseurl}/time`);
  listaTimesDiv.innerHTML = "";
  times.forEach(time=>{
    const div = document.createElement("div");
    div.classList.add("list-item");
    const ligas = time.ligas.length>0 ? time.ligas.map(l=>l.nome).join(", ") : "N/A";
    div.innerHTML = `<span>Nome: ${time.nome} | País: ${time.pais} | Ligas: ${ligas}</span>`;

    const btnEditar = document.createElement("button");
    btnEditar.textContent="Editar";
    btnEditar.onclick=()=>carregarTimePorId(time.id);

    const btnDeletar = document.createElement("button");
    btnDeletar.textContent="Deletar";
    btnDeletar.onclick=()=>deletarTime(time.id);

    div.append(btnEditar, btnDeletar);
    listaTimesDiv.appendChild(div);
  });
}

async function carregarTimePorId(id){
  const time = await fetchJson(`${apibaseurl}/time/${id}`);
  timeIdInput.value=time.id;
  nomeTimeInput.value=time.nome;
  paisTimeInput.value=time.pais;
  // seleciona múltiplas ligas
  Array.from(ligaSelect.options).forEach(opt=>{opt.selected = time.ligas.some(l=>l.id==opt.value)});
  mostrarMensagem(`Editando Time: ${time.nome}`,"success",mensagemTimeP);
}

timeForm.addEventListener("submit",async e=>{
  e.preventDefault();
  const id = timeIdInput.value;
  const nome = nomeTimeInput.value.trim();
  const pais = paisTimeInput.value.trim();
  const ligaIds = Array.from(ligaSelect.selectedOptions).map(opt=>Number(opt.value));
  if(!nome||!pais)return mostrarMensagem("Informe nome e país do time","error",mensagemTimeP);

  const method = id?"PUT":"POST";
  const url = id?`${apibaseurl}/time/${id}`:`${apibaseurl}/time`;
  await fetchJson(url,{method,headers:{"Content-Type":"application/json"},body:JSON.stringify({nome,pais,ligaIds})});
  mostrarMensagem(`Time ${id?"atualizado":"criado"} com sucesso!`,"success",mensagemTimeP);
  timeForm.reset(); timeIdInput.value="";
  listarTimes();
});

async function deletarTime(id){
  if(!confirm("Tem certeza que quer deletar esse time?")) return;
  await fetchJson(`${apibaseurl}/time/${id}`,{method:"DELETE"});
  mostrarMensagem("Time deletado com sucesso!","success",mensagemTimeP);
  listarTimes();
}

async function carregarLigasSelect(){
  const ligas = await fetchJson(`${apibaseurl}/liga`);
  ligaSelect.innerHTML = "";
  ligas.forEach(liga=>{
    const opt = document.createElement("option");
    opt.value=liga.id;
    opt.textContent=liga.nome;
    ligaSelect.appendChild(opt);
  });
}

// ----------------- LIGAS COM TIMES -----------------
async function listarLigasComTimes(){
  const ligas = await fetchJson(`${apibaseurl}/liga/com-times`);
  ligasComTimesContainer.innerHTML = "";
  ligas.forEach(liga=>{
    const div = document.createElement("div");
    div.classList.add("list-item");
    const titulo = document.createElement("strong");
    titulo.textContent=`Liga: ${liga.nome} (País: ${liga.pais})`;
    div.appendChild(titulo);

    const ul = document.createElement("ul");
    if(liga.times.length>0){
      liga.times.forEach(time=>{
        const li = document.createElement("li");
        li.textContent=`${time.nome} (${time.pais})`;
        ul.appendChild(li);
      });
    } else {
      const li = document.createElement("li");
      li.textContent="Nenhum time cadastrado";
      ul.appendChild(li);
    }
    div.appendChild(ul);
    ligasComTimesContainer.appendChild(div);
  });
}

// Inicialização
btnListarLigas.addEventListener("click",listarLigas);
btnListarTimes.addEventListener("click",listarTimes);
btnListarLigasComTimes.addEventListener("click",listarLigasComTimes);

window.addEventListener("DOMContentLoaded",()=>{
  listarLigas(); listarTimes(); carregarLigasSelect();
});
