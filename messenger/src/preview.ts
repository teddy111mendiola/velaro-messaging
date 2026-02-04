import { EventEmitter } from "eventemitter3";
import { buildQueryString } from "./util";
import { ChatWindow, LanguageConfig, StyleConfig } from "./types";
import Postmate from "@barrman/postmate";
import { update } from "lodash";

const config = (window as any).__messenger_preview;

if (!config) {
  throw new Error(
    "window.__messenger_preview must be defined prior to loading the embed script."
  );
}

if (!config.el) {
  throw new Error(
    "window.__messenger_preview.el must be defined prior to loading the embed script."
  );
}

const exisitngContainer = document.getElementById("velaro-messenger-container");
if (exisitngContainer) {
  exisitngContainer.remove();
}

const container = document.createElement("div");
container.id = "velaro-messenger-container";
container.className = "velaro-messenger-container";
container.style.height = "732px";
container.style.maxHeight = "100vh";
container.style.width = "460px";
container.style.maxWidth = "100vw";
container.style.zIndex = config.zIndex || "0";

const qs = buildQueryString({
  preview: 1
});

config.el.appendChild(container);

async function initializeFrame() {
  const child = await new Postmate({
    options: { maxHandshakeRequests: 100 },
    container: container,
    url: `${import.meta.env.VITE_MESSENGER_HOST}/chat.html?${qs}`,
    name: "velaro-messenger-frame"
  });

  const emitter = new EventEmitter();

  const data: any = {
    current: {}
  };

  const methods: any = {
    updateChatWindow: (chatWindow: ChatWindow) =>
      child.call("updateChatWindow", chatWindow),
    updatePreview: (preview: string) => child.call("updatePreview", preview),
    updateAiConfigId: (id: string) => child.call("updateAiConfigId", id),
    destroy: () => {
      emitter.removeAllListeners();
      config.el.removeChild(container);
    }
  };

  child.frame.style.border = "none";
  child.frame.style.width = "100%";
  child.frame.style.height = "100%";
  child.frame.style.background = "transparent";

  child.on("update_size", (message) => {
    container.style.height = message.height;
    container.style.width = message.width;
  });

  child.on("visibility_changed", (visibility) => {
    data.current.visibility = visibility;
    emitter.emit("visibility_changed", visibility);
  });

  function handleCall(params: any) {
    const fn = params[0];
    const args = params.slice(1);
    methods[fn](...args);
  }

  function handleGet(params: any) {
    return data.current[params[0]];
  }

  function handleOn(params: any) {
    emitter.addListener(params[0], params[1]);
  }

  function handleOff(params: any) {
    emitter.removeListener(params[0], params[1]);
  }

  function handleOnce(params: any) {
    emitter.once(params[0], params[1]);
  }

  function handler(fn: any, params: any) {
    switch (fn) {
      case "call":
        return handleCall(params);
      case "get":
        return handleGet(params);
      case "on":
        return handleOn(params);
      case "off":
        return handleOff(params);
      case "once":
        return handleOnce(params);
    }
  }

  data.current = await child.get("data");

  const MessengerPreview = (window as any).MessengerPreview;

  function dequeue() {
    MessengerPreview._q.forEach((item: any) => {
      handler(item[0], item[1]);
    });
  }

  dequeue();

  MessengerPreview._q = [];
  MessengerPreview._h = handler;
}

initializeFrame();
