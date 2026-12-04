/* KRAMA HOP docs: tiny helper, no libraries.
   A screenshot that is not taken yet (missing file) is shown as a dashed "Your result will look similar" box
   with its alt text and file name, instead of a broken image icon. Works in print / PDF too. */
(function () {
  function swap(img) {
    if (img.dataset.swapped) return;
    img.dataset.swapped = "1";
    var box = document.createElement("div");
    box.className = "ph";
    box.textContent = img.getAttribute("alt") || "Screenshot";
    var file = document.createElement("div");
    var code = document.createElement("code");
    code.textContent = img.getAttribute("src");
    file.appendChild(code);
    box.appendChild(file);
    img.replaceWith(box);
  }
  function check(img) {
    if (img.loading === "lazy") img.loading = "eager"; // lazy images never load in a PDF
    if (img.complete && img.naturalWidth === 0) swap(img);
    else img.addEventListener("error", function () { swap(img); });
  }
  function run() { Array.prototype.forEach.call(document.querySelectorAll("main img"), check); }
  if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", run);
  else run();
})();
