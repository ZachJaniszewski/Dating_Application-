$(document).ready(function () {
    $('.menu_trigger').click(function (e) {
        e.preventDefault();
        $(this).siblings('.menu_dropdown').toggle();
    });

    $(document).click(function (e) {
        if (!$(e.target).closest('.menu').length) {
            $('.menu_dropdown').hide();
        }
    });
});