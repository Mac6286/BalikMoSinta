// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

(() => {
    function initializeRemovableFileInputs() {
        document.querySelectorAll("[data-removable-file-input]").forEach(input => {
            const fileList = input.parentElement.querySelector("[data-removable-file-list]");
            if (!fileList) {
                return;
            }

            let selectedFiles = Array.from(input.files);
            let previewUrls = [];

            function revokePreviewUrls() {
                previewUrls.forEach(url => URL.revokeObjectURL(url));
                previewUrls = [];
            }

            function renderSelectedFiles() {
                revokePreviewUrls();
                fileList.replaceChildren();

                selectedFiles.forEach((file, index) => {
                    const card = document.createElement("div");
                    card.className = "border rounded p-2 text-center bg-light";

                    if (file.type && file.type.startsWith("image/")) {
                        const previewUrl = URL.createObjectURL(file);
                        previewUrls.push(previewUrl);

                        const img = document.createElement("img");
                        img.src = previewUrl;
                        img.alt = file.name;
                        img.title = file.name;
                        img.className = "rounded d-block mb-1";
                        img.style.width = "90px";
                        img.style.height = "90px";
                        img.style.objectFit = "cover";
                        card.appendChild(img);
                    } else {
                        const name = document.createElement("span");
                        name.className = "small d-block mb-1 text-truncate";
                        name.style.maxWidth = "90px";
                        name.title = file.name;
                        name.textContent = file.name;
                        card.appendChild(name);
                    }

                    const removeButton = document.createElement("button");
                    removeButton.type = "button";
                    removeButton.className = "btn btn-sm btn-outline-danger py-0 px-2";
                    removeButton.textContent = "Remove";
                    removeButton.setAttribute("aria-label", `Remove ${file.name}`);
                    removeButton.addEventListener("click", () => {
                        selectedFiles.splice(index, 1);
                        const transfer = new DataTransfer();
                        selectedFiles.forEach(selectedFile => transfer.items.add(selectedFile));
                        input.files = transfer.files;
                        renderSelectedFiles();
                    });
                    card.appendChild(removeButton);

                    fileList.appendChild(card);
                });
            }

            input.addEventListener("change", () => {
                selectedFiles = Array.from(input.files);
                renderSelectedFiles();
            });

            renderSelectedFiles();
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initializeRemovableFileInputs);
    } else {
        initializeRemovableFileInputs();
    }
})();
