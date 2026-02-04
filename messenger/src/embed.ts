import React from "react";
import { createRoot } from "react-dom/client";
import EmbeddedApp from "./views/Embedded/ParentEmbeddedApp";

const config = (window as any).__velaro;

if (!config) {
  throw new Error(
    "window.__velaro must be defined prior to loading the embed script."
  );
}

if (!config.siteId) {
  throw new Error(
    "window.__velaro.siteId must be defined prior to loading the embed script."
  );
}

if (!config.deploymentId) {
  throw new Error(
    "window.__velaro.deploymentId must be defined prior to loading the embed script."
  );
}

const root = createRoot(new DocumentFragment());
root.render(React.createElement(EmbeddedApp));
