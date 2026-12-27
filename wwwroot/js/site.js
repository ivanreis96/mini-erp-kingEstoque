const menuToggle = document.querySelector(".menu-toggle");
const sidebar = document.querySelector("#sidebar");
const mobileScreen = window.matchMedia("(max-width: 991.98px)");

function closeMenu() {
    document.documentElement.classList.remove("sidebar-open");
    menuToggle.setAttribute("aria-expanded", "false");
    menuToggle.setAttribute("aria-label", "Abrir menu");
}

menuToggle.addEventListener("click", () => {
    const isOpen = document.documentElement.classList.toggle("sidebar-open");
    menuToggle.setAttribute("aria-expanded", String(isOpen));
    menuToggle.setAttribute("aria-label", isOpen ? "Fechar menu" : "Abrir menu");
    if (isOpen) {
        sidebar.querySelector(".sidebar-link").focus();
    }
});

mobileScreen.addEventListener("change", () => {
    const focusWasInSidebar = sidebar.contains(document.activeElement);
    closeMenu();
    if (mobileScreen.matches && focusWasInSidebar) {
        menuToggle.focus();
    }
});
document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && document.documentElement.classList.contains("sidebar-open")) {
        closeMenu();
        menuToggle.focus();
    }
});

document.documentElement.classList.add("js");
