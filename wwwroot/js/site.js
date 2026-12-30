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

function formatCurrencyInput(value) {
    const digits = value.replace(/\D/g, "") || "0";
    const paddedDigits = digits.padStart(3, "0");
    const wholePart = paddedDigits.slice(0, -2).replace(/^0+(?=\d)/, "");
    const decimalPart = paddedDigits.slice(-2);

    return `${wholePart},${decimalPart}`;
}

function getCaretPositionAfterDigits(value, digitCount) {
    if (digitCount === 0) {
        return value.length;
    }

    let digitsSeen = 0;
    for (let index = 0; index < value.length; index += 1) {
        if (/\d/.test(value[index])) {
            digitsSeen += 1;
            if (digitsSeen === digitCount) {
                return index + 1;
            }
        }
    }

    return value.length;
}

document.querySelectorAll("[data-currency-input]").forEach((input) => {
    input.value = formatCurrencyInput(input.value);

    const moveCaretToEnd = () => {
        input.setSelectionRange(input.value.length, input.value.length);
    };
    input.addEventListener("focus", moveCaretToEnd);
    input.addEventListener("click", moveCaretToEnd);

    input.addEventListener("input", () => {
        const caretPosition = input.selectionStart === null
            ? input.value.length
            : input.selectionStart;
        const digitsBeforeCaret = input.value
            .slice(0, caretPosition)
            .replace(/\D/g, "")
            .length;

        input.value = formatCurrencyInput(input.value);
        const nextCaretPosition = getCaretPositionAfterDigits(
            input.value,
            digitsBeforeCaret
        );
        input.setSelectionRange(nextCaretPosition, nextCaretPosition);
    });
});
