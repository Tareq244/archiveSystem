function createSelectElement(id, labelText) {
    const group = document.createElement('div');
    group.className = 'custom-modal-form-group dynamic-folder-select';

    const label = document.createElement('label');
    label.textContent = labelText;

    const select = document.createElement('select');
    select.id = id;
    select.className = 'custom-modal-input';

    group.appendChild(label);
    group.appendChild(select);
    return { group, select };
}

function loadFolderOptions(parentId, selectElement, callback) {
    selectElement.innerHTML = '<option value="">Loading...</option>';

    fetch(`/Item/GetParents?parentId=${parentId || ''}`)
        .then(res => res.json())
        .then(data => {
            selectElement.innerHTML = '<option value="">-- Select Folder --</option>';
            if (data && data.length > 0) {
                data.forEach(folder => {
                    const opt = document.createElement('option');
                    opt.value = folder.id;
                    opt.textContent = folder.name;
                    selectElement.appendChild(opt);
                });
                if (callback) callback(true);
            } else {
                selectElement.innerHTML = '<option value="">No subfolders found</option>';
                if (callback) callback(false);
            }
        })
        .catch(err => {
            console.error('Error loading folders:', err);
            selectElement.innerHTML = '<option value="">Error loading data</option>';
        });
}

function setupDynamicSelects(container, typeSelect) {
    function clearDynamicSelects() {
        container.innerHTML = '';
    }

    function addNewSelect(parentId, level) {
        const existingSelects = container.querySelectorAll('.dynamic-folder-select');
        existingSelects.forEach((el, index) => {
            if (index >= level) el.remove();
        });

        const { group, select } = createSelectElement(`select_level_${level}`, `Select Level ${level + 1}`);
        container.appendChild(group);

        loadFolderOptions(parentId, select, (hasData) => {
            if (!hasData && level > 0) {
                select.parentElement.remove();
            }
        });

        select.addEventListener('change', function () {
            const selectedId = this.value;
            if (selectedId) {
                addNewSelect(selectedId, level + 1);
            } else {
                const deeperSelects = container.querySelectorAll('.dynamic-folder-select');
                deeperSelects.forEach((el, index) => {
                    if (index > level) el.remove();
                });
            }
        });
    }

    typeSelect.addEventListener('change', function () {
        clearDynamicSelects();
        if (this.value === 'child') {
            addNewSelect(null, 0);
        }
    });

    return { clearDynamicSelects, addNewSelect };
}

function showInputSwal(options) {
    const overlay = document.createElement('div');
    overlay.className = 'custom-modal-overlay';
    overlay.id = 'folderModalOverlay';

    overlay.innerHTML = `
        <div class="custom-modal-box">
            ${options.imageUrl ? `<img src="${options.imageUrl}" alt="icon">` : ''}
            <h3>${options.title || 'Create Folder'}</h3>

            <div class="custom-modal-form-group">
                <label>${options.lableName || 'Folder Name'}</label>
                <input type="text" id="customFolderName" class="custom-modal-input" placeholder="${options.placeholder || 'Enter name...'}">
            </div>

            <div class="custom-modal-form-group">
                <label>Location Type</label>
                <select id="customFolderType" class="custom-modal-input">
                    <option value="root">Root (Main Directory)</option>
                    <option value="child">Inside Another Folder</option>
                </select>
            </div>

            <div id="dynamicSelectContainer">
                <!-- Dynamic selects will be injected here -->
            </div>

            <div class="custom-modal-actions">
                <button type="button" class="btn-cancel" onclick="closeFolderModal()">Cancel</button>
                <button type="button" class="btn-save" id="btnSubmitFolder">Save</button>
            </div>
        </div>
    `;

    document.body.appendChild(overlay);

    const typeSelect = document.getElementById('customFolderType');
    const container = document.getElementById('dynamicSelectContainer');

    function clearDynamicSelects() {
        container.innerHTML = '';
    }

    function addNewSelect(parentId, level) {
        // Remove any selects that are at a deeper level than the current one being changed
        const existingSelects = container.querySelectorAll('.dynamic-folder-select');
        existingSelects.forEach((el, index) => {
            if (index >= level) el.remove();
        });

        const { group, select } = createSelectElement(`select_level_${level}`, `Select Level ${level + 1}`);
        container.appendChild(group);

        loadFolderOptions(parentId, select, (hasData) => {
            if (!hasData && level > 0) {
                // If no subfolders, we can show a small hint or just leave it
                select.parentElement.remove();
            }
        });

        select.addEventListener('change', function () {
            const selectedId = this.value;
            if (selectedId) {
                addNewSelect(selectedId, level + 1);
            } else {
                // If user resets to "Select Folder", remove deeper levels
                const deeperSelects = container.querySelectorAll('.dynamic-folder-select');
                deeperSelects.forEach((el, index) => {
                    if (index > level) el.remove();
                });
            }
        });
    }

    typeSelect.addEventListener('change', function () {
        clearDynamicSelects();
        if (this.value === 'child') {
            addNewSelect(null, 0); // Start with Root folders
        }
    });

    document.getElementById('btnSubmitFolder').onclick = function () {
        const name = document.getElementById('customFolderName').value.trim();
        const type = document.getElementById('customFolderType').value;

        let parentId = '';
        if (type === 'child') {
            // Get the value from the last select that has a value
            const allSelects = container.querySelectorAll('select');
            for (let i = allSelects.length - 1; i >= 0; i--) {
                if (allSelects[i].value) {
                    parentId = allSelects[i].value;
                    break;
                }
            }

            if (!parentId) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Selection Required',
                    text: 'Please select a parent folder or change location to Root.'
                });
                return;
            }
        }

        if (!name) {
            Swal.fire({
                title: 'Oops',
                text: 'Please enter a folder name',
                icon: 'error'
            });
            return;
        }

        // Create and submit form
        const form = document.createElement("form");
        form.method = "POST";
        form.action = options.action;

        const nameInput = document.createElement("input");
        nameInput.type = "hidden"; nameInput.name = "folderName"; nameInput.value = name;
        form.appendChild(nameInput);

        const parentInput = document.createElement("input");
        parentInput.type = "hidden"; parentInput.name = "parentId"; parentInput.value = parentId;
        form.appendChild(parentInput);

        document.body.appendChild(form);
        form.submit();
    };
}

