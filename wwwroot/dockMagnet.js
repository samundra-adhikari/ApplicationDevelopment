let dock = null;
let indicator = null;
let resizeObserver = null;
let mutationObserver = null;

function updateIndicatorPosition() {
    if (!dock || !indicator) return;

    const items = [...dock.querySelectorAll(".dock-item")];

    const activeIndex = items.findIndex(item =>
        item.classList.contains("active")
    );

    if (activeIndex < 0) return;

    const padding = 7;
    const availableWidth = dock.clientWidth - padding * 2;
    const slotWidth = availableWidth / items.length;

    indicator.style.setProperty(
        "--indicator-left",
        `${padding + activeIndex * slotWidth}px`
    );
}

export function initializeDockMagnet() {
    dock = document.querySelector(".floating-dock");

    if (!dock) return;

    indicator = dock.querySelector(".dock-indicator");

    if (!indicator) return;

    updateIndicatorPosition();

    // Enable smooth gliding after initial placement so load doesn't slide from slot 0.
    requestAnimationFrame(() => {
        if (indicator) {
            indicator.classList.add("is-ready");
        }
    });

    // Recalculate positioning when the dock changes size.
    resizeObserver = new ResizeObserver(updateIndicatorPosition);
    resizeObserver.observe(dock);

    // Track navigation changes.
    mutationObserver = new MutationObserver(updateIndicatorPosition);

    dock.querySelectorAll(".dock-item").forEach(item => {
        mutationObserver.observe(item, {
            attributes: true,
            attributeFilter: ["class"]
        });
    });

    window.addEventListener("resize", updateIndicatorPosition);
}

export function disposeDockMagnet() {
    if (resizeObserver) {
        resizeObserver.disconnect();
    }

    if (mutationObserver) {
        mutationObserver.disconnect();
    }

    window.removeEventListener("resize", updateIndicatorPosition);

    dock = null;
    indicator = null;
    resizeObserver = null;
    mutationObserver = null;
}
