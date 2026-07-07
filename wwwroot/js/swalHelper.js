function showInputSwal(options) {
    // 1. إنشاء حاوية النافذة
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
                    ${options.parentOptions || ''}
                </select>
            </div>

            <div class="custom-modal-actions">
                <button type="button" class="btn-cancel" onclick="closeFolderModal()">Cancel</button>
                <button type="button" class="btn-save" id="btnSubmitFolder">Save</button>
            </div>
        </div>
    `;

    document.body.appendChild(overlay);

    // 2. منطق إظهار/إخفاء قائمة الأب
    const typeSelect = document.getElementById('customFolderType');
    const parentContainer = document.getElementById('customParentContainer');

    typeSelect.addEventListener('change', function () {
        parentContainer.style.display = (this.value === 'parent') ? 'block' : 'none';
    });

    // 3. منطق الحفظ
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

        // إرسال البيانات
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

// وظيفة إغلاق النافذة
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