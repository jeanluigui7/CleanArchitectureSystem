window.Loader = (function () {
    var loader = document.getElementById('global-loader');

    function show() {
        if (loader) {
            loader.classList.remove('d-none');
        }
    }

    function hide() {
        if (loader) {
            loader.classList.add('d-none');
        }
    }

    return {
        show: show,
        hide: hide
    };
})();

$(function () {
    $(document).ajaxStart(function () {
        Loader.show();
    });

    $(document).ajaxStop(function () {
        Loader.hide();
    });

    $(document).on('submit', 'form', function () {
        var skip = $(this).data('loader');
        if (skip === false) {
            return true; 
        }
        Loader.show();
        return true; 
    });

    $(document).on('click', 'a[data-loader="true"]', function () {
        Loader.show();
    });
});
