document.querySelectorAll("[data-ukrainian]").forEach((letter) => {
    const latinLetter = letter.textContent;

    letter.addEventListener("pointerenter", () => {
        letter.textContent = letter.dataset.ukrainian;
    });

    letter.addEventListener("pointerleave", () => {
        letter.textContent = latinLetter;
    });
});
