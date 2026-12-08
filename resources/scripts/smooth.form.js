
var editorScriptUrl = document.currentScript && document.currentScript.getAttribute('data-editor-src');

$(document).ready(function () {

    $("input.focus, textarea.focus").on("focus", function () {

        if (this.value == this.defaultValue) {
            this.value = "";
        } else {
            this.select();
        }

    });

    $("input.focus, textarea.focus").on("blur", function () {

        if ($.trim(this.value) == "") {
            this.value = this.defaultValue || "";
        }

    });

    /* Date picker */
    if ($.fn.datepicker) {

        $(".date").datepicker({
            showOn: "both",
            buttonImage: "resources/images/ui/calendar.png",
            buttonImageOnly: true
        });

    }

    /* TinyMCE */
    if (document.querySelector('textarea.editor')) {
        var initializeEditor = function () {
            tinymce.init({
            selector: "textarea.editor",
            plugins: "link image code lists",
            toolbar: "undo redo | styleselect | bold italic | alignleft aligncenter alignright alignjustify | bullist numlist | link image | code",
            height: 300
            });
        };
        if (typeof tinymce !== 'undefined') {
            initializeEditor();
        } else if (editorScriptUrl) {
            var editorScript = document.createElement('script');
            editorScript.src = editorScriptUrl;
            editorScript.referrerPolicy = 'origin';
            editorScript.onload = initializeEditor;
            document.head.appendChild(editorScript);
        }
    }

    /* Button styling */
    if ($.fn.button) {
        $("input:submit, input:reset, button").button();
    }

});
