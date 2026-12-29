
let dock = null;
let indicator = null;
let resizeObserver = null;
let mutationObserver = null;
let retractTimer = null;

function clearRetractTimer() {
    if (retractTimer !== null) {
        clearTimeout(retractTimer);
        retractTimer = null;
    }
}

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

    resetMagnet(true);
}

function handlePointerMove(event) {
    if (!dock || !indicator) return;

    // Respect reduced-motion preferences.
    if (window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        resetMagnet(true);
        return;
    }

    const activeItem = dock.querySelector(".dock-item.active");

    if (!activeItem) return;

    const rect = activeItem.getBoundingClientRect();

    const centerX = rect.left + rect.width / 2;
    const centerY = rect.top + rect.height / 2;

    const dx = event.clientX - centerX;
    const dy = event.clientY - centerY;

    const distance = Math.sqrt(dx * dx + dy * dy);

    // Avoid showing an extension when the cursor is directly centered.
    if (Math.abs(dx) < 6) {
        resetMagnet();
        return;
    }

    // Calculate attraction based on cursor distance.
    const range = 220;
    const strength = Math.max(0, 1 - distance / range);

    // Smooth out the attraction.
    const smoothStrength =
        strength * strength * (3 - 2 * strength);

    // Maximum extension length (keeps visible point short of adjacent midpoint).
    const maxStretch = 18;
    const stretch = maxStretch * smoothStrength;

    if (stretch <= 0.5) {
        resetMagnet();
        return;
    }

    clearRetractTimer();

    // Set the extension length.
    indicator.style.setProperty(
        "--magnet-stretch",
        `${stretch}px`
    );

    // Decide which side should extend.
    indicator.classList.toggle(
        "pulling-right",
        dx > 0
    );

    indicator.classList.toggle(
        "pulling-left",
        dx < 0
    );
}

function resetMagnet(immediate = false) {
    if (!indicator) return;

    clearRetractTimer();

    indicator.style.setProperty("--magnet-stretch", "0px");

    if (immediate) {
        indicator.classList.remove("pulling-left");
        indicator.classList.remove("pulling-right");
        return;
    }

    // Keep direction class while width retracts back into the circle core
    // so the extension does not snap sideways mid-transition.
    retractTimer = setTimeout(() => {
        if (indicator) {
            indicator.classList.remove("pulling-left");
            indicator.classList.remove("pulling-right");
        }
        retractTimer = null;
    }, 140);
}

function handlePointerLeave() {
    resetMagnet(false);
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

    // Track cursor movement inside the dock.
    dock.addEventListener("pointermove", handlePointerMove);

    // Return to the normal circle when the cursor leaves.
    dock.addEventListener("pointerleave", handlePointerLeave);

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
    if (dock) {
        dock.removeEventListener("pointermove", handlePointerMove);
        dock.removeEventListener("pointerleave", handlePointerLeave);
    }

    if (resizeObserver) {
        resizeObserver.disconnect();
    }

    if (mutationObserver) {
        mutationObserver.disconnect();
    }

    window.removeEventListener("resize", updateIndicatorPosition);

    resetMagnet(true);

    dock = null;
    indicator = null;
    resizeObserver = null;
    mutationObserver = null;
}
