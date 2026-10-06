document.documentElement.classList.add("effect2-enabled");

function addWordReplacement(word) {
    const latinWord = word.textContent;
    let replacementTimeout;

    word.addEventListener("pointerenter", () => {
        window.clearTimeout(replacementTimeout);
        word.classList.add("is-changing");

        replacementTimeout = window.setTimeout(() => {
            word.textContent = word.dataset.ukrainian;
            word.classList.remove("is-changing");
        }, 80);
    });

    word.addEventListener("pointerleave", () => {
        window.clearTimeout(replacementTimeout);
        word.textContent = latinWord;
        word.classList.remove("is-changing");
    });
}

document.querySelectorAll("[data-hover-word]").forEach((word) => {
    addWordReplacement(word);
});
