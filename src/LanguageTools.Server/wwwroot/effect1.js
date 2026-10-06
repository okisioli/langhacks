document.documentElement.classList.add("effect1-enabled");

document.querySelectorAll(".hover-letter").forEach((letter) => {
    window.addHoverReplacement(letter);
});
