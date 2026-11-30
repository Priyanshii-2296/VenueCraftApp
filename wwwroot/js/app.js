function revealOnScroll() {
    const reveals = document.querySelectorAll('.reveal');
    for (let i = 0; i < reveals.length; i++) {
        const windowHeight = window.innerHeight;
        const elementTop = reveals[i].getBoundingClientRect().top;
        const elementVisible = 100; 
        if (elementTop < windowHeight - elementVisible) {
            reveals[i].classList.add('active');
        }
    }
}
window.addEventListener('scroll', revealOnScroll);
document.addEventListener("DOMContentLoaded", () => { revealOnScroll(); });
// Light / dark theme (remembered in the browser)
(function () {
    var t; try { t = localStorage.getItem('vc_theme'); } catch (e) {}
    document.documentElement.setAttribute('data-theme', t || 'dark');
    document.addEventListener('DOMContentLoaded', function () {
        var b = document.createElement('button');
        b.id = 'themeBtn'; b.title = 'Toggle light/dark theme'; b.textContent = '🌓';
        b.onclick = function () {
            var n = document.documentElement.getAttribute('data-theme') == 'light' ? 'dark' : 'light';
            document.documentElement.setAttribute('data-theme', n);
            try { localStorage.setItem('vc_theme', n); } catch (e) {}
        };
        document.body.appendChild(b);
    });
})();
