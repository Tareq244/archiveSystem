//function loadFolders(parentId, parentSelect) {
//    fetch(`/Item/GetParents?parentId=${parentId}`)
//        .then(res => res.json())
//        .then(data => {
//            parentSelect.innerHTML =
//                `<option value="">Select Folder</option>`;
//            data.forEach(folder => {
//                parentSelect.innerHTML += `
//                    <option value="${folder.id}">
//                        ${folder.name}
//                    </option>
//                `;
//            });
//        });
//}
//function showInputSwal(options) {
//    const overlay = document.createElement('div');
//    overlay.className = 'custom-modal-overlay';
//    overlay.id = 'folderModalOverlay';
//    overlay.innerHTML = `
//        <div class="custom-modal-box">
//            ${options.imageUrl ? `<img src="${options.imageUrl}" alt="icon">` : ''}
//            <h3>${options.title || 'Create Folder'}</h3>
//            <div class="custom-modal-form-group">
//                <label>${options.lableName || ''}</label>
//                <input type="text" id="customFolderName" class="custom-modal-input" placeholder="${options.placeholder || 'Enter name...'}">
//            </div>
//            <div class="custom-modal-form-group">
//                <label>Location</label>
//                <select id="customFolderType" class="custom-modal-input">
//                    <option value="null">Root (Main)</option>
//                    <option value="parent">Inside Folder</option>
//                </select>
//            </div>
//            <div id="customParentContainer" class="custom-modal-form-group" style="display:none;">
//                <label>Select Parent</label>
//                <select id="customParentSelect" class="custom-modal-input">
//                    <option value="">Select Folder</option>
//                </select>
//            </div>
//            <div class="custom-modal-actions">
//                <button type="button" class="btn-cancel" onclick="closeFolderModal()">Cancel</button>
//                <button type="button" class="btn-save" id="btnSubmitFolder">Save</button>
//            </div>
//        </div>
//    `;
//    document.body.appendChild(overlay);
//    const typeSelect = document.getElementById('customFolderType');
//    const parentContainer = document.getElementById('customParentContainer');
//    const parentSelect = document.getElementById('customParentSelect');
//    parentSelect.addEventListener('change', function () {
//        const parentId = this.value;
//        if (!parentId) return;
//        fetch(`/Item/GetParents?parentId=${parentId}`)
//            .then(response => response.json())
//            .then(data => {

//                parentSelect.innerHTML =
//                    `<option value="${parentId}">
//                    Current Folder
//                 </option>`;
//                data.forEach(folder => {
//                    parentSelect.innerHTML += `
//                    <option value="${folder.id}">
//                        ${folder.name}
//                    </option>
//                `;
//                });
//            });
//    });
//    typeSelect.addEventListener('change', function () {
//        if (this.value === 'parent') {
//            parentContainer.style.display = 'block';
//            loadFolders(null, parentSelect);
//        }
//        else {
//            parentContainer.style.display = 'none';
//        }
//    });
//    document.getElementById('btnSubmitFolder').onclick = function () {
//        const name = document.getElementById('customFolderName').value.trim();
//        const type = document.getElementById('customFolderType').value;
//        const parentId = (type === 'parent') ? document.getElementById('customParentSelect').value : '';
//        if (!name) {
//            Swal.fire({
//                title: 'Oop\'s',
//                imageUrl: "/gif/delete.gif",
//                imageWidth: 120,
//                imageHeight: 120,
//                text: 'Please enter a folder name',
//                confirmButtonText: 'OK',
//                customClass: {
//                    popup: 'mySwal'
//                }
//            });
//            return;
//        }
//        const form = document.createElement("form");
//        form.method = "POST";
//        form.action = options.action;
//        const nameInput = document.createElement("input");
//        nameInput.type = "hidden"; nameInput.name = "folderName"; nameInput.value = name;
//        form.appendChild(nameInput);
//        const parentInput = document.createElement("input");
//        parentInput.type = "hidden"; parentInput.name = "parentId"; parentInput.value = parentId;
//        form.appendChild(parentInput);
//        document.body.appendChild(form);
//        form.submit();
//    };
//}
//function closeFolderModal() {
//    const modal = document.getElementById('folderModalOverlay');
//    if (modal) {
//        modal.remove();
//            return;
//    }
//}
//function accepte(){
//Swal.fire({
//    title: 'Done',
//    imageUrl: '/gif/approve.gif',
//    imageWidth: 120,
//    imageHeight: 120,
//    text: 'Folder added successfully',
//    confirmButtonText: 'OK'
//}).then(() => {
//    location.reload();
//});
//}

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