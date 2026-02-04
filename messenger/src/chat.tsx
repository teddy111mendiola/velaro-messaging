import "./chat.css";
import "@velaro/velaro-shared/src/main.css";
import React from "react";
import { parseQueryString } from "./util";
import { createRoot } from "react-dom/client";
import Messenger from "./Messenger";
import { MessengerMode } from "./types";

const params = parseQueryString(window.location.search);

const rootEl = document.getElementById("root"!) as HTMLElement;

const embedded = params.embed === "1";
const preview = params.preview === "1";

if (embedded && preview) {
  throw new Error("preview and embed cannot be both true");
}

let mode: MessengerMode = "fullscreen";

if (embedded) {
  mode = "embedded";
}

if (preview) {
  mode = "preview";
}

if (mode === "fullscreen") {
  //full screen mode
  rootEl.style.height = "100%";
  rootEl.style.width = "100%";
  rootEl.style.position = "fixed";
}

const root = createRoot(rootEl);
root.render(<Messenger mode={mode} />);
