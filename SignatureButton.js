(function () {
    var id = "eh-continue-all-signatures";
    var panel = document.querySelector('[class*="signature-unlock-event-panel_"]');
    var row = panel && panel.querySelector('[class*="button-row_"][class*="actions_"]');
    var existing = document.getElementById(id);
    if (existing && row && row.contains(existing)) return;
    if (existing) existing.parentNode.removeChild(existing);
    if (!row) return;

    // Only the signature panel's OK button has this label in its action row.
    // Keep the game's original handler, focus and controller hints on OK.
    var ok = row.querySelector("button");
    if (!ok || ok.disabled || !ok.querySelector('[class*="button-label_"]')) return;

    var button = document.createElement("button");
    button.id = id;
    button.type = "button";
    button.className = ok.className.replace(/\b(focused|selected)\b/g, "").trim();
    button.textContent = "CONTINUE ALL";
    button.setAttribute("aria-label", "Continue All");
    button.addEventListener("click", function (event) {
        event.preventDefault();
        event.stopPropagation();
        engine.trigger("EH_ContinueAll_DismissSignatureUnlocks");
    });

    var reverse = window.getComputedStyle(row).flexDirection === "row-reverse";
    var parent = ok.parentNode;
    parent.insertBefore(button, reverse ? ok.nextSibling : ok);
})();
