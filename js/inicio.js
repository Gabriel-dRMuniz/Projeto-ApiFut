const startBtn = document.getElementById("startBtn");

// Clique no botão leva para fut360.html
startBtn.addEventListener("click", ()=>{ window.location.href="/html/index.html"; });

// Redireciona automaticamente após 3 segundos
setTimeout(()=>{ window.location.href="/html/index.html"; }, 20000);
