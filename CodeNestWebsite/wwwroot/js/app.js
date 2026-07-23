// ============================================
//  CodeNest – app.js
//  Utility functions called from Blazor (JS Interop)
// ============================================

// Smooth scroll to a section by ID
window.scrollToSection = function (id) {
    const el = document.getElementById(id);
    if (el) {
        el.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
};

// Save / load theme preference
window.saveTheme = function (isDark) {
    localStorage.setItem('cn_theme', isDark ? 'dark' : 'light');
    document.body.classList.remove('theme-light', 'theme-dark');
    document.body.classList.add(isDark ? 'theme-dark' : 'theme-light');
};

window.loadTheme = function () {
    const theme = localStorage.getItem('cn_theme') || 'light';
    document.body.classList.remove('theme-light', 'theme-dark');
    document.body.classList.add('theme-' + theme);
    return theme;
};

// Save / load language preference
window.saveLanguage = function (lang) {
    localStorage.setItem('cn_lang', lang);
};

window.loadLanguage = function () {
    return localStorage.getItem('cn_lang') || 'ar';
};

// Register scroll handler for scroll-to-top button
window.registerScrollHandler = function (dotNetRef) {
    const handler = () => {
        const visible = window.scrollY > 300;
        dotNetRef.invokeMethodAsync('SetVisible', visible);
    };
    window.addEventListener('scroll', handler, { passive: true });
    handler(); // initial call
};

// Intersection Observer for fade-in-on-scroll
(function () {
    const observer = new IntersectionObserver(
        (entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('in-view');
                    observer.unobserve(entry.target);
                }
            });
        },
        { threshold: 0.12 }
    );

    // Observe elements after Blazor renders
    const observeRevealElements = () => {
        document.querySelectorAll('.reveal:not(.in-view)').forEach(el => {
            observer.observe(el);
        });
    };

    // Run on DOM changes (Blazor re-renders)
    const mutationObs = new MutationObserver(() => observeRevealElements());
    mutationObs.observe(document.body, { childList: true, subtree: true });

    window.addEventListener('DOMContentLoaded', observeRevealElements);
    observeRevealElements();
})();

// Apply persisted preferences on first load
(function () {
    const theme = localStorage.getItem('cn_theme') || 'light';
    document.body.classList.add('theme-' + theme);
})();

// Track active section for navbar highlighting
window.registerActiveSection = function (dotNetRef) {
    const sections = ['home', 'about', 'experience', 'videos', 'testimonials', 'contact'];
    
    const handler = () => {
        let current = 'home';
        for (const id of sections) {
            const el = document.getElementById(id);
            if (el) {
                const rect = el.getBoundingClientRect();
                if (rect.top <= 150) {
                    current = id;
                }
            }
        }
        dotNetRef.invokeMethodAsync('SetActiveSection', current);
    };
    
    window.addEventListener('scroll', handler, { passive: true });
    handler();
};

// Pause all videos except the specified one (used by VideosAndCourses)
window.pauseOtherVideos = function (exceptId) {
    const videos = document.querySelectorAll('video');
    videos.forEach(function (video) {
        if (video.dataset.id !== exceptId && !video.paused) {
            video.pause();
        }
    });
};

// Mark a video as completed in localStorage
window.markVideoCompleted = function (courseId, videoId) {
    const key = 'cn_progress_' + courseId;
    const stored = localStorage.getItem(key);
    let progress = stored ? JSON.parse(stored) : { watched: [], lastWatched: null };
    
    if (!progress.watched.includes(videoId)) {
        progress.watched.push(videoId);
    }
    progress.lastWatched = videoId;
    
    localStorage.setItem(key, JSON.stringify(progress));
    return progress;
};

// Get course progress from localStorage
window.getCourseProgress = function (courseId) {
    const key = 'cn_progress_' + courseId;
    const stored = localStorage.getItem(key);
    return stored ? JSON.parse(stored) : { watched: [], lastWatched: null };
};

// Save / load testimonials
window.saveTestimonials = function (json) {
    localStorage.setItem('cn_testimonials', json);
};

window.getTestimonials = function () {
    return localStorage.getItem('cn_testimonials') || '';
};

// ── Register modal handler ────────────────────────────────────────
// Manages the registration modal: escape key close, body scroll lock.
window.pcModal = {
    _escHandler: null,

    open: function () {
        document.body.style.overflow = 'hidden';

        if (this._escHandler) document.removeEventListener('keydown', this._escHandler);
        this._escHandler = function (e) {
            if (e.key === 'Escape') {
                var closeBtn = document.querySelector('.pc-modal-close');
                if (closeBtn) closeBtn.click();
            }
        };
        document.addEventListener('keydown', this._escHandler);
    },

    close: function () {
        document.body.style.overflow = '';
        if (this._escHandler) {
            document.removeEventListener('keydown', this._escHandler);
            this._escHandler = null;
        }
    }
};
