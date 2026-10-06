document.documentElement.classList.add("effect2-enabled");

document.querySelectorAll("[data-hover-word]").forEach((word) => {
    window.addHoverReplacement(word, 80);
});
