// Theme Toggle and Color Pickers

// Theme toggle
function toggleTheme() {
  const sw = document.getElementById("theme-toggle");
  const on = sw.getAttribute("data-checked") === "true";
  sw.setAttribute("data-checked", (!on).toString());

  const isDark = !on;

  document.documentElement.classList.toggle("dark", isDark);
  if (isDark) {
    document.body.style.background = "#111827";
    document.body.style.color = "#f9fafb";
  } else {
    document.body.style.background = "#ffffff";
    document.body.style.color = "#000000";
  }

  document.getElementById("theme-label").textContent = isDark ? "Dark Mode" : "Light Mode";
  document.getElementById("sun-icon").style.display = isDark ? "none" : "block";
  document.getElementById("moon-icon").style.display = isDark ? "block" : "none";
  document.getElementById("logo-light").style.display = isDark ? "none" : "block";
  document.getElementById("logo-dark").style.display = isDark ? "block" : "none";

  const favicon = document.getElementById("favicon");
  favicon.href = isDark
    ? "assets/images/favicon/Velaro_Logo_Icon White.svg"
    : "assets/images/favicon/Velaro_Logo_Icon Full color.svg";

  document.getElementById("hero-light").style.display = isDark ? "none" : "block";
  document.getElementById("hero-dark").style.display = isDark ? "block" : "none";
  document.getElementById("background-blur-light").style.display = isDark ? "none" : "block";
  document.getElementById("background-blur-dark").style.display = isDark ? "block" : "none";

  const howItWorksSection = document.getElementById("how-it-works-section");
  howItWorksSection.style.background = isDark ? "#1f2937" : "#ffffff";
  document.documentElement.style.setProperty(
    "--background",
    isDark ? "220 15% 10%" : "210 100% 95%"
  );
  document.documentElement.style.setProperty(
    "--foreground",
    isDark ? "0 0% 95%" : "0 0% 3.9%"
  );
}

// Initialize theme based on system preference
if (window.matchMedia("(prefers-color-scheme: dark)").matches) {
  toggleTheme();
}

// Color pickers
const textBox = document.getElementById("textColorBox");
const textInput = document.getElementById("textColor");
const bgBox = document.getElementById("bgColorBox");
const bgInput = document.getElementById("bgColor");

textBox.addEventListener("click", () => textInput.click());

textInput.addEventListener("input", (e) => {
  const value = e.target.value;
  document.getElementById("textColorValue").textContent = value;
  document.getElementById("textColorPreview").style.background = value;
  const hsl = hexToHsl(value);
  document.documentElement.style.setProperty('--foreground', hsl);
  document.body.style.color = `hsl(${hsl})`;

  const currentBgColor = document.getElementById("bgColor").value;
  const bgHsl = hexToHsl(currentBgColor);
  document.body.style.background = `hsl(${bgHsl})`;
  document.body.style.minHeight = "100vh";

  clearImageState();
  clearIframeState();
  restoreDefaultState();
});

bgBox.addEventListener("click", () => bgInput.click());

bgInput.addEventListener("input", (e) => {
  const value = e.target.value;
  document.getElementById("bgColorValue").textContent = value;
  document.getElementById("bgColorPreview").style.background = value;
  const hsl = hexToHsl(value);
  document.documentElement.style.setProperty('--background', hsl);

  clearImageState();
  clearIframeState();
  restoreDefaultState();

  document.body.style.background = `hsl(${hsl})`;
  document.body.style.minHeight = "100vh";
});

// Hex to HSL converter
function hexToHsl(hex) {
  hex = hex.replace('#', '');
  let r = parseInt(hex.substring(0, 2), 16) / 255;
  let g = parseInt(hex.substring(2, 4), 16) / 255;
  let b = parseInt(hex.substring(4, 6), 16) / 255;

  const max = Math.max(r, g, b), min = Math.min(r, g, b);
  let h, s, l = (max + min) / 2;

  if (max === min) {
    h = s = 0;
  } else {
    const d = max - min;
    s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
    switch (max) {
      case r: h = (g - b) / d + (g < b ? 6 : 0); break;
      case g: h = (b - r) / d + 2; break;
      case b: h = (r - g) / d + 4; break;
    }
    h /= 6;
  }

  h = Math.round(h * 360);
  s = Math.round(s * 100);
  l = Math.round(l * 100);

  return `${h} ${s}% ${l}%`;
}

// Reset theme to default
function resetThemeToDefault() {
  const defaultText = "#000000";
  const defaultBg = "#e6f3ff";

  document.getElementById("textColorPreview").style.background = defaultText;
  document.getElementById("textColorValue").textContent = defaultText;
  document.getElementById("bgColorPreview").style.background = defaultBg;
  document.getElementById("bgColorValue").textContent = defaultBg;
  document.getElementById("textColor").value = defaultText;
  document.getElementById("bgColor").value = defaultBg;

  document.body.style.color = defaultText;
  document.body.style.background = defaultBg;
  document.body.style.minHeight = "100vh";

  document.documentElement.style.setProperty('--foreground', hexToHsl(defaultText));
  document.documentElement.style.setProperty('--background', hexToHsl(defaultBg));

  clearImageState();
  clearIframeState();
  restoreDefaultState();
}

document.getElementById("resetThemeBtn").addEventListener("click", resetThemeToDefault);

// Button handlers
document.getElementById("reloadTestBtn").addEventListener("click", () => {
  window.location.reload();
});

document.getElementById("openInboxBtn").addEventListener("click", () => {
  const isLocal = window.location.hostname === "localhost" || window.location.hostname === "127.0.0.1";
  const conversationsUrl = isLocal ? "https://localhost:9001/conversations" : "/conversations";
  window.open(conversationsUrl, "_blank");
});
