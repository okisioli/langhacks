window.addHoverReplacement = (element, fadeDelay = 0) => {
    const originalText = element.textContent;
    let replacementTimeout;

    element.addEventListener("pointerenter", () => {
        window.clearTimeout(replacementTimeout);

        if (fadeDelay > 0) {
            element.classList.add("is-changing");
            replacementTimeout = window.setTimeout(() => {
                element.textContent = element.dataset.ukrainian;
                element.classList.remove("is-changing");
            }, fadeDelay);
        } else {
            element.textContent = element.dataset.ukrainian;
        }
    });

    element.addEventListener("pointerleave", () => {
        window.clearTimeout(replacementTimeout);
        element.textContent = originalText;
        element.classList.remove("is-changing");
    });
};
