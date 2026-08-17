function updateTime() {
    const now = new Date();

    document.getElementById("liveTime").textContent =
        now.toLocaleDateString() + " " + now.toLocaleTimeString();
}
updateTime();
setInterval(updateTime, 1000);

//darkLightMode
function toggleDarkMode() {
    document.body.classList.toggle('dark-mode');
    const icon = document.getElementById("themeIcon");
    icon.classList.add("icon-animate");
    setTimeout(() => {
        if (document.body.classList.contains('dark-mode')) {
            icon.className = 'fas fa-sun icon-animate';
            icon.style.color = '#ffc107';
        } else {
            icon.className = 'fas fa-moon icon-animate';
            icon.style.color = '#6c757d';
        }
    }, 150);

    setTimeout(() => {
        icon.classList.remove("icon-animate");
    }, 400);
}

document.addEventListener('DOMContentLoaded', function () {
    const icon = document.querySelector('#darkModeIcon');

    if (localStorage.getItem('darkMode') === 'enabled') {
        document.body.classList.add('dark-mode');
        if (icon) {
            icon.className = 'fas fa-sun';
            icon.style.color = '#ffc107';
        }
    } else {
        if (icon) {
            icon.className = 'fas fa-moon';
            icon.style.color = '#ffc107';
        }
    }
});
//end darkLightMode 
function createFolder() {
    fetch('/Item/GetParents')
        .then(res => res.json())
        .then(data => {
            let options = data.map(x =>
                `<option value="${x.id}">${x.name}</option>`
            ).join('');
            showInputSwal({
                title: "Create Folder",
                imageUrl: "/gif/folder.gif",
                action: "/Item/CreateFolder",
                lableName: "Folder Name",
                parentOptions: options,
            });
        });
}

function createFile() {
    fetch('/Item/GetParents')
        .then(res => res.json())
        .then(data => {
            let options = data.map(x =>
                `<option value="${x.id}">${x.name}</option>`
            ).join('');
            showFileSwal({
                title: "Create File",
                imageUrl: "/gif/folder.gif",
                action: "/Item/UploadFile",
                lableName: "File Name",
                fileLabel: "Choose File",
                placeholder: "Enter file name...",
                accept: "*/*",
                onSuccess: function (data) {
                    console.log('File uploaded successfully', data);
                    location.reload();
                }
            });
        });
}





function openFolder(id) {
    fetch(`/Home/GetFolderContent?parentId=${id || ''}`)
        .then(response => response.text())
        .then(html => {
            const container = document.getElementById('folderContent');
            if (container) {
                container.innerHTML = html;
                if (typeof GLightbox !== 'undefined') {
                    GLightbox({ selector: '.glightbox' });
                }
            }
            if (history.pushState) {
                const newUrl = id ? `?parentId=${id}` : window.location.pathname;
                history.pushState({ parentId: id }, '', newUrl);
            }
        })
        .catch(error => console.error('Error loading folder:', error));
}


document.addEventListener('DOMContentLoaded', function () {
    let clickTimer = null;
    let selectedFolder = null;

    function clearSelection() {
        document.querySelectorAll('.folder-card.selected').forEach(el => {
            el.classList.remove('selected');
        });
        selectedFolder = null;
    }

    document.querySelectorAll('.folder-card').forEach(card => {
        const icon = card.querySelector('.bi-folder, .bi-folder2, .bi-folder-fill, .bi-folder-plus');
        if (icon) {
            card.style.cursor = 'pointer';

            card.addEventListener('click', function (e) {
                e.stopPropagation();

                if (clickTimer) {
                    clearTimeout(clickTimer);
                    clickTimer = null;
                    return;
                }

                clickTimer = setTimeout(() => {
                    // هذا هو النقر الفردي
                    clearSelection();
                    this.classList.add('selected');
                    selectedFolder = this;
                    clickTimer = null;
                }, 300);
            });

            // حدث النقر المزدوج
            card.addEventListener('dblclick', function (e) {
                e.stopPropagation();

                // إلغاء النقر الفردي
                if (clickTimer) {
                    clearTimeout(clickTimer);
                    clickTimer = null;
                }

                // إزالة التحديد
                clearSelection();

                // الحصول على الـ id
                let id = null;
                const parent = this.closest('.col-6');
                if (parent) {
                    const link = parent.querySelector('a[data-id]');
                    if (link) {
                        id = link.dataset.id;
                    }
                }

                if (id) {
                    openFolder(id);
                }
            });
        }
    });

    // التعامل مع روابط الـ breadcrumb
    //document.querySelectorAll('.breadcrumb-item .ajax-folder-link').forEach(link => {
    //    link.addEventListener('dblclick', function (e) {
    //        e.preventDefault();
    //        const id = this.dataset.id;
    //        openFolder(id || '');
    //    });
    //});
});

