import React, { useEffect, useRef, useState } from "react";
import { useSearchParams } from "react-router-dom";
import useApi from "@/hooks/useApi";
import "@/styles/cobrowse.css";

declare global {
  interface Window {
    VelaroCobrowse?: {
      Recorder: any;
      Player: new (config: {
        root: HTMLElement;
        sessionId: string;
        hubUrl: string;
      }) => {
        connect: () => Promise<void>;
        start: () => void;
        stop: () => void;
        replayer: {
          on: (event: string, callback: (data: any) => void) => void;
        };
      };
    };
    rrweb?: {
      Replayer: new (events: any[], options?: any) => any;
    };
  }
}

type CobrowseConfig = {
  sessionId: string;
  cobrowseUrlRoot: string; // should end with /
  hubUrl: string;
};

export default function CobrowseViewer() {
  const [searchParams] = useSearchParams();
  const sessionId = searchParams.get("sessionId");
  const frameRef = useRef<HTMLDivElement>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [dimension, setDimension] = useState<{
    width: number;
    height: number;
  } | null>(null);
  const api = useApi();

  useEffect(() => {
    if (!sessionId) {
      setError("Session ID is required");
      setIsLoading(false);
      return;
    }

    // loader with logs + cache bust, removes stale copies
    function loadCobrowseInViewer(
      cobrowseUrlRoot: string,
      onload: () => void,
      onerror: (e: any) => void
    ) {
      const SCRIPT_ID = "velaro-cobrowse-script-viewer";
      const url = `${cobrowseUrlRoot}dist/cobrowse.js?v=${Date.now()}`;

      // ensure fresh
      document.getElementById(SCRIPT_ID)?.remove();

      const s = document.createElement("script");
      s.id = SCRIPT_ID;
      s.src = url;
      s.defer = true;

      s.onload = () => {
        console.log(
          "[Viewer] cobrowse.js LOADED:",
          url,
          "VelaroCobrowse:",
          typeof (window as any).VelaroCobrowse
        );
        const rr = [...document.scripts].find((el) => el.src.includes("rrweb"));
        console.log("[Viewer] rrweb src:", rr?.src);
        onload();
      };

      s.onerror = (e) => {
        console.error("[Viewer] cobrowse.js FAILED:", url, e);
        onerror(e);
      };

      console.log("[Viewer] loading cobrowse.js:", url);
      document.head.appendChild(s);
    }

    // scale helper
    const scaleFrame = (recorderDimension: {
      width: number;
      height: number;
    }) => {
      if (!frameRef.current) return;

      const container = frameRef.current.parentElement;
      if (!container) return;

      const containerWidth = container.clientWidth;
      const containerHeight = container.clientHeight;

      const scaleX = containerWidth / recorderDimension.width;
      const scaleY = containerHeight / recorderDimension.height;
      const scale = Math.min(scaleX, scaleY, 1); // Don't scale up beyond 100%

      frameRef.current.style.transform = `scale(${scale})`;
      frameRef.current.style.transformOrigin = "top left";
      frameRef.current.style.width = `${recorderDimension.width}px`;
      frameRef.current.style.height = `${recorderDimension.height}px`;
    };

    // boot the player after cobrowse.js is ready
    const initializeCobrowse = (cfg: CobrowseConfig) => {
      if (!window.VelaroCobrowse || !frameRef.current) {
        setError("Cobrowse library not available");
        setIsLoading(false);
        return;
      }

      try {
        const player = new window.VelaroCobrowse.Player({
          root: frameRef.current,
          sessionId: cfg.sessionId,
          hubUrl: cfg.hubUrl
        });

        // Optional: listen for rrweb resize (your player also emits this internally)
        if (player.replayer && typeof player.replayer.on === "function") {
          player.replayer.on(
            "resize",
            (recorderDimension: { width: number; height: number }) => {
              setDimension(recorderDimension);
              scaleFrame(recorderDimension);
            }
          );
        }

        player
          .connect()
          .then(() => {
            console.log(
              "[CobrowseViewer] Player connected, waiting for events..."
            );
            setIsLoading(false);
          })
          .catch((err: Error) => {
            console.error("[CobrowseViewer] Connection failed:", err);
            setError(`Connection failed: ${err.message}`);
            setIsLoading(false);
          });
      } catch (err) {
        setError(
          err instanceof Error ? err.message : "Failed to initialize cobrowse"
        );
        setIsLoading(false);
      }
    };

    const run = async () => {
      try {
        console.log("Loading cobrowse config for session:", sessionId);
        const response = await api.messaging.get(
          `MessengerCobrowse/Config/${sessionId}`
        );
        if (!response.ok) {
          const errorText = await response.text();
          console.error("Config fetch failed:", response.status, errorText);
          throw new Error(
            `Failed to get cobrowse configuration: ${response.status}`
          );
        }

        const cfg: CobrowseConfig = await response.json();
        console.log("Cobrowse config loaded:", cfg);

        // small delay if you want to ensure recorder is up
        setTimeout(() => {
          loadCobrowseInViewer(
            cfg.cobrowseUrlRoot,
            () => initializeCobrowse(cfg),
            () => {
              setError("Failed to load cobrowse script");
              setIsLoading(false);
            }
          );
        }, 500);
      } catch (err: any) {
        console.error("Error loading cobrowse:", err);
        setError(err?.message ?? "Unknown error occurred");
        setIsLoading(false);
      }
    };

    run();
  }, [sessionId, api.messaging]);

  useEffect(() => {
    const handleResize = () => {
      if (dimension && frameRef.current) {
        const container = frameRef.current.parentElement;
        if (container) {
          const containerWidth = container.clientWidth;
          const containerHeight = container.clientHeight;

          const scaleX = containerWidth / dimension.width;
          const scaleY = containerHeight / dimension.height;
          const scale = Math.min(scaleX, scaleY, 1);

          frameRef.current.style.transform = `scale(${scale})`;
        }
      }
    };

    window.addEventListener("resize", handleResize);
    return () => window.removeEventListener("resize", handleResize);
  }, [dimension]);

  if (!sessionId) {
    return (
      <div className="flex items-center justify-center h-screen bg-gray-100">
        <div className="text-center">
          <h1 className="text-2xl font-bold text-red-600 mb-4">
            Invalid Session
          </h1>
          <p className="text-gray-600">No session ID provided</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="flex items-center justify-center h-screen bg-gray-100">
        <div className="text-center">
          <h1 className="text-2xl font-bold text-red-600 mb-4">
            Cobrowse Error
          </h1>
          <p className="text-gray-600">{error}</p>
          <p className="text-sm text-gray-500 mt-2">Session ID: {sessionId}</p>
        </div>
      </div>
    );
  }

  return (
    <div className="h-screen bg-gray-900 overflow-hidden">
      <div className="h-full flex flex-col">
        {/* Header */}
        <div className="bg-gray-800 text-white px-4 py-2 flex items-center justify-between">
          <div className="flex items-center space-x-4">
            <h1 className="text-lg font-semibold">Cobrowse Session</h1>
            <span className="text-sm text-gray-300">ID: {sessionId}</span>
          </div>
          {isLoading && (
            <div className="flex items-center space-x-2">
              <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white"></div>
              <span className="text-sm">Connecting...</span>
            </div>
          )}
        </div>

        {/* Viewer Container */}
        <div className="flex-1 flex items-center justify-center overflow-hidden">
          <div className="velaro-cobrowse-player w-full h-full">
            {isLoading && (
              <div className="cobrowse-loading">
                <div className="spinner"></div>
                <span>Connecting to cobrowse session...</span>
              </div>
            )}
            <div
              ref={frameRef}
              id="velaro-cobrowse-player-frame"
              className="velaro-cobrowse-player-frame"
            />
          </div>
        </div>
      </div>
    </div>
  );
}
