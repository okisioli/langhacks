(() => {
    const toggle = document.querySelector("#layout-toggle");
    const landing = document.querySelector(".landing");
    if (!toggle || !landing) return;

    function updateLayout() {
        landing.classList.toggle("landing--horizontal", toggle.checked);
    }

    toggle.addEventListener("change", updateLayout);
    updateLayout();
})();
