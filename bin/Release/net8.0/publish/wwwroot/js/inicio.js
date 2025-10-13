const startBtn = document.getElementById("startBtn");

// Clique no botão leva para a página principal
startBtn.addEventListener("click", () => {
    window.location.href = "/index.html";
});

// Redireciona automaticamente após 20 segundos
setTimeout(() => {
    window.location.href = "/index.html";
}, 20000);
