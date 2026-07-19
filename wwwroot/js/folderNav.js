$(document).on('click', '.ajax-folder-link', function (e) {
    e.preventDefault();
    var id = $(this).data('id');
    var parentId = (id === '' || id === undefined) ? null : id;
    loadFolder(parentId, true);
});

function loadFolder(parentId, pushState) {
    $.ajax({
        url: '/Home/GetFolderContent',
        type: 'GET',
        data: { parentId: parentId },
        success: function (html) {
            $('#folderContentContainer').html(html);
            if (pushState) {
                var url = parentId ? ('/Home/Index?parentId=' + parentId) : '/Home/Index';
                history.pushState({ parentId: parentId }, '', url);
            }
        },
        error: function () {
            Swal.fire('Error', 'Could not load folder', 'error');
        }
    });
}

window.addEventListener('popstate', function (e) {
    var parentId = e.state ? e.state.parentId : null;
    loadFolder(parentId, false);
});