document.documentElement.classList.add("effect2-enabled");

function addWordReplacement(word, hoverTargets, matchingHeart = null) {
    const latinWord = word.textContent;
    let replacementTimeout;
    let leaveTimeout;

    function activate() {
        window.clearTimeout(replacementTimeout);
        window.clearTimeout(leaveTimeout);
        word.classList.add("is-hovered");
        matchingHeart?.classList.add("is-active");
        word.classList.add("is-changing");

        replacementTimeout = window.setTimeout(() => {
            word.textContent = word.dataset.ukrainian;
            word.classList.remove("is-changing");
        }, 80);
    }

    function deactivate() {
        window.clearTimeout(replacementTimeout);
        window.clearTimeout(leaveTimeout);
        leaveTimeout = window.setTimeout(() => {
            word.classList.add("is-changing");

            replacementTimeout = window.setTimeout(() => {
                word.textContent = latinWord;
                word.classList.remove("is-changing", "is-hovered");
                matchingHeart?.classList.remove("is-active");
            }, 80);
        }, 100);
    }

    hoverTargets.forEach((target) => {
        target.addEventListener("pointerenter", activate);
        target.addEventListener("pointerleave", deactivate);
    });
}

document.querySelectorAll("[data-hover-word]").forEach((word) => {
    const wordName = word.dataset.hoverWord;
    const matchingHeart = document.querySelector(`[data-hover-heart="${wordName}"]`);
    const hoverTargets = wordName === "telegram"
        ? [document.querySelector(".cta")]
        : [word];

    addWordReplacement(word, hoverTargets, matchingHeart);
});
