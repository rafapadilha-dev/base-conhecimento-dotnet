// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("#Cpf").forEach((el) => {
        if (!(el instanceof HTMLInputElement)) return;

        el.addEventListener("input", () => {
            let value = el.value.replace(/\D/g, "").slice(0, 11);

            value = value.replace(/(\d{3})(\d)/, "$1.$2");
            value = value.replace(/(\d{3})(\d)/, "$1.$2");
            value = value.replace(/(\d{3})(\d{1,2})$/, "$1-$2");

            el.value = value;
        });
    });
});

function limparInput() {
    let anexosInput = document.getElementById('attachments');

    if (anexosInput instanceof HTMLInputElement)
        anexosInput.value = "";
}