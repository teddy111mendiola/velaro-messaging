// Feature Cards
const features = [
  {
    icon: "lightning-02.svg",
    title: "Load a Chat Window",
    desc: "Check the design of your chat window and team assignments."
  },
  {
    icon: "users-01.svg",
    title: "Simulate Visitor Sessions",
    desc: "Mimic visitor actions including messaging, inactivity, or form submission."
  },
  {
    icon: "Workflow.svg",
    title: "Preview Workflows and Bots",
    desc: "Test workflows and chatbot responses as if they're happening on your site."
  },
  {
    icon: "sun-blue.svg",
    title: "Toggle Light/Dark Mode",
    desc: "Switch between modes to test visibility, contrast, and consistency."
  },
  {
    icon: "palette.svg",
    title: "Theme Controls",
    desc: "Customize text and background colors to match your brand and chat window."
  },
  {
    icon: "upload-01.svg",
    title: "Upload a Site Screenshot",
    desc: "Drop in a screenshot of your website to preview realistic visual context."
  }
];

const container = document.getElementById("feature-cards");
features.forEach((f) => {
  const c = document.createElement("div");
  c.className = "card p-6 transition-shadow duration-200 hover:shadow-md";
  c.innerHTML = `
    <div class="card-header flex mb-4">
      <img src="assets/images/${f.icon}" alt="${f.title} icon" class="w-8 h-8" />
    </div>
    <div class="card-content">
      <h3 class="text-lg font-semibold mb-2 text-foreground">${f.title}</h3>
      <p class="text-sm text-muted-foreground">${f.desc}</p>
    </div>
  `;
  container.appendChild(c);
});
