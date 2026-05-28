$(document).ready(function () {
    $('#sidebarCollapse').on('click', function () {
        $('#sidebar').toggleClass('active');
    });
});

// Auto-dismiss alerts
setTimeout(function () {
    $('.alert-dismissible').fadeOut('slow');
}, 5000);
