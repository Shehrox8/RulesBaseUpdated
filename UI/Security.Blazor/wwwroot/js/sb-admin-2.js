$(function () {
    $('select').selectpicker();
});

function toggleeSidebar() {
    event.preventDefault();
    document.body.classList.toggle("sidebar-toggled");
    document.querySelector(".sidebar").classList.toggle("toggled");
    if (document.querySelector(".sidebar").classList.contains("toggled")) {
        document.querySelectorAll('.sidebar .collapse').forEach(function (el) {
            el.classList.remove('show');
        });
    };
}

// Close any open menu accordions when window is resized below 768px
window.addEventListener('resize', function () {
    if (window.innerWidth < 768) {
        document.querySelectorAll('.sidebar .collapse').forEach(function (el) {
            el.classList.remove('show');
        });
    }

    // Toggle the side navigation when window is resized below 480px
    if (window.innerWidth < 480 && !document.querySelector('.sidebar').classList.contains('toggled')) {
        document.body.classList.add('sidebar-toggled');
        document.querySelector('.sidebar').classList.add('toggled');
        document.querySelectorAll('.sidebar .collapse').forEach(function (el) {
            el.classList.remove('show');
        });
    }
});

// Prevent the content wrapper from scrolling when the fixed side navigation hovered over
document.querySelectorAll('body.fixed-nav .sidebar').forEach(function (el) {
    el.addEventListener('mousewheel', function (e) {
        if (window.innerWidth > 768) {
            var delta = e.wheelDelta || -e.detail;
            this.scrollTop += (delta < 0 ? 1 : -1) * 30;
            e.preventDefault();
        }
    });
});

// Scroll to top button appear
window.addEventListener('scroll', function () {
    var scrollDistance = window.pageYOffset || document.documentElement.scrollTop;
    if (scrollDistance > 100) {
        document.querySelector('.scroll-to-top').classList.add('show');
    } else {
        document.querySelector('.scroll-to-top').classList.remove('show');
    }
});

// Smooth scrolling using jQuery easing
document.querySelectorAll('a.scroll-to-top').forEach(function (el) {
    el.addEventListener('click', function (e) {
        e.preventDefault();
        var target = document.querySelector(this.getAttribute('href'));
        var targetOffset = target.getBoundingClientRect().top + window.pageYOffset;
        window.scrollTo({
            top: targetOffset,
            behavior: 'smooth'
        });
    });
});
