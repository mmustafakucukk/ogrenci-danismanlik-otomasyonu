// Silme gibi geri alınamaz işlemlerden önce onay ister: <form data-onay="...">
document.addEventListener('submit', function (e) {
  var mesaj = e.target.getAttribute('data-onay');
  if (mesaj && !confirm(mesaj)) {
    e.preventDefault();
  }
});

// Görüşme listesi filtre çipleri: <div data-gorusme-filtre> içindeki kartları duruma göre gösterir.
document.addEventListener('click', function (e) {
  var cip = e.target.closest('[data-filtre]');
  var kapsayici = cip && cip.closest('[data-gorusme-filtre]');
  if (!kapsayici) return;

  var filtre = cip.getAttribute('data-filtre');
  kapsayici.querySelectorAll('[data-filtre]').forEach(function (c) { c.classList.toggle('aktif', c === cip); });
  var gorunen = 0;
  kapsayici.querySelectorAll('.gorusme-bolum').forEach(function (bolum) {
    var bolumdeGorunen = 0;
    bolum.querySelectorAll('[data-durum]').forEach(function (kart) {
      var goster = filtre === 'tumu' || kart.getAttribute('data-durum') === filtre;
      kart.hidden = !goster;
      if (goster) bolumdeGorunen++;
    });
    bolum.hidden = bolumdeGorunen === 0;
    gorunen += bolumdeGorunen;
  });
  var bos = kapsayici.querySelector('.filtre-bos');
  if (bos) bos.hidden = gorunen > 0;
});

// Adres #dersler gibi bir sekme içeriyorsa o sekmeyi aç.
document.addEventListener('DOMContentLoaded', function () {
  if (!location.hash) return;
  var dugme = document.querySelector('[data-bs-toggle="tab"][data-bs-target="' + location.hash + '"]');
  if (dugme) bootstrap.Tab.getOrCreateInstance(dugme).show();
});
