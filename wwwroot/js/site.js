// EventEase - wwwroot/js/site.js
// CLDV6211 Cloud Development A - Part 1
// Codi Le Grange Slimowitz
//
// Client-side interactivity - all vanilla JS, no extra frameworks.

// Add shadow to navbar when user scrolls down
window.addEventListener('scroll', () => {
    document.getElementById('navbar')
        ?.classList.toggle('scrolled', window.scrollY > 10);
});

document.addEventListener('DOMContentLoaded', () => {

    // Auto-dismiss toast after 4.5 seconds with a slide-out animation
    const toast = document.getElementById('ee-toast');
    if (toast) {
        setTimeout(() => {
            toast.style.animation = 'toast-in 0.3s ease reverse forwards';
            setTimeout(() => toast.remove(), 300);
        }, 4500);
    }

    // Count-up animation for dashboard stat numbers
    document.querySelectorAll('.stat-number').forEach(el => {
        const target = parseInt(el.textContent, 10);
        if (isNaN(target) || target === 0) return;
        el.textContent = '0';
        let current = 0;
        const steps     = Math.min(target, 60);
        const increment = Math.ceil(target / steps);
        const stepTime  = Math.floor(1200 / steps);
        const timer = setInterval(() => {
            current = Math.min(current + increment, target);
            el.textContent = current;
            if (current >= target) clearInterval(timer);
        }, stepTime);
    });

    // Fade cards in as they enter the viewport on scroll
    if ('IntersectionObserver' in window) {
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.style.opacity   = '1';
                    entry.target.style.transform = 'translateY(0)';
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.08 });

        document.querySelectorAll('.card, .ee-table-wrap, .form-card, .stat-card, .detail-meta-card')
            .forEach(el => {
                el.style.opacity    = '0';
                el.style.transform  = 'translateY(20px)';
                el.style.transition = 'opacity 0.45s ease, transform 0.45s ease';
                observer.observe(el);
            });
    }

    // Highlight the correct nav link based on the current URL
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll('.nav-link').forEach(link => {
        const href = link.getAttribute('href')?.toLowerCase();
        if (!href) return;
        link.classList.remove('active');
        if (href === '/' && currentPath === '/') link.classList.add('active');
        else if (href !== '/' && currentPath.startsWith(href)) link.classList.add('active');
    });

    // Live image URL preview on Create/Edit forms
    // Debounced 600ms so it doesn't fire on every keystroke
    document.querySelectorAll('input[name="ImageUrl"]').forEach(input => {
        const wrap = document.createElement('div');
        wrap.className = 'img-preview-box';
        const img = document.createElement('img');
        img.alt = 'Image preview';
        wrap.appendChild(img);
        input.parentNode.appendChild(wrap);

        function updatePreview() {
            const url = input.value.trim();
            if (url) {
                img.src     = url;
                img.onload  = () => { wrap.style.display = 'block'; };
                img.onerror = () => { wrap.style.display = 'none'; };
            } else {
                wrap.style.display = 'none';
            }
        }

        if (input.value) updatePreview(); // show preview on Edit forms
        let timer;
        input.addEventListener('input', () => {
            clearTimeout(timer);
            timer = setTimeout(updatePreview, 600);
        });
    });

    // Click a table row to navigate to its Details page
    document.querySelectorAll('.ee-table tbody tr').forEach(row => {
        row.addEventListener('click', (e) => {
            if (e.target.closest('.btn') || e.target.closest('a')) return;
            const link = row.querySelector('a[href*="Details"]');
            if (link) window.location.href = link.href;
        });
    });

    // Press Escape in search to clear and resubmit
    document.querySelectorAll('.search-input').forEach(input => {
        input.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') { input.value = ''; input.form?.submit(); }
        });
    });

    // Prevent past dates on datetime-local inputs (Create forms only)
    document.querySelectorAll('input[type="datetime-local"]').forEach(input => {
        if (!input.value) {
            const now = new Date();
            now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
            input.min = now.toISOString().slice(0, 16);
        }
    });

    // Live character counter for textarea fields
    document.querySelectorAll('textarea.form-control').forEach(ta => {
        const max     = parseInt(ta.getAttribute('maxlength') || '500');
        const counter = document.createElement('div');
        counter.style.cssText = 'font-size:11px;color:var(--text-3);text-align:right;margin-top:0.25rem;';
        counter.textContent   = `0 / ${max}`;
        ta.parentNode.appendChild(counter);
        ta.addEventListener('input', () => {
            const len = ta.value.length;
            counter.textContent = `${len} / ${max}`;
            counter.style.color = len > max * 0.9 ? 'var(--red)' : 'var(--text-3)';
        });
        if (ta.value) ta.dispatchEvent(new Event('input'));
    });

    // Disable submit button and show spinner on form submit to prevent double-clicks
    document.querySelectorAll('form').forEach(form => {
        form.addEventListener('submit', () => {
            const btn = form.querySelector('button[type="submit"]');
            if (btn && !btn.disabled) {
                btn.disabled = true;
                const icon = btn.querySelector('i');
                if (icon) icon.className = 'fa-solid fa-spinner fa-spin';
            }
        });
    });

});