//rightclick Global
let copiedItem = null;
let currentItem = null;
let hasClipboardText = false;
$.contextMenu({

    selector: '.context-menu-one',
    items: {
        refresh: {
            name: "🔄 Refresh",
            callback: function () { location.reload(); }
        },
        separator1: "---------",
        newFolder: {
            name: "📁 New Folder",
            callback: function () { createFolder(); }
        },
        upload: {
            name: "📤 Upload File",
            callback: function () { createFile(); }
        },
        separator2: "---------",



        copy: {
            name: "📋 Copy",
            callback: async function () {
                const text = window.getSelection().toString();

                if (!text) return;

                await navigator.clipboard.writeText(text);
                hasClipboardText = true;
            }
        },

        paste: {
            name: "📄 Paste",
            disabled: function () {
                return !hasClipboardText;
            },
            callback: async function () {
                const text = await navigator.clipboard.readText();
                $("#searchInput").val(text);
            }
        },
        separator3: "---------",
        view: {
            name: "🏃‍♂️ Go To",
            items: {
                memberArea: {
                    name: "∋ Member Area",
                    callback: function () {
                        window.open("https://members.gs1jo.org.jo/login.aspx?ReturnUrl=%2f");
                    }
                },
                management: {
                    name: "🧑‍💼 Management",
                    callback: function () {
                        window.open("https://170.20.1.17/Login?ReturnUrl=%2F");
                    }
                },
                Helper: {
                    name: "💁 Helper Files",
                    callback: function () {
                        window.open("https://170.20.1.17:1985/");
                    }
                },
                Website: {
                    name: "🕸️ Website",
                    callback: function () {
                        window.open("https://gs1jo.org.jo/");
                    }
                }
            }
        }
    }
});


