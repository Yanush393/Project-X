document.addEventListener('DOMContentLoaded', function () {
    const toggle = document.getElementById('navToggle');
    const links = document.querySelector('.nav-links');
    if (toggle && links) {
        toggle.addEventListener('click', function () {
            links.classList.toggle('open');
        });
    }

    document.querySelectorAll('.tabs .tab').forEach(function (tab) {
        tab.addEventListener('click', function () {
            var group = this.closest('.tabs');
            var target = this.dataset.tab;
            group.querySelectorAll('.tab').forEach(function (t) { t.classList.remove('active'); });
            this.classList.add('active');
            var containers = document.querySelectorAll('.tab-content');
            containers.forEach(function (c) {
                c.style.display = c.dataset.tab === target ? 'block' : 'none';
            });
        });
    });
});
