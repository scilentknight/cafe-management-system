$(function () {
    // Toggle submenu
    $('[data-toggle="submenu"]').on('click', function (e) {
        e.preventDefault();
        var $item = $(this).parent();
        var $submenu = $(this).next('.sidebar-submenu');

        // Close other open menus
        $('.sidebar-item.open').not($item).removeClass('open').find('.sidebar-submenu').slideUp(200);

        // Toggle current
        if ($item.hasClass('open')) {
            $submenu.slideUp(200, function () {
                $item.removeClass('open');
            });
        } else {
            $item.addClass('open');
            $submenu.slideDown(200);
        }
    });

    // Toggle sidebar
    $('#sidebarToggle').on('click', function (e) {
        e.preventDefault();
        
        if (window.innerWidth >= 992) {
            // Desktop: toggle collapsed class
            $('body').toggleClass('sidebar-collapsed');
        } else {
            // Mobile: toggle open class
            $('body').toggleClass('sidebar-open');
        }
    });

    // Close sidebar on overlay click (mobile)
    $('#sidebarOverlay').on('click', function () {
        $('body').removeClass('sidebar-open');
    });

    // Handle submenu hover state for collapsed sidebar (desktop)
    $('.sidebar-item.has-children').hover(
        function () {
            if ($('body').hasClass('sidebar-collapsed') && window.innerWidth >= 992) {
                $(this).find('.sidebar-submenu').css('display', 'block');
            }
        },
        function () {
            if ($('body').hasClass('sidebar-collapsed') && window.innerWidth >= 992) {
                $(this).find('.sidebar-submenu').css('display', 'none');
            }
        }
    );
});
