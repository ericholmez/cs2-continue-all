(function () {
    var id = "eh-continue-all-errors";
    var candidates = document.querySelectorAll('button, [role="button"], [class*="button_"]');
    var original = null;

    function label(element) {
        return element.textContent.trim().replace(/\s+/g, " ").toLowerCase();
    }

    for (var i = 0; i < candidates.length && !original; i++) {
        var candidate = candidates[i];
        if (label(candidate) !== "continue" || candidate.disabled ||
            !candidate.getBoundingClientRect().width) continue;

        var panel = candidate.parentElement;
        for (var depth = 0; panel && panel !== document.body && depth < 7; depth++) {
            var text = panel.textContent;
            if (/quit game/i.test(text) &&
                (/an error (?:has )?occurred/i.test(text) || /error[-_]dialog/i.test(panel.className))) {
                original = candidate;
                break;
            }
            panel = panel.parentElement;
        }
    }

    var existing = document.getElementById(id);
    if (existing && original && existing.parentElement === original.parentElement) return;
    if (existing) existing.parentNode.removeChild(existing);
    if (!original) return;

    var button = original.cloneNode(true);
    button.id = id;
    button.removeAttribute("autofocus");
    if (button.tagName === "BUTTON") button.setAttribute("type", "button");
    else {
        button.setAttribute("role", "button");
        button.tabIndex = 0;
        button.addEventListener("keydown", function (event) {
            if (event.key === "Enter" || event.key === " ") dismiss(event);
        });
    }

    var caption = button;
    while (caption.children.length === 1 && label(caption.firstElementChild) === "continue") {
        caption = caption.firstElementChild;
    }
    caption.textContent = "CONTINUE ALL";
    button.setAttribute("aria-label", "Continue All");

    function dismiss(event) {
        event.preventDefault();
        event.stopPropagation();
        engine.trigger("EH_ContinueAll_DismissQueuedErrors");
    }
    button.addEventListener("click", dismiss);

    var row = original.parentNode;
    var reverse = window.getComputedStyle(row).flexDirection === "row-reverse";
    row.insertBefore(button, reverse ? original.nextSibling : original);
})();
