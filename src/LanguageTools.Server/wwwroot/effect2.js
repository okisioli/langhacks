document.documentElement.classList.add("effect2-enabled");

function addWordReplacement(word, hoverTarget = word) {
    const latinWord = word.textContent;
    let replacementTimeout;

    hoverTarget.addEventListener("pointerenter", () => {
        window.clearTimeout(replacementTimeout);
        word.classList.add("is-changing");

        replacementTimeout = window.setTimeout(() => {
            word.textContent = word.dataset.ukrainian;
            word.classList.remove("is-changing");
        }, 80);
    });

    hoverTarget.addEventListener("pointerleave", () => {
        window.clearTimeout(replacementTimeout);
        word.textContent = latinWord;
        word.classList.remove("is-changing");
    });
}

document.querySelectorAll("[data-hover-word]").forEach((word) => {
    const hoverTarget = word.dataset.hoverWord === "telegram"
        ? document.querySelector(".cta")
        : word;

    addWordReplacement(word, hoverTarget);
});
