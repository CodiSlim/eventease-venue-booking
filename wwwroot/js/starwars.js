// EventEase - wwwroot/js/starwars.js
// CLDV6211 Cloud Development A - Part 1
// Codi Le Grange Slimowitz
//
// Hidden easter egg. Trigger by typing "EVENTEASE" anywhere
// on the page, or pressing the Konami Code: ↑↑↓↓←→←→BA
// Click anywhere or press Escape to close.
//
// Wrapped in an IIFE so variables stay out of the global scope.

(function () {

    const KONAMI = ['ArrowUp','ArrowUp','ArrowDown','ArrowDown',
        'ArrowLeft','ArrowRight','ArrowLeft','ArrowRight','b','a'];
    const SECRET = 'EVENTEASE';

    let konamiIndex  = 0;
    let typedBuffer  = '';

    document.addEventListener('keydown', (e) => {

        // Konami Code detection
        if (e.key === KONAMI[konamiIndex]) {
            konamiIndex++;
            if (konamiIndex === KONAMI.length) { konamiIndex = 0; launchStarWars(); }
        } else {
            konamiIndex = 0;
        }

        // Secret word detection - skip if user is typing in a form field
        if (e.target.tagName === 'INPUT' || e.target.tagName === 'TEXTAREA') return;
        typedBuffer += e.key.toUpperCase();
        if (typedBuffer.length > SECRET.length)
            typedBuffer = typedBuffer.slice(-SECRET.length);
        if (typedBuffer === SECRET) { typedBuffer = ''; launchStarWars(); }
    });

    function launchStarWars() {
        if (document.getElementById('sw-overlay')) return; // already showing

        // Fullscreen black overlay
        const overlay = document.createElement('div');
        overlay.id = 'sw-overlay';
        overlay.style.cssText = `
            position:fixed;inset:0;z-index:99999;background:#000;
            overflow:hidden;cursor:pointer;
        `;

        // Canvas for the animated star background
        const canvas = document.createElement('canvas');
        canvas.style.cssText = 'position:absolute;inset:0;width:100%;height:100%;';
        overlay.appendChild(canvas);

        // Close hint
        const hint = document.createElement('div');
        hint.style.cssText = 'position:absolute;bottom:24px;right:24px;color:rgba(255,255,255,0.35);font-size:13px;font-family:DM Sans,sans-serif;';
        hint.textContent = 'Click or press Escape to close';
        overlay.appendChild(hint);

        // 3D perspective wrapper - rotateX on the child creates the crawl tilt
        const crawlWrap = document.createElement('div');
        crawlWrap.style.cssText = 'position:absolute;bottom:0;left:0;right:0;height:100%;perspective:400px;perspective-origin:50% 100%;overflow:hidden;';

        const crawl = document.createElement('div');
        crawl.style.cssText = `
            position:absolute;bottom:-100%;left:8%;right:8%;
            transform-origin:50% 100%;transform:rotateX(22deg);
            animation:sw-crawl 70s linear forwards;
            text-align:center;color:#FFE81F;
            font-family:'Playfair Display',Georgia,serif;line-height:1.9;
        `;
        crawl.innerHTML = `
            <div style="font-size:clamp(11px,2vw,18px);letter-spacing:0.18em;margin-bottom:3rem;color:#888;">
                A long time ago, in a venue far, far away...
            </div>
            <div style="font-size:clamp(30px,7vw,80px);font-weight:900;letter-spacing:0.35em;
                        margin-bottom:2rem;text-shadow:0 0 40px #FFE81F,0 0 80px #FFE81F;">
                EVENTEASE
            </div>
            <div style="font-size:clamp(13px,2.2vw,22px);letter-spacing:0.22em;margin-bottom:4rem;">
                EPISODE IV &mdash; A NEW BOOKING
            </div>
            <div style="font-size:clamp(10px,1.7vw,17px);max-width:580px;margin:0 auto;line-height:2.2;">
                <p>It is a period of venue conflict.</p>
                <p style="margin-top:1.5rem;">Rebel booking specialists, operating from a hidden dashboard,
                have won their first victory against the evil Empire of Double Bookings.</p>
                <p style="margin-top:1.5rem;">During the chaos, rebel agents managed to steal the secret plans
                to the Empire's ultimate weapon &mdash; the EXCEL SPREADSHEET &mdash; an armoured office tool
                with enough rows to destroy an entire event season.</p>
                <p style="margin-top:1.5rem;">Pursued by the Empire's sinister agents, Princess Amelia races
                home aboard her Rooftop Pavilion, custodian of the stolen booking records that can save
                her people and restore order to the galaxy...</p>
                <br><br><br>
                <p style="color:#666;font-size:0.85em;letter-spacing:0.1em;">&#11088; YOU FOUND THE EASTER EGG &#11088;</p>
                <p style="color:#555;font-size:0.8em;margin-top:0.5rem;">
                    Type EVENTEASE &nbsp;|&nbsp; &#8593;&#8593;&#8595;&#8595;&#8592;&#8594;&#8592;&#8594;BA
                </p>
            </div>
            <br><br><br><br><br><br><br><br>
        `;

        crawlWrap.appendChild(crawl);
        overlay.appendChild(crawlWrap);
        document.body.appendChild(overlay);

        // Animated starfield using Canvas 2D API
        canvas.width  = window.innerWidth;
        canvas.height = window.innerHeight;
        const ctx   = canvas.getContext('2d');
        const stars = Array.from({ length: 220 }, () => ({
            x: Math.random() * canvas.width,
            y: Math.random() * canvas.height,
            r: Math.random() * 1.6 + 0.2,
            a: Math.random(),
        }));

        // requestAnimationFrame keeps the star twinkle smooth at ~60fps
        function drawStars() {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            stars.forEach(s => {
                ctx.beginPath();
                ctx.arc(s.x, s.y, s.r, 0, Math.PI * 2);
                ctx.fillStyle = `rgba(255,255,255,${s.a})`;
                ctx.fill();
                s.a += (Math.random() - 0.5) * 0.025; // gentle twinkle
                s.a = Math.max(0.05, Math.min(1, s.a));
            });
            if (document.getElementById('sw-overlay')) requestAnimationFrame(drawStars);
        }
        drawStars();

        // Inject the CSS keyframe animation once
        if (!document.getElementById('sw-style')) {
            const style = document.createElement('style');
            style.id = 'sw-style';
            style.textContent = `@keyframes sw-crawl { 0%{bottom:-100%} 100%{bottom:220%} }`;
            document.head.appendChild(style);
        }

        // Close handlers - click or Escape
        function closeOverlay() { document.getElementById('sw-overlay')?.remove(); }
        overlay.addEventListener('click', closeOverlay);
        document.addEventListener('keydown', function esc(e) {
            if (e.key === 'Escape') { closeOverlay(); document.removeEventListener('keydown', esc); }
        });
    }

})();