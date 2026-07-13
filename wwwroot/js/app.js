(() => {
    let revealObserver;
    const observed = new WeakSet();

    const getRevealObserver = () => {
        if (revealObserver || !('IntersectionObserver' in window)) {
            return revealObserver;
        }

        revealObserver = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('is-visible');
                    revealObserver.unobserve(entry.target);
                }
            });
        }, { threshold: 0.12 });

        return revealObserver;
    };

    const updateScrollState = () => {
        const nav = document.querySelector('[data-nav-shell]');
        const scrollTop = document.querySelector('[data-scroll-top]');
        const isScrolled = window.scrollY > 18;

        nav?.classList.toggle('scrolled', isScrolled);
        scrollTop?.classList.toggle('visible', window.scrollY > 500);
    };

    const initializeDynamicElements = () => {
        const year = document.querySelector('[data-current-year]');
        if (year && !year.dataset.loaded) {
            year.textContent = new Date().getFullYear().toString();
            year.dataset.loaded = "true";
        }

        const observer = getRevealObserver();
        const revealItems = document.querySelectorAll('.reveal-on-scroll');

        revealItems.forEach((item) => {
            if (observed.has(item)) {
                return;
            }

            observed.add(item);

            if (observer) {
                observer.observe(item);
            } else {
                item.classList.add('is-visible');
            }
        });

        updateScrollState();
    };

    window.portfolioApp = {
        initialize: initializeDynamicElements
    };

    window.addEventListener('scroll', updateScrollState, { passive: true });

    document.addEventListener('click', (event) => {
        const target = event.target;

        if (target instanceof Element && target.closest('[data-scroll-top]')) {
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    });

    document.addEventListener('DOMContentLoaded', initializeDynamicElements);
    window.addEventListener('load', initializeDynamicElements);

    setTimeout(initializeDynamicElements, 500);
    setTimeout(initializeDynamicElements, 1500);
})();
