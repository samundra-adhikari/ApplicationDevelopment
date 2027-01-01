
let searchElement = null;
let searchInput = null;
let pointerNearSearch = false;
let escapeDismissed = false;

function isModalOpen() {
    return document.querySelector(".modal-backdrop") !== null;
}

function showSearch() {
    if (!searchElement || isModalOpen()) return;
    searchElement.classList.add("search-visible");
}

function hideSearch() {
    if (!searchElement) return;
    if (searchElement.contains(document.activeElement)) return;

    searchElement.classList.remove("search-visible");
}

function isPointerNearRect(event, rect, buffer) {
    return (
        event.clientX >= rect.left - buffer &&
        event.clientX <= rect.right + buffer &&
        event.clientY >= rect.top - buffer &&
        event.clientY <= rect.bottom + buffer
    );
}

function handlePointerMove(event) {
    if (!searchElement) return;

    if (isModalOpen()) {
        searchElement.classList.remove("search-visible");
        return;
    }

    const buffer = 55;
    pointerNearSearch = isPointerNearRect(event, searchElement.getBoundingClientRect(), buffer);

    if (!pointerNearSearch) {
        const popups = searchElement.querySelectorAll(".filter-popup, .search-panel, .fd-menu");
        for (const popup of popups) {
            if (isPointerNearRect(event, popup.getBoundingClientRect(), buffer)) {
                pointerNearSearch = true;
                break;
            }
        }
    }

    if (pointerNearSearch && !escapeDismissed) {
        showSearch();
    } else if (!pointerNearSearch) {
        escapeDismissed = false;
        hideSearch();
    }
}

function handleKeyboard(event) {
    if (!searchElement || !searchInput) return;

    if (isModalOpen()) return;

    if (event.key === "Escape") {
        escapeDismissed = true;
        searchInput.blur();
        searchElement.classList.remove("search-visible");
        return;
    }

    if (event.ctrlKey || event.altKey || event.metaKey) return;
    if (event.key.length !== 1) return;

    const target = event.target;

    if (
        target instanceof HTMLInputElement ||
        target instanceof HTMLTextAreaElement ||
        target.isContentEditable
    ) return;

    event.preventDefault();

    showSearch();
    searchInput.focus();

    searchInput.value += event.key;

    searchInput.dispatchEvent(
        new Event("input", { bubbles: true })
    );
}

function handleFocusOut() {
    setTimeout(() => {
        if (
            searchElement &&
            !searchElement.contains(document.activeElement)
        ) {
            hideSearch();
        }
    }, 100);
}

export function initializeSearchVisibility() {

    console.log("SEARCH VISIBILITY INITIALIZED");

    searchElement = document.querySelector(".floating-search");

    if (!searchElement) {
        console.log("Search element NOT found!");
        return;
    }

    searchInput = searchElement.querySelector(".search-input");

    if (!searchInput) {
        console.log("Search input NOT found!");
        return;
    }

    console.log("Search element and input found!");

    document.addEventListener("pointermove", handlePointerMove);
    document.addEventListener("keydown", handleKeyboard);

    searchElement.addEventListener("focusout", handleFocusOut);
}

export function disposeSearchVisibility() {
    document.removeEventListener("pointermove", handlePointerMove);
    document.removeEventListener("keydown", handleKeyboard);

    if (searchElement) {
        searchElement.removeEventListener("focusout", handleFocusOut);
    }

    searchElement = null;
    searchInput = null;
    pointerNearSearch = false;
    escapeDismissed = false;
}

export function showSearchVisibility() {
    escapeDismissed = false;
    showSearch();
}

export function dismissSearchVisibility() {
    escapeDismissed = true;

    if (searchInput) {
        searchInput.blur();
    }

    if (searchElement) {
        searchElement.classList.remove("search-visible");
    }
}

export function scrollToRow(elementId) {
    const el = document.getElementById(elementId);
    if (!el) return;

    el.scrollIntoView({ behavior: "smooth", block: "center" });
}
