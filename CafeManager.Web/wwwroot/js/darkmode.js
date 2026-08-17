$(function () {
    const themeKey = 'cafemanager-theme';
    const $html = $('html');
    const $icon = $('#darkModeIcon');
    const $btn = $('#darkModeToggle');

    // Load saved theme
    const savedTheme = localStorage.getItem(themeKey) || 'light';
    setTheme(savedTheme);

    // Toggle button
    $btn.on('click', function () {
        const currentTheme = $html.attr('data-bs-theme');
        const newTheme = currentTheme === 'light' ? 'dark' : 'light';
        setTheme(newTheme);
        localStorage.setItem(themeKey, newTheme);
        
        // Trigger resize to fix charts if they exist
        setTimeout(() => window.dispatchEvent(new Event('resize')), 100);
    });

    function setTheme(theme) {
        $html.attr('data-bs-theme', theme);
        if (theme === 'dark') {
            $icon.removeClass('bi-moon-stars').addClass('bi-sun');
        } else {
            $icon.removeClass('bi-sun').addClass('bi-moon-stars');
        }
    }
});
