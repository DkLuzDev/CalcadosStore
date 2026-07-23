// Small progressive-enhancement helpers. Kept dependency-free on purpose so the
// front-end doesn't need a build step (webpack/vite) for a catalog of this size.

document.addEventListener('DOMContentLoaded', function () {
    // Auto-dismiss alerts after a few seconds.
    document.querySelectorAll('.alert').forEach(function (alertEl) {
        setTimeout(function () {
            var alert = bootstrap.Alert.getOrCreateInstance(alertEl);
            alert.close();
        }, 5000);
    });
});
