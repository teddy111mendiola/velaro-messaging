// Clean Velaro Cobrowse Implementation
// Uses rrweb (CDN with local fallback) and local Microsoft SignalR (no CDN)

(function (window) {
  'use strict';

  const RRWEB_VER = "2.0.0-alpha.11";
  const SIGNALR_VER = "5.0.4";

  function log(...args) { console.log("[Cobrowse]", ...args); }
  function warn(...args) { console.warn("[Cobrowse]", ...args); }
  function err(...args) { console.error("[Cobrowse]", ...args); }

  function forceLoadScript(doc, src) {
    // remove any old copies of the same lib to avoid mixed versions
    if (src.includes("rrweb")) {
      [...doc.querySelectorAll('script[src*="rrweb"]')].forEach(s => s.remove());
    }
    if (src.includes("signalr")) {
      [...doc.querySelectorAll('script[src*="signalr"]')].forEach(s => s.remove());
    }
    return new Promise((resolve, reject) => {
      const el = doc.createElement("script");
      el.src = src;
      el.defer = true;
      el.onload = () => { console.log("[Cobrowse] loaded script:", src); resolve(); };
      el.onerror = (e) => { console.error("[Cobrowse] FAILED script:", src, e); reject(e); };
      doc.head.appendChild(el);
      console.log("[Cobrowse] loading script:", src);
    });
  }


  async function loadFirstThatWorks(doc, sources) {
    let lastErr;
    for (const s of sources) {
      try { await forceLoadScript(doc, s); return; } catch (e) { lastErr = e; }
    }
    throw lastErr ?? new Error("Failed to load any candidate script");
  }

  function getOrigin(urlLike) {
    try { return new URL(urlLike).origin; } catch { return ""; }
  }

  async function ensureRrweb(hubUrl) {
    if (window.rrweb?.record && window.rrweb?.Replayer) return;
    const origin = getOrigin(hubUrl) || location.origin;
    await loadFirstThatWorks(document, [
      `https://cdn.jsdelivr.net/npm/rrweb@${RRWEB_VER}/dist/rrweb.min.js`,
      `https://unpkg.com/rrweb@${RRWEB_VER}/dist/rrweb.min.js`,
      `${origin}/dist/vendor/rrweb@${RRWEB_VER}.min.js`,
    ]);
    if (!window.rrweb?.record || !window.rrweb?.Replayer) {
      throw new Error("rrweb failed to load");
    }
  }

  async function ensureSignalR(hubUrl) {
    if (window.signalR?.HubConnectionBuilder) return;
    const origin = getOrigin(hubUrl) || location.origin;
    await loadFirstThatWorks(document, [
      `${origin}/dist/vendor/signalr.min.js`, // <-- your file
      `${origin}/dist/vendor/node_modules/@microsoft/signalr/dist/browser/signalr.min.js`, // backup if you keep node_modules under vendor
    ]);
    if (!window.signalR?.HubConnectionBuilder) {
      throw new Error("SignalR failed to load");
    }
  }

  // Clean Recorder for visitor side
  class CobrowseRecorder {
    constructor() {
      this.connection = null;
      this.stopFn = null;
      this.isRecording = false;
      this.sessionId = null;
    }

    async connect(hubUrl, sessionId) {
      log("Recorder connecting:", { hubUrl, sessionId });
      this.sessionId = sessionId;

      await Promise.all([
        ensureRrweb(hubUrl),
        ensureSignalR(hubUrl),
      ]);

      this.connection = new signalR.HubConnectionBuilder()
          .withUrl(`${hubUrl}/EventHub?sessionId=${sessionId}&client=Recorder`)
          .withAutomaticReconnect()
          .configureLogging(signalR.LogLevel.Information)
          .build();

      await this.connection.start();
      this.connection.on("RequestSnapshot", () => {
        try {
          if (!this.isRecording) this.start();
          rrweb?.record?.takeFullSnapshot?.();
        } catch (e) {
          console.warn("[Cobrowse] takeFullSnapshot failed", e);
        }
      });
      log("Recorder connected successfully");
    }

    start() {
      if (this.isRecording) return;
      if (!window.rrweb) { err("rrweb is not defined"); return; }

      log("Starting recording on document:", document.title);

      this.stopFn = rrweb.record({
        emit: (event) => {
          if (this.connection?.state === "Connected") {
            this.connection
                .invoke("SendEventJson", JSON.stringify(event))
                .catch(e => err("SendEventJson failed", e));
          }
        },
        checkoutEveryNms: 10 * 1000,
        collectFonts: true,
        // Privacy options
        maskTextClass: "sensitive",
        blockClass: "no-record",
        ignoreClass: "ignore-record",
      });

      // rrweb usually emits an initial FullSnapshot, but force one just in case:
      queueMicrotask(() => {
        try { rrweb?.record?.takeFullSnapshot?.(); } catch {}
      });

      this.isRecording = true;
      log("Recording started successfully");
    }

    stop() {
      log("Stopping recording");
      if (this.stopFn) {
        this.stopFn();
        this.stopFn = null;
      }
      this.isRecording = false;
    }

    disconnect() {
      this.stop();
      if (this.connection) {
        this.connection.stop();
      }
    }
  }

  // Clean Player for agent side
  class CobrowsePlayer {
    constructor(config) {
      this.config = config;
      this.connection = null;
      this.replayer = null;
      this.events = [];
      this.haveSnapshot = false;
      this.stage = null;           // <—
      this.resizeObserver = null;  // <—
      this.meta = null;            // <— last known { width, height }
    }

    normalizePayload(payload) {
      if (typeof payload === "string" || payload instanceof String) {
        try { return JSON.parse(String(payload)); }
        catch (e) { err("JSON parse failed", e, payload); return null; }
      }
      return payload;
    }

    async connect() {
      log("Player connecting:", this.config);

      await Promise.all([
        ensureRrweb(this.config.hubUrl),
        ensureSignalR(this.config.hubUrl),
      ]);

      this.connection = new signalR.HubConnectionBuilder()
          .withUrl(`${this.config.hubUrl}/EventHub?sessionId=${this.config.sessionId}&client=Player`)
          .withAutomaticReconnect()
          .configureLogging(signalR.LogLevel.Information)
          .build();

      this.connection.on("ReceiveEvent", (payload) => {
        const event = this.normalizePayload(payload);
        if (!event || typeof event !== "object") {
          warn("Unexpected payload (not object):", payload);
          return;
        }

        if (event.type === 2) this.haveSnapshot = true; // FullSnapshot

        this.events.push(event);

        if (!this.replayer) {
          if (!this.haveSnapshot) return;

          const firstSnapIdx = this.events.findIndex(e => e && e.type === 2);
          const seed = this.events.slice(firstSnapIdx).map(e =>
              typeof e === "string" || e instanceof String ? JSON.parse(String(e)) : e
          );
          this.initReplayer(seed);
        } else {
          this.replayer.addEvent(event);
        }
      });

      await this.connection.start();
      log("Player connected successfully");
      // Ask for a snapshot right away and keep retrying until we see one
      this._retryStart = 0;
      this._retryTimer && clearTimeout(this._retryTimer);
      const ask = () => {
         if (this.haveSnapshot) return;
         this.connection.invoke("RequestSnapshot").catch(() => {});
         if (!this._retryStart) this._retryStart = Date.now();
         if (Date.now() - this._retryStart < 30000) {
           this._retryTimer = setTimeout(ask, 2000);
         }
      };
      ask();
      this.connection.onreconnected(() => { this._retryStart = 0; ask(); });
    }


    requestSnapshotUntilSeen() {
      if (this.haveSnapshot) return;

      // fire-and-forget; Hub method shown below
      this.connection.invoke("RequestSnapshot").catch(() => {});
      // retry for up to ~30s
      if (!this._retryStart) this._retryStart = Date.now();
      if (Date.now() - this._retryStart < 30000) {
        clearTimeout(this._retryTimer);
        this._retryTimer = setTimeout(() => this.requestSnapshotUntilSeen(), 2000);
      } else {
        clearTimeout(this._retryTimer);
      }
    }


    initReplayer(seedEvents) {
      if (!this.config.root || this.config.root.nodeType !== 1) {
        console.error("[Cobrowse] Invalid root container; expected HTMLElement", this.config.root);
        return;
      }
      if (!seedEvents || seedEvents.length === 0 || seedEvents[0].type !== 2) {
        console.warn("[Cobrowse] initReplayer without FullSnapshot; waiting...");
        return;
      }

      // Create an inner stage we control
      this.stage = document.createElement("div");
      this.stage.className = "cb-stage";
      Object.assign(this.stage.style, {
        position: "relative",
        width: "0px",   // set after we know meta
        height: "0px",
        transformOrigin: "top left",
      });
      // Make sure root has no padding/border that would skew math
      Object.assign(this.config.root.style, {
        position: "relative",
        overflow: "hidden",
        padding: "0",
        border: "0",
      });
      this.config.root.innerHTML = "";
      this.config.root.appendChild(this.stage);

      try {
        this.replayer = new rrweb.Replayer(seedEvents, {
          root: this.stage,          // <— render inside stage
          liveMode: true,
          UNSAFE_replayCanvas: true,
          mouseTail: false,
        });
      } catch (e) {
        console.error("[Cobrowse] Replayer ctor failed", e);
        return;
      }

      // initial meta then keep it fresh
      this.meta = this.replayer.getMetaData?.() || null;

      this.replayer.on("resize", (dimension) => {
        // dimension: {width, height}
        this.meta = dimension || this.replayer.getMetaData?.() || this.meta;
        this.fitToContainer();
        if (this.config.onResize) this.config.onResize(this.meta);
      });

      // React to viewer panel resizing
      this.resizeObserver?.disconnect();
      this.resizeObserver = new ResizeObserver(() => this.fitToContainer());
      this.resizeObserver.observe(this.config.root);

      this.replayer.startLive();
      // One more tick after DOM is in place
      queueMicrotask(() => this.fitToContainer());
    }

    fitToContainer() {
      if (!this.replayer || !this.stage) return;

      // Get recorded dimensions
      const meta = this.meta || this.replayer.getMetaData?.();
      const recW = Math.max(1, meta?.width || this.stage.scrollWidth || 1);
      const recH = Math.max(1, meta?.height || this.stage.scrollHeight || 1);

      // Size stage to recorded pixels
      this.stage.style.width = recW + "px";
      this.stage.style.height = recH + "px";

      // Available viewer space
      const cw = this.config.root.clientWidth || recW;
      const ch = this.config.root.clientHeight || recH;

      // Uniform scale to fit (letterbox if aspect ratios differ)
      const scale = Math.min(cw / recW, ch / recH);

      // Optionally center it; comment out if you prefer top-left
      const offsetX = Math.max(0, (cw - recW * scale) / 2);
      const offsetY = Math.max(0, (ch - recH * scale) / 2);

      this.stage.style.transform = `translate(${offsetX}px, ${offsetY}px) scale(${scale})`;
    }
    disconnect() {
      if (this._retryTimer) clearTimeout(this._retryTimer);
      if (this.replayer) this.replayer.pause();
      if (this.connection) this.connection.stop();
    }
  }

  // Export clean API
  window.VelaroCobrowse = {
    Recorder: CobrowseRecorder,
    Player: CobrowsePlayer,
  };

  log("Clean implementation loaded");
})(window);