// إضافة CSS للتحديد
const style = document.createElement('style');
style.textContent = `
    .folder-card.selected {
        border: 2px solid #0d6efd !important;
        box-shadow: 0 0 0 3px rgba(13, 110, 253, 0.25) !important;
        transform: scale(1.02);
        transition: all 0.2s ease;
    }
    .folder-card {
        transition: all 0.2s ease;
    }
`;
document.head.appendChild(style);


(function () {
    'use strict';

    let clickTimer = null;
    let selectedItem = null;

    // دالة لإزالة التحديد عن الكل
    function clearSelection() {
        document.querySelectorAll('.item-card-wrapper .folder-card').forEach(el => {
            el.classList.remove('selected');
            el.style.outline = 'none';
            el.style.boxShadow = 'none';
        });
        selectedItem = null;
    }

    // دالة لتحديد عنصر
    function selectItem(wrapper) {
        clearSelection();
        const card = wrapper.querySelector('.folder-card');
        if (card) {
            card.classList.add('selected');
            card.style.outline = '2px solid #0d6efd';
            card.style.boxShadow = '0 0 0 4px rgba(13, 110, 253, 0.25)';
            selectedItem = wrapper;
        }
    }

    // دالة لفتح الفولدر مع تحديث الـ URL
    window.openFolder = function (id) {
        if (!id && id !== '') return;

        const container = document.getElementById('itemsContainer');
        if (container) {
            container.innerHTML = `
                    <div class="col-12 text-center py-5">
                        <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                        <p class="mt-2 text-muted">Loading folder contents...</p>
                    </div>
                `;
        }

        // تحديث الـ URL بدون ريفرش باستخدام pushState
        const url = id ? `?parentId=${id}` : window.location.pathname;
        if (history.pushState) {
            history.pushState({ parentId: id }, '', url);
        }

        // جلب المحتوى الجديد
        fetch(`/Home/GetFolderContent?parentId=${id}`)
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok');
                }
                return response.text();
            })
            .then(html => {
                const container = document.getElementById('itemsContainer');
                if (container) {
                    const tempDiv = document.createElement('div');
                    tempDiv.innerHTML = html;
                    const newContainer = tempDiv.querySelector('#itemsContainer');
                    if (newContainer) {
                        container.innerHTML = newContainer.innerHTML;
                    } else {
                        container.innerHTML = html;
                    }

                    if (typeof GLightbox !== 'undefined') {
                        GLightbox({ selector: '.glightbox' });
                    }

                    // إعادة تهيئة الـ click events
                    initializeClickEvents();
                }
            })
            .catch(error => {
                console.error('Error loading folder:', error);
                const container = document.getElementById('itemsContainer');
                if (container) {
                    container.innerHTML = `
                            <div class="col-12 text-center py-5 text-danger">
                                <i class="bi bi-exclamation-triangle" style="font-size:3rem;"></i>
                                <p class="mt-2">Error loading folder contents</p>
                                <button class="btn btn-primary btn-sm" onclick="window.location.reload()">
                                    <i class="bi bi-arrow-clockwise"></i> Retry
                                </button>
                            </div>
                        `;
                }
            });
    };

    // دالة لتهيئة أحداث النقر
    function initializeClickEvents() {
        // التعامل مع الفولدرات فقط
        document.querySelectorAll('.item-card-wrapper[data-type="folder"]').forEach(wrapper => {
            const card = wrapper.querySelector('.folder-card');
            if (card) {
                card.style.cursor = 'pointer';

                // إزالة الأحداث القديمة (لتجنب التكرار)
                card.removeEventListener('click', handleClick);
                card.removeEventListener('dblclick', handleDblClick);

                // إضافة الأحداث الجديدة
                card.addEventListener('click', handleClick);
                card.addEventListener('dblclick', handleDblClick);
            }
        });
    }

    // دالة معالجة النقر الفردي
    function handleClick(e) {
        e.stopPropagation();
        const wrapper = this.closest('.item-card-wrapper');
        if (!wrapper) return;

        if (clickTimer) {
            clearTimeout(clickTimer);
            clickTimer = null;
            if (selectedItem === wrapper) {
                const id = wrapper.dataset.id;
                if (id) {
                    openFolder(id);
                }
            }
            return;
        }

        clickTimer = setTimeout(() => {
            selectItem(wrapper);
            clickTimer = null;
        }, 300);
    }

    // دالة معالجة النقر المزدوج
    function handleDblClick(e) {
        e.stopPropagation();
        const wrapper = this.closest('.item-card-wrapper');
        if (!wrapper) return;

        if (clickTimer) {
            clearTimeout(clickTimer);
            clickTimer = null;
        }

        const id = wrapper.dataset.id;
        if (id) {
            clearSelection();
            openFolder(id);
        }
    }

    // التعامل مع أزرار Back/Forward
    window.addEventListener('popstate', function (event) {
        const state = event.state;
        if (state && state.parentId !== undefined) {
            const id = state.parentId;
            fetch(`/Home/GetFolderContent?parentId=${id}`)
                .then(response => response.text())
                .then(html => {
                    const container = document.getElementById('itemsContainer');
                    if (container) {
                        const tempDiv = document.createElement('div');
                        tempDiv.innerHTML = html;
                        const newContainer = tempDiv.querySelector('#itemsContainer');
                        if (newContainer) {
                            container.innerHTML = newContainer.innerHTML;
                        } else {
                            container.innerHTML = html;
                        }

                        if (typeof GLightbox !== 'undefined') {
                            GLightbox({ selector: '.glightbox' });
                        }
                        initializeClickEvents();
                    }
                })
                .catch(error => console.error('Error loading folder:', error));
        }
    });

    // تهيئة عند تحميل الصفحة
    document.addEventListener('DOMContentLoaded', function () {
        // قراءة الـ parentId من الـ URL
        const urlParams = new URLSearchParams(window.location.search);
        const parentId = urlParams.get('parentId');

        // تحديث الـ history state
        if (parentId) {
            history.replaceState({ parentId: parentId }, '', window.location.href);
        }

        // تهيئة الأحداث
        initializeClickEvents();

        // التعامل مع روابط الـ breadcrumb
        //document.querySelectorAll('.breadcrumb-item .ajax-folder-link').forEach(link => {
        //    link.addEventListener('click', function (e) {
        //        e.preventDefault();
        //    });

        //    link.addEventListener('dblclick', function (e) {
        //        e.preventDefault();
        //        const id = this.dataset.id;
                
        //            clearSelection();
        //            openFolder(id || '');
                
        //    });
        //});

        // منع النقر المزدوج من تحديد النص
        document.querySelectorAll('.folder-card').forEach(el => {
            el.addEventListener('mousedown', function (e) {
                if (e.detail > 1) {
                    e.preventDefault();
                }
            });
        });

        // دعم زر اليمين
        document.querySelectorAll('.item-card-wrapper[data-type="folder"]').forEach(wrapper => {
            wrapper.addEventListener('contextmenu', function (e) {
                e.preventDefault();
                e.stopPropagation();
                selectItem(wrapper);
                console.log('Right click on folder:', wrapper.dataset.id);
                // هنا يمكنك استدعاء القائمة الخاصة بك
            });
        });
    });

    // إضافة CSS للتحديد
    const style = document.createElement('style');
    style.textContent = `
            .folder-card {
                transition: all 0.2s ease;
                cursor: default;
            }
            .folder-card:hover {
                transform: scale(1.02);
                box-shadow: 0 4px 12px rgba(0,0,0,0.15) !important;
            }
            .folder-card.selected {
                outline: 2px solid #0d6efd !important;
                box-shadow: 0 0 0 4px rgba(13, 110, 253, 0.25) !important;
                transform: scale(1.02);
                background-color: #e3f2fd !important;
            }
            .item-card-wrapper {
                cursor: default;
            }
        `;
    document.head.appendChild(style);

    // دالة createFolder
    if (typeof window.createFolder !== 'function') {
        window.createFolder = function () {
            if (typeof showInputSwal === 'function') {
                showInputSwal({
                    title: "Create Folder",
                    imageUrl: "/gif/folder.gif",
                    action: "/Item/CreateFolder",
                    lableName: "Folder Name",
                    placeholder: "Enter folder name..."
                });
            } else {
                console.error('showInputSwal is not defined');
            }
        };
    }

})();