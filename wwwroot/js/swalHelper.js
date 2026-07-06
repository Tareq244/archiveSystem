//function showInputSwal(options) {
//    Swal.fire({
//        title: options.title,
//        text: options.text,
//        imageUrl: options.imageUrl,
//        imageWidth: options.imageWidth || 120,
//        imageHeight: options.imageHeight || 120,
//        input: 'text',
//        inputPlaceholder: options.placeholder || '',
//        showCancelButton: true,
//        confirmButtonText: options.confirmText || 'Save',
//        cancelButtonText: options.cancelText || 'Cancel',
//        confirmButtonColor: '#198754',
//        cancelButtonColor: '#dc3545',
//        customClass: {
//            popup: 'mySwal',
//            confirmButton: 'btn btn-success',
//            cancelButton: 'btn btn-danger'
//        },
//        inputValidator: (value) => {
//            if (!value) {
//                return options.validationMessage || 'This field is required';
//            }
//        }
//    }).then((result) => {
//        if (result.isConfirmed) {
//            const form = document.createElement("form");
//            form.method = "POST";
//            form.action = options.action;
//            const input = document.createElement("input");
//            input.type = "hidden";
//            input.name = options.inputName || "name";
//            input.value = result.value;
//            form.appendChild(input);
//            document.body.appendChild(form);
//            form.submit();
//        }
//    });
//}


function showInputSwal(options) {

    Swal.fire({
        title: options.title,
                text: options.text,
                imageUrl: options.imageUrl,
                imageWidth: options.imageWidth || 120,
                imageHeight: options.imageHeight || 120,
                input: 'text',
                inputPlaceholder: options.placeholder || '',
                showCancelButton: true,
                confirmButtonText: options.confirmText || 'Save',
                cancelButtonText: options.cancelText || 'Cancel',
                confirmButtonColor: '#198754',
                cancelButtonColor: '#dc3545',
                customClass: {
                    popup: 'mySwal',
                    confirmButton: 'btn btn-success',
                    cancelButton: 'btn btn-danger'
                },

        html: `
            <div class="mb-2">
                <label>Location</label>
                <select id="folderType" class="swal2-input">
                    <option value="root">Root</option>
                    <option value="parent">Inside Folder</option>
                </select>
            </div>

            <div id="parentContainer" style="display:none;">
                <label>Parent</label>
                <select id="parentSelect" class="swal2-input">
                    ${options.parentOptions || ''}
                </select>
            </div>

        `,

        didOpen: () => {

            const folderType = document.getElementById('folderType');
            const parentContainer = document.getElementById('parentContainer');

            folderType.addEventListener('change', function () {
                if (this.value === 'parent') {
                    parentContainer.style.display = 'block';
                } else {
                    parentContainer.style.display = 'none';
                }
            });
        },

        preConfirm: () => {

            const name = document.getElementById('folderName').value;
            const type = document.getElementById('folderType').value;
            const parentId = document.getElementById('parentSelect')?.value || null;

            if (!name) {
                Swal.showValidationMessage("Folder name is required");
                return false;
            }

            return {
                name,
                type,
                parentId
            };
        }

    }).then((result) => {

        if (result.isConfirmed) {

            const form = document.createElement("form");
            form.method = "POST";
            form.action = options.action;

            const inputs = result.value;

            for (let key in inputs) {
                const input = document.createElement("input");
                input.type = "hidden";
                input.name = key;
                input.value = inputs[key];
                form.appendChild(input);
            }

            document.body.appendChild(form);
            form.submit();
        }
    });
}