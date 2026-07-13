function loadFolders(parentId, parentSelect) {
    fetch(`/Item/GetParents?parentId=${parentId}`)
        .then(res => res.json())
        .then(data => {
            parentSelect.innerHTML =
                `<option value="">Select Folder</option>`;
            data.forEach(folder => {
                parentSelect.innerHTML += `
                    <option value="${folder.id}">
                        ${folder.name}
                    </option>
                `;
            });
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
                <label>${options.lableName || ''}</label>
                <input type="text" id="customFolderName" class="custom-modal-input" placeholder="${options.placeholder || 'Enter name...'}">
            </div>
            <div class="custom-modal-form-group">
                <label>Location</label>
                <select id="customFolderType" class="custom-modal-input">
                    <option value="null">Root (Main)</option>
                    <option value="parent">Inside Folder</option>
                </select>
            </div>
            <div id="customParentContainer" class="custom-modal-form-group" style="display:none;">
                <label>Select Parent</label>
                <select id="customParentSelect" class="custom-modal-input">
                    <option value="">Select Folder</option>
                </select>
            </div>
            <div class="custom-modal-actions">
                <button type="button" class="btn-cancel" onclick="closeFolderModal()">Cancel</button>
                <button type="button" class="btn-save" id="btnSubmitFolder">Save</button>
            </div>
        </div>
    `;
    document.body.appendChild(overlay);
    const typeSelect = document.getElementById('customFolderType');
    const parentContainer = document.getElementById('customParentContainer');
    const parentSelect = document.getElementById('customParentSelect');
    parentSelect.addEventListener('change', function () {
        const parentId = this.value;
        if (!parentId) return;
        fetch(`/Item/GetParents?parentId=${parentId}`)
            .then(response => response.json())
            .then(data => {

                parentSelect.innerHTML =
                    `<option value="${parentId}">
                    Current Folder
                 </option>`;
                data.forEach(folder => {
                    parentSelect.innerHTML += `
                    <option value="${folder.id}">
                        ${folder.name}
                    </option>
                `;
                });
            });
    });
    typeSelect.addEventListener('change', function () {
        if (this.value === 'parent') {
            parentContainer.style.display = 'block';
            loadFolders(null, parentSelect);
        }
        else {
            parentContainer.style.display = 'none';
        }
    });
    document.getElementById('btnSubmitFolder').onclick = function () {
        const name = document.getElementById('customFolderName').value.trim();
        const type = document.getElementById('customFolderType').value;
        const parentId = (type === 'parent') ? document.getElementById('customParentSelect').value : '';
        if (!name) {
            Swal.fire({
                title: 'Oop\'s',
                imageUrl: "/gif/delete.gif",
                imageWidth: 120,
                imageHeight: 120,
                text: 'Please enter a folder name',
                confirmButtonText: 'OK',
                customClass: {
                    popup: 'mySwal'
                }
            });
            return;
        }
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
    if (modal) {
        modal.remove();
            return;
    }
}
function accepte(){
Swal.fire({
    title: 'Done',
    imageUrl: '/gif/approve.gif',
    imageWidth: 120,
    imageHeight: 120,
    text: 'Folder added successfully',
    confirmButtonText: 'OK'
}).then(() => {
    location.reload();
});
}