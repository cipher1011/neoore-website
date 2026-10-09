// ============================================================
// NEOORE — NAVIGATION
// Mobile hamburger toggle + sticky header shadow + overlay
// ============================================================

(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        const toggle = document.getElementById('navToggle');
        const nav = document.getElementById('neooreNav');
        const header = document.getElementById('neooreHeader');

        if (!toggle || !nav) return;

        // Create dim overlay for mobile nav
        const overlay = document.createElement('div');
        overlay.className = 'neoore-nav-overlay';
        document.body.appendChild(overlay);

        function openNav() {
            nav.classList.add('open');
            toggle.classList.add('open');
            overlay.classList.add('open');
            toggle.setAttribute('aria-expanded', 'true');
            document.body.style.overflow = 'hidden';
        }

        function closeNav() {
            nav.classList.remove('open');
            toggle.classList.remove('open');
            overlay.classList.remove('open');
            toggle.setAttribute('aria-expanded', 'false');
            document.body.style.overflow = '';
        }

        toggle.addEventListener('click', function () {
            if (nav.classList.contains('open')) {
                closeNav();
            } else {
                openNav();
            }
        });

        overlay.addEventListener('click', closeNav);

        // Close nav when a link is clicked (mobile)
        nav.querySelectorAll('a').forEach(function (link) {
            link.addEventListener('click', function () {
                if (window.innerWidth <= 991) closeNav();
            });
        });

        // Close on Escape key
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape') closeNav();
        });

        // Sticky header shadow on scroll
        if (header) {
            window.addEventListener('scroll', function () {
                if (window.scrollY > 10) {
                    header.classList.add('scrolled');
                } else {
                    header.classList.remove('scrolled');
                }
            }, { passive: true });
        }
    });
})();