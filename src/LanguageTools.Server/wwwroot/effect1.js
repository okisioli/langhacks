document.documentElement.classList.add("effect1-enabled");

document.querySelectorAll(".hover-letter").forEach((letter) => {
    const latinLetter = letter.textContent;

    letter.addEventListener("pointerenter", () => {
        letter.textContent = letter.dataset.ukrainian;
    });

    letter.addEventListener("pointerleave", () => {
        letter.textContent = latinLetter;
    });
});
