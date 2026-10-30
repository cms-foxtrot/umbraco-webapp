// Opens and closes the mobile menu in the site header.
(function () {
    var header = document.querySelector('.site-header');
    var toggle = header && header.querySelector('.nav-toggle');

    if (!toggle) {
        return;
    }

    function setOpen(open) {
        header.classList.toggle('is-open', open);
        toggle.setAttribute('aria-expanded', String(open));
    }

    toggle.addEventListener('click', function () {
        setOpen(toggle.getAttribute('aria-expanded') !== 'true');
    });

    // Close after choosing a link, so in-page links such as #destinations are not hidden behind the menu.
    header.querySelectorAll('.nav-menu a').forEach(function (link) {
        link.addEventListener('click', function () {
            setOpen(false);
        });
    });

    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape' && header.classList.contains('is-open')) {
            setOpen(false);
            toggle.focus();
        }
    });
})();
