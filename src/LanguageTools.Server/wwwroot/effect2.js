document.documentElement.classList.add("effect2-enabled");

document.querySelectorAll(".effect2-word").forEach((word) => {
    let fadeTimeout;

    word.addEventListener("pointerenter", () => {
        window.clearTimeout(fadeTimeout);
        word.classList.add("is-changing");

        fadeTimeout = window.setTimeout(() => {
            word.textContent = word.dataset.ukrainian;
            word.classList.remove("is-changing");
        }, 80);
    });

    word.addEventListener("pointerleave", () => {
        window.clearTimeout(fadeTimeout);
        word.textContent = word.dataset.latin;
        word.classList.remove("is-changing");
    });
});
