// Preview - Image Upload and iframe Loading

// Upload drag and drop
const uploadArea = document.getElementById("uploadArea");
const uploadToggle = document.getElementById("uploadToggle");
const imagePreviewContainer = document.getElementById("imagePreviewContainer");
const uploadedImagePreview = document.getElementById("uploadedImagePreview");
const uploadedFileName = document.getElementById("uploadedFileName");
const removeImageBtn = document.getElementById("removeImageBtn");

const handleImageFile = (file) => {
  const reader = new FileReader();
  reader.onload = function (event) {
    const imageData = event.target.result;

    document.body.style.background = `url(${imageData}) no-repeat center/cover fixed`;
    document.body.style.backgroundSize = "cover";
    document.body.style.minHeight = "100vh";

    uploadedImagePreview.src = imageData;
    uploadedFileName.textContent = file.name;
    imagePreviewContainer.style.display = "block";
    uploadArea.style.display = "none";

    clearIframeState();

    document.getElementById("hero-light").style.display = "none";
    document.getElementById("hero-dark").style.display = "none";
    document.getElementById("background-blur-light").style.display = "none";
    document.getElementById("background-blur-dark").style.display = "none";
    document.querySelector("header").style.display = "none";
    document.getElementById("hero-heading").style.visibility = "hidden";
    document.querySelector("section.py-20 p").style.visibility = "hidden";
    document.querySelector(".flex.justify-center.gap-4.mb-6").style.visibility = "hidden";
  };
  reader.readAsDataURL(file);
};

uploadArea.addEventListener("click", (e) => {
  e.preventDefault();
  uploadToggle.click();
});

uploadToggle.addEventListener("change", (e) => {
  const file = e.target.files[0];
  if (file) {
    handleImageFile(file);
    uploadToggle.value = '';
  }
});

uploadArea.addEventListener("dragover", (e) => {
  e.preventDefault();
  uploadArea.style.background = "#eff6ff";
  uploadArea.style.borderColor = "#3b82f6";
});

uploadArea.addEventListener("dragleave", () => {
  uploadArea.style.background = "#f8fafc";
  uploadArea.style.borderColor = "#cbd5e1";
});

uploadArea.addEventListener("drop", (e) => {
  e.preventDefault();
  uploadArea.style.background = "#f8fafc";
  uploadArea.style.borderColor = "#cbd5e1";

  const file = e.dataTransfer.files[0];
  if (file && (file.type === "image/png" || file.type === "image/jpeg")) {
    handleImageFile(file);
  } else if (file) {
    alert("Please upload a PNG or JPG file.");
  }
});

removeImageBtn.addEventListener("click", (e) => {
  e.preventDefault();
  e.stopPropagation();

  const iframe = document.getElementById("dynamicIframe");
  const errorOverlay = document.getElementById("iframeErrorOverlay");
  const iframeActive = iframe.style.display !== "none" || errorOverlay.style.display !== "none";

  clearImageState();

  if (!iframeActive) {
    const currentBgColor = document.getElementById("bgColor").value;
    const bgHsl = hexToHsl(currentBgColor);
    document.body.style.background = `hsl(${bgHsl})`;
    document.body.style.minHeight = "100vh";
    restoreDefaultState();
  }
});

// iframe URL handler
const loadIframeBtn = document.getElementById("loadIframeBtn");
loadIframeBtn.addEventListener("click", () => {
  const iframeUrl = document.getElementById("iframeUrlInput").value.trim();
  const iframe = document.getElementById("dynamicIframe");
  const errorOverlay = document.getElementById("iframeErrorOverlay");

  if (!iframeUrl) {
    alert("Please enter a valid URL");
    return;
  }

  if (!iframeUrl.startsWith("http://") && !iframeUrl.startsWith("https://")) {
    alert("Please enter a valid URL starting with http:// or https://");
    return;
  }

  const currentBgColor = document.getElementById("bgColor").value;
  const bgHsl = hexToHsl(currentBgColor);
  document.body.style.background = `hsl(${bgHsl})`;
  document.body.style.minHeight = "100vh";

  errorOverlay.style.display = "none";
  clearImageState();

  iframe.src = iframeUrl;
  iframe.style.display = "block";
  iframe.style.zIndex = "-1";

  iframe.onload = () => {
    errorOverlay.style.display = "none";
    iframe.style.display = "block";
  };

  iframe.onerror = () => {
    iframe.style.display = "none";
    errorOverlay.style.display = "flex";
  };

  document.getElementById("hero-light").style.display = "none";
  document.getElementById("hero-dark").style.display = "none";
  document.getElementById("background-blur-light").style.display = "none";
  document.getElementById("background-blur-dark").style.display = "none";
  document.querySelector("header").style.display = "none";
  document.getElementById("hero-heading").style.visibility = "hidden";
  document.querySelector("section.py-20 p").style.visibility = "hidden";
  document.querySelector(".flex.justify-center.gap-4.mb-6").style.visibility = "hidden";
});
