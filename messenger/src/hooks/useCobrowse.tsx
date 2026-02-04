import React from "react";
import useApi from "./useApi";
import useSubscribe from "./useSubscribe";
import { CobrowseState, HubMessages } from "@/types";

// Create CobrowseContext
export const CobrowseContext = React.createContext<
  CobrowseContextType | undefined
>(undefined);

export type CobrowseContextType = {
  cobrowseState: CobrowseState | null;
  isRecording: boolean;
  showConsentModal: boolean;
  currentRequest: {
    conversationId: number;
    sessionId: string;
    rootUrl: string;
  } | null;
  acceptCobrowse: () => Promise<void>;
  declineCobrowse: () => Promise<void>;
  stopCobrowse: () => Promise<void>;
};

export function CobrowseProvider({ children }: { children: React.ReactNode }) {
  const [cobrowseState, setCobrowseState] =
    React.useState<CobrowseState | null>(null);
  const [isRecording, setIsRecording] = React.useState(false);
  const [showConsentModal, setShowConsentModal] = React.useState(false);
  const [currentRequest, setCurrentRequest] = React.useState<{
    conversationId: number;
    sessionId: string;
    rootUrl: string;
  } | null>(null);

  // 🔧 use a ref for the live recorder instance
  const recorderRef = React.useRef<any>(null);

  const api = useApi();
  const subscribe = useSubscribe();

  React.useEffect(() => {
    return subscribe(
      "cobrowse-request",
      (data: HubMessages.CobrowseRequest) => {
        setCurrentRequest({
          conversationId: data.conversationId,
          sessionId: data.sessionId,
          rootUrl: data.rootUrl
        });
        setShowConsentModal(true);
        setCobrowseState("Pending");
      }
    );
  }, [subscribe]);

  React.useEffect(() => {
    return subscribe("stop-cobrowse", () => {
      stopCobrowse();
      setCobrowseState("Stopped");
    });
  }, [subscribe]);

  // load script into parent when allowed; fallback to current window if cross-origin
  const loadCobrowseScript = async (scriptUrl: string): Promise<any> => {
    return new Promise((resolve, reject) => {
      const scriptId = "velaro-cobrowse-script";
      const parentWindow = (() => {
        try {
          void window.parent.document;
          return window.parent;
        } catch {
          return window;
        }
      })();

      // ✨ Always remove any old copy to avoid stale bundle
      const existing = parentWindow.document.getElementById(scriptId);
      if (existing) existing.remove();

      // build a clean URL and ensure exactly one cache-buster
      // build a clean absolute URL (no cache-buster)
      const src = new URL(scriptUrl, parentWindow.location.origin).toString();

      const script = parentWindow.document.createElement("script");
      script.src = src;
      script.defer = true;
      script.id = scriptId;

      script.onload = () => {
        try {
          const VelaroCobrowse = (parentWindow as any).VelaroCobrowse;
          if (!VelaroCobrowse)
            return reject(new Error("VelaroCobrowse missing"));
          const newRecorder = new VelaroCobrowse.Recorder();
          recorderRef.current = newRecorder;
          resolve(newRecorder);
        } catch (e) {
          reject(e);
        }
      };
      script.onerror = () => {
        try {
          parentWindow.document.head.removeChild(script);
        } catch {
          // intentionally empty: script removal failure is non-fatal
        }
        reject(new Error("Failed to load cobrowse script"));
      };
      parentWindow.document.head.appendChild(script);
    });
  };

  const acceptCobrowse = async () => {
    if (!currentRequest) return;
    try {
      const base =
        currentRequest.rootUrl && !currentRequest.rootUrl.endsWith("/")
          ? currentRequest.rootUrl + "/"
          : currentRequest.rootUrl || "/";

      const scriptUrl = new URL("dist/cobrowse.js", base).href;
      console.log("[useCobrowse] loading cobrowse script from:", scriptUrl);

      const recorder =
        (await loadCobrowseScript(scriptUrl)) || recorderRef.current;
      if (!recorder) {
        console.error("[useCobrowse] No recorder available after load");
        setCobrowseState("Declined");
        setShowConsentModal(false);
        return;
      }

      const resp = await api.messaging.post("MessengerCobrowse/Accept", {
        conversationId: currentRequest.conversationId
      });
      if (!resp.ok) console.warn("Accept returned non-OK", resp.status);

      const cfgResp = await api.messaging.get(
        `MessengerCobrowse/Config/${currentRequest.sessionId}`
      );
      const config = await cfgResp.json();

      // Avoid double-starting if user clicks twice
      if (!isRecording) {
        await recorder.connect(config.hubUrl, currentRequest.sessionId);
        recorder.start();
        setIsRecording(true);
        setCobrowseState("Recording");
      }

      setShowConsentModal(false);
    } catch (e) {
      console.error("Error accepting cobrowse:", e);
      setCobrowseState("Declined");
      setShowConsentModal(false);
    }
  };

  const declineCobrowse = async () => {
    if (!currentRequest) return;
    try {
      const response = await api.messaging.post("MessengerCobrowse/Decline", {
        conversationId: currentRequest.conversationId
      });
      if (!response.ok)
        console.warn("Decline returned non-OK", response.status);
    } finally {
      setCobrowseState("Declined");
      setShowConsentModal(false);
      setCurrentRequest(null);
    }
  };

  const stopCobrowse = async () => {
    // Notify server that visitor is stopping cobrowse
    if (currentRequest) {
      try {
        const response = await api.messaging.post("MessengerCobrowse/Stop", {
          conversationId: currentRequest.conversationId
        });
        if (!response.ok) {
          console.warn("Stop cobrowse returned non-OK", response.status);
        }
      } catch (e) {
        console.warn("Failed to notify server of cobrowse stop", e);
      }
    }

    // Stop local recorder
    try {
      recorderRef.current?.stop?.();
      recorderRef.current?.disconnect?.(); // if your recorder exposes this
    } catch (e) {
      console.warn("Recorder stop error", e);
    }

    // Clean up state
    setIsRecording(false);
    setShowConsentModal(false);
    setCurrentRequest(null);
    setCobrowseState("Stopped");
    // keep recorderRef.current around if you want to reuse; or null it:
    // recorderRef.current = null;
  };

  // optional: cleanup on unmount
  React.useEffect(
    () => () => {
      try {
        recorderRef.current?.stop?.();
        recorderRef.current?.disconnect?.();
      } catch {
        // intentionally empty: cleanup failure is non-fatal
      }
    },
    []
  );

  const value: CobrowseContextType = {
    cobrowseState,
    isRecording,
    showConsentModal,
    currentRequest,
    acceptCobrowse,
    declineCobrowse,
    stopCobrowse
  };

  return (
    <CobrowseContext.Provider value={value}>
      {children}
    </CobrowseContext.Provider>
  );
}
export default function useVisitorCobrowse() {
  const context = React.useContext(CobrowseContext);
  if (!context) {
    throw new Error("useCobrowse must be used within a CobrowseProvider");
  }
  return context;
}
