var images = Array.from(document.querySelectorAll('.thumbnail-image')).map(function (image) {
    return image.getAttribute('src');
});
var currentImageIndex = 0;

function openLightbox(imageUrl) {
    var lightbox = document.getElementById("lightbox");
    var lightboxImage = document.getElementById("lightbox-image");

    lightboxImage.src = imageUrl;
    lightbox.style.display = "flex";
    currentImageIndex = images.indexOf(imageUrl);
}

function closeLightbox() {
    var lightbox = document.getElementById("lightbox");
    lightbox.style.display = "none";
}

function changeImage(direction) {
    currentImageIndex = (currentImageIndex + direction + images.length) % images.length;
    var lightboxImage = document.getElementById("lightbox-image");
    lightboxImage.src = images[currentImageIndex];
}