function closeFolderModal() {
    const modal = document.getElementById('folderModalOverlay');
    if (modal) modal.remove();
}

function showFileSwal(options) {
    const overlay = document.createElement('div');
    overlay.className = 'custom-modal-overlay';
    overlay.id = 'folderModalOverlay';

    overlay.innerHTML = `
        <div class="custom-modal-box">
            ${options.imageUrl ? `<img src="${options.imageUrl}" alt="icon">` : ''}
            <h3>${options.title || 'Upload File'}</h3>

            <div class="custom-modal-form-group">
                <label>${options.lableName || 'File Name'}</label>
                <input type="text" id="customFileName" class="custom-modal-input" placeholder="${options.placeholder || 'Enter name...'}">
            </div>

            <div class="custom-modal-form-group">
                <label>${options.fileLabel || 'Choose File'}</label>
                <input type="file" id="customFileInput" class="custom-modal-input" accept="${options.accept || '*/*'}">
            </div>

            <div class="custom-modal-form-group">
                <label>Location Type</label>
                <select id="customFolderType" class="custom-modal-input">
                    <option value="root">Root (Main Directory)</option>
                    <option value="child">Inside Another Folder</option>
                </select>
            </div>

            <div id="dynamicSelectContainer"></div>

            <div class="custom-modal-actions">
                <button type="button" class="btn-cancel" onclick="closeFolderModal()">Cancel</button>
                <button type="button" class="btn-save" id="btnSubmitFile">Save</button>
            </div>
        </div>
    `;

    document.body.appendChild(overlay);

    const typeSelect = document.getElementById('customFolderType');
    const container = document.getElementById('dynamicSelectContainer');
    const fileInput = document.getElementById('customFileInput');
    const fileNameInput = document.getElementById('customFileName');

    fileInput.addEventListener('change', function () {
        if (this.files && this.files.length > 0) {
            let fullName = this.files[0].name;
            fullName = fullName.replace(/\.[^/.]+$/, "");
            if (!fileNameInput.value.trim()) {
                fileNameInput.value = fullName;
            }
        }
    });

    // استخدام الدالة المساعدة
    setupDynamicSelects(container, typeSelect);

    document.getElementById('btnSubmitFile').onclick = function () {
        const name = document.getElementById('customFileName').value.trim();
        const fileInput = document.getElementById('customFileInput');
        const file = fileInput.files[0];
        const type = document.getElementById('customFolderType').value;

        let parentId = '';
        if (type === 'child') {
            const allSelects = container.querySelectorAll('select');
            for (let i = allSelects.length - 1; i >= 0; i--) {
                if (allSelects[i].value) {
                    parentId = allSelects[i].value;
                    break;
                }
            }

            if (!parentId) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Selection Required',
                    text: 'Please select a parent folder or change location to Root.'
                });
                return;
            }
        }

        if (!name) {
            Swal.fire({
                title: 'Oops',
                text: 'Please enter a file name',
                icon: 'error'
            });
            return;
        }

        if (!file) {
            Swal.fire({
                title: 'Oops',
                text: 'Please select a file to upload',
                icon: 'error'
            });
            return;
        }

        // استخدام FormData للتعامل مع الملفات
        const formData = new FormData();
        formData.append('fileName', name);
        formData.append('parentId', parentId);
        formData.append('file', file);

        // إرسال باستخدام fetch بدلاً من form submit
        fetch(options.action, {
            method: 'POST',
            body: formData,
            // لا نضيف Content-Type لأن fetch سيضيفه تلقائياً مع الـ boundary
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Success',
                        text: 'File uploaded successfully'
                    }).then(() => {
                        closeFolderModal();
                        if (options.onSuccess) options.onSuccess(data);
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: data.message || 'Failed to upload file'
                    });
                }
            })
            .catch(error => {
                console.error('Error uploading file:', error);
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'An error occurred while uploading'
                });
            });
    };
}