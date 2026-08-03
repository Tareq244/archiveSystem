function updateTime() {
    const now = new Date();

    document.getElementById("liveTime").textContent =
        now.toLocaleDateString() + " " + now.toLocaleTimeString();
}
updateTime();
setInterval(updateTime, 1000);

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

const lightbox = GLightbox({
    selector: '.glightbox',
    closeOnOutsideClick: true,
    touchNavigation: true,
    loop: true
});