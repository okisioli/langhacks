document.documentElement.classList.add("effect2-enabled");
const wordTransitions = new Map();

function addWordReplacement(word, hoverTargets, matchingHeart = null) {
    const latinWord = word.textContent;
    let replacementTimeout;
    let leaveTimeout;

    function transitionTo(ukrainian) {
        window.clearTimeout(replacementTimeout);
        window.clearTimeout(leaveTimeout);
        word.classList.toggle("is-hovered", ukrainian);
        matchingHeart?.classList.toggle("is-active", ukrainian);
        word.classList.add("is-changing");

        replacementTimeout = window.setTimeout(() => {
            word.textContent = ukrainian ? word.dataset.ukrainian : latinWord;
            word.classList.remove("is-changing");
        }, 80);
    }

    function activate() {
        transitionTo(true);
    }

    function deactivate() {
        window.clearTimeout(replacementTimeout);
        window.clearTimeout(leaveTimeout);
        leaveTimeout = window.setTimeout(() => transitionTo(false), 100);
    }

    hoverTargets.forEach((target) => {
        target.addEventListener("pointerenter", activate);
        target.addEventListener("pointerleave", deactivate);
    });

    return () => transitionTo(word.textContent !== word.dataset.ukrainian);
}

document.querySelectorAll("[data-hover-word]").forEach((word) => {
    const wordName = word.dataset.hoverWord;
    const matchingHeart = document.querySelector(`[data-hover-heart="${wordName}"]`);
    const hoverTargets = wordName === "telegram"
        ? [document.querySelector(".cta")]
        : [word];

    wordTransitions.set(wordName, addWordReplacement(word, hoverTargets, matchingHeart));
});

document.addEventListener("conversation:message-added", () => {
    const styles = getComputedStyle(document.documentElement);
    const chancePercent = Number(styles.getPropertyValue("--conversation-word-transition-chance"));
    if (Math.random() * 100 >= chancePercent) return;

    const kyivSharePercent = Number(styles.getPropertyValue("--conversation-word-kyiv-share"));
    const wordName = Math.random() * 100 < kyivSharePercent ? "kyiv" : "ukraine";
    wordTransitions.get(wordName)?.();
});
