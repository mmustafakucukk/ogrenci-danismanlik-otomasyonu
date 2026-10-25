// Silme gibi geri alınamaz işlemlerden önce onay ister: <form data-onay="...">
document.addEventListener('submit', function (e) {
  var mesaj = e.target.getAttribute('data-onay');
  if (mesaj && !confirm(mesaj)) {
    e.preventDefault();
  }
});

// Adres #dersler gibi bir sekme içeriyorsa o sekmeyi aç.
document.addEventListener('DOMContentLoaded', function () {
  if (!location.hash) return;
  var dugme = document.querySelector('[data-bs-toggle="tab"][data-bs-target="' + location.hash + '"]');
  if (dugme) bootstrap.Tab.getOrCreateInstance(dugme).show();
});
