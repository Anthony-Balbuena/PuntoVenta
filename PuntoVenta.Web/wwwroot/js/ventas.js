(() => {
    const form = document.getElementById("form-venta");
    const linesContainer = document.getElementById("lineas-venta");
    const lineTemplate = document.getElementById("plantilla-linea");
    const addLineButton = document.getElementById("agregar-linea");
    const totalOutput = document.getElementById("total-venta");
    const summaryLines = document.getElementById("resumen-lineas");
    const summaryUnits = document.getElementById("resumen-unidades");
    let previousTotalText = "";

    if (!form || !linesContainer || !lineTemplate || !addLineButton || !totalOutput) {
        return;
    }

    const moneyFormat = new Intl.NumberFormat("es-DO", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });

    const rows = () => Array.from(linesContainer.querySelectorAll(".sale-line"));

    function renumberRows() {
        rows().forEach((row, index) => {
            row.querySelectorAll("[name]").forEach((control) => {
                control.name = control.name.replace(/Detalles\[\d+\]/g, `Detalles[${index}]`);
            });
            row.querySelectorAll("[id]").forEach((control) => {
                control.id = control.id.replace(/Detalles_\d+__/g, `Detalles_${index}__`);
            });
            row.querySelectorAll("[for]").forEach((label) => {
                label.htmlFor = label.htmlFor.replace(/Detalles_\d+__/g, `Detalles_${index}__`);
            });
            row.querySelectorAll("[data-valmsg-for]").forEach((message) => {
                message.dataset.valmsgFor = message.dataset.valmsgFor
                    .replace(/Detalles\[\d+\]/g, `Detalles[${index}]`);
            });
        });

        const canRemove = rows().length > 1;
        linesContainer.querySelectorAll(".remove-line").forEach((button) => {
            button.disabled = !canRemove;
        });
    }

    function updateTotals() {
        let total = 0;
        let units = 0;
        const currentRows = rows();

        currentRows.forEach((row) => {
            const product = row.querySelector(".product-select");
            const quantityInput = row.querySelector(".quantity-input");
            const subtotalOutput = row.querySelector(".line-subtotal");
            const option = product?.selectedOptions[0];
            const price = Number.parseFloat(option?.dataset.price ?? "0");
            const quantity = Number.parseInt(quantityInput?.value ?? "0", 10);
            const stock = Number.parseInt(option?.dataset.stock ?? "0", 10);
            const hasSelection = Boolean(option?.value) && Number.isFinite(price) && Number.isFinite(quantity) && quantity > 0;
            const subtotal = hasSelection ? price * quantity : 0;

            if (quantityInput) {
                quantityInput.max = stock > 0 ? String(stock) : "";
            }
            if (subtotalOutput) {
                subtotalOutput.textContent = moneyFormat.format(subtotal);
            }
            if (hasSelection) {
                units += quantity;
            }
            total += subtotal;
        });

        const formattedTotal = moneyFormat.format(total);
        totalOutput.textContent = formattedTotal;
        if (summaryLines) {
            summaryLines.textContent = String(currentRows.length);
        }
        if (summaryUnits) {
            summaryUnits.textContent = String(units);
        }
        if (previousTotalText && previousTotalText !== formattedTotal) {
            totalOutput.classList.remove("is-updated");
            void totalOutput.offsetWidth;
            totalOutput.classList.add("is-updated");
        }
        previousTotalText = formattedTotal;
    }

    function refreshClientValidation() {
        const validator = window.jQuery?.validator?.unobtrusive;
        if (!validator) {
            return;
        }

        const jqueryForm = window.jQuery(form);
        jqueryForm.removeData("validator");
        jqueryForm.removeData("unobtrusiveValidation");
        validator.parse(form);
    }

    addLineButton.addEventListener("click", () => {
        const index = rows().length;
        const fragment = lineTemplate.content.cloneNode(true);
        const row = fragment.querySelector(".sale-line");

        row.querySelectorAll("[name], [id], [for], [data-valmsg-for]").forEach((element) => {
            for (const attribute of ["name", "id", "for", "data-valmsg-for"]) {
                const value = element.getAttribute(attribute);
                if (value?.includes("__index__")) {
                    element.setAttribute(attribute, value.replaceAll("__index__", String(index)));
                }
            }
        });

        linesContainer.append(fragment);
        renumberRows();
        refreshClientValidation();
        updateTotals();
        linesContainer.lastElementChild.querySelector(".product-select")?.focus();
    });

    linesContainer.addEventListener("click", (event) => {
        if (!(event.target instanceof Element)) {
            return;
        }

        const removeButton = event.target.closest(".remove-line");
        if (!removeButton || rows().length <= 1) {
            return;
        }

        removeButton.closest(".sale-line")?.remove();
        renumberRows();
        refreshClientValidation();
        updateTotals();
    });

    linesContainer.addEventListener("input", updateTotals);
    linesContainer.addEventListener("change", updateTotals);
    renumberRows();
    updateTotals();
})();
