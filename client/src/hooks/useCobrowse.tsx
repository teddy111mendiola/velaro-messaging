import React from "react";
import useApi from "./useApi";
import useSubscribe from "./useSubscribe";
import useToastAlert from "./useToastAlert";
import { CobrowseState, ConversationBase } from "@/types";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

interface CobrowseContextType {
  startCobrowse: (conversationId: number) => Promise<void>;
  stopCobrowse: (conversationId: number) => Promise<void>;
  acceptCobrowse: (conversationId: number) => Promise<void>;
  declineCobrowse: (conversationId: number) => Promise<void>;
  joinCobrowseSession: (sessionId: string) => void;
  initCobrowseScript: (scriptUrl: string) => Promise<void>;
  recorder: any | null;
  isRecording: boolean;
  cobrowseState: CobrowseState | null;
}

const CobrowseContext = React.createContext<CobrowseContextType | null>(null);

export function CobrowseProvider({ children }: { children: React.ReactNode }) {
  const [recorder, setRecorder] = React.useState<any>(null);
  const [isRecording, setIsRecording] = React.useState(false);
  const [cobrowseState, setCobrowseState] =
    React.useState<CobrowseState | null>(null);
  const [cobrowseWindow, setCobrowseWindow] = React.useState<Window | null>(
    null
  );
  const windowCheckIntervalRef = React.useRef<NodeJS.Timeout | null>(null);

  const api = useApi();
  const toast = useToastAlert();
  const subscribe = useSubscribe();

  const openCobrowseWindow = React.useCallback(
    (sessionId: string) => {
      console.log("Opening cobrowse window with sessionId:", sessionId);

      // Clear any existing interval
      if (windowCheckIntervalRef.current) {
        clearInterval(windowCheckIntervalRef.current);
        windowCheckIntervalRef.current = null;
      }

      const newWindow = window.open(
        `/cobrowse?sessionId=${sessionId}`,
        "Cobrowse-Viewer",
        "height=600,width=800,scrollbars=yes,resizable=yes"
      );

      if (newWindow) {
        setCobrowseWindow(newWindow);

        // Check if window gets closed manually
        const checkClosed = setInterval(() => {
          if (newWindow.closed) {
            setCobrowseWindow(null);
            clearInterval(checkClosed);
            windowCheckIntervalRef.current = null;
          }
        }, 1000);

        // Store interval ID for cleanup
        windowCheckIntervalRef.current = checkClosed;
      } else {
        console.error("Failed to open cobrowse window - popup may be blocked");
        toast.displayToast(
          Severity.Warning,
          "Popup blocked - please allow popups for this site"
        );
      }
    },
    [toast]
  );

  const joinCobrowseSession = React.useCallback(
    (sessionId: string) => {
      if (cobrowseWindow && !cobrowseWindow.closed) {
        cobrowseWindow.focus();
      } else {
        openCobrowseWindow(sessionId);
      }
    },
    [cobrowseWindow, openCobrowseWindow]
  );

  // Subscribe to cobrowse state updates
  React.useEffect(() => {
    return subscribe("cobrowse-state-updated", (data: any) => {
      console.log("Cobrowse state updated:", data);
      setCobrowseState(data.cobrowseState);

      if (data.cobrowseState === "Recording") {
        setIsRecording(true);
        // Open viewer window when recording starts
        if (data.cobrowseSessionId) {
          openCobrowseWindow(data.cobrowseSessionId);
        }
      } else if (data.cobrowseState === "Stopped") {
        setIsRecording(false);
        if (recorder) {
          recorder.stop();
        }
        // Close viewer window when stopped
        if (cobrowseWindow && !cobrowseWindow.closed) {
          cobrowseWindow.close();
          setCobrowseWindow(null);
        }
      }
    });
  }, [subscribe, recorder, cobrowseWindow, openCobrowseWindow]);

  const startCobrowse = async (conversationId: number) => {
    try {
      const response = await api.messaging.post("Cobrowse/Start", {
        conversationId
      });

      if (!response.ok) {
        toast.displayToast(Severity.Error, "Failed to start cobrowse session");
        return;
      }

      const result = await response.json();
      console.log("Start cobrowse response:", result);

      // Don't open window here - wait for visitor to accept
      // The window will open when state changes to "Recording"

      toast.displayToast(Severity.Success, "Cobrowse session requested");
      setCobrowseState("Pending");
    } catch (error) {
      toast.displayToast(Severity.Error, "Error starting cobrowse session");
      console.error("Cobrowse start error:", error);
    }
  };

  const stopCobrowse = async (conversationId: number) => {
    try {
      const response = await api.messaging.post("Cobrowse/Stop", {
        conversationId
      });

      if (!response.ok) {
        toast.displayToast(Severity.Error, "Failed to stop cobrowse session");
        return;
      }

      setCobrowseState("Stopped");
      setIsRecording(false);
      if (recorder) {
        recorder.stop();
      }
      toast.displayToast(Severity.Success, "Cobrowse session stopped");
    } catch (error) {
      toast.displayToast(Severity.Error, "Error stopping cobrowse session");
      console.error("Cobrowse stop error:", error);
    }
  };

  const acceptCobrowse = async (conversationId: number) => {
    try {
      const response = await api.messaging.post("Cobrowse/Accept", {
        conversationId
      });

      if (!response.ok) {
        toast.displayToast(Severity.Error, "Failed to accept cobrowse request");
        return;
      }

      setCobrowseState("Recording");
      toast.displayToast(Severity.Success, "Cobrowse request accepted");
    } catch (error) {
      toast.displayToast(Severity.Error, "Error accepting cobrowse request");
      console.error("Cobrowse accept error:", error);
    }
  };

  const declineCobrowse = async (conversationId: number) => {
    try {
      const response = await api.messaging.post("Cobrowse/Decline", {
        conversationId
      });

      if (!response.ok) {
        toast.displayToast(
          Severity.Error,
          "Failed to decline cobrowse request"
        );
        return;
      }

      setCobrowseState("Declined");
      toast.displayToast(Severity.Info, "Cobrowse request declined");
    } catch (error) {
      toast.displayToast(Severity.Error, "Error declining cobrowse request");
      console.error("Cobrowse decline error:", error);
    }
  };

  const initCobrowseScript = async (scriptUrl: string): Promise<void> => {
    return new Promise((resolve, reject) => {
      const scriptId = "velaro-cobrowse-script";

      // Check if script already exists
      if (document.getElementById(scriptId)) {
        resolve();
        return;
      }

      const script = document.createElement("script");
      script.src = scriptUrl;
      script.defer = true;
      script.id = scriptId;

      script.onload = () => {
        // Initialize the recorder when script loads
        try {
          const VelaroCobrowse = (window as any).VelaroCobrowse;
          if (VelaroCobrowse) {
            const newRecorder = new VelaroCobrowse.Recorder();
            setRecorder(newRecorder);
          }
          resolve();
        } catch (error) {
          console.error("Error initializing cobrowse recorder:", error);
          reject(error);
        }
      };

      script.onerror = () => {
        document.head.removeChild(script);
        reject(new Error("Failed to load cobrowse script"));
      };

      document.head.appendChild(script);
    });
  };

  const value: CobrowseContextType = {
    startCobrowse,
    stopCobrowse,
    acceptCobrowse,
    declineCobrowse,
    joinCobrowseSession,
    initCobrowseScript,
    recorder,
    isRecording,
    cobrowseState
  };

  return (
    <CobrowseContext.Provider value={value}>
      {children}
    </CobrowseContext.Provider>
  );
}

export default function useAgentCobrowse() {
  const context = React.useContext(CobrowseContext);
  if (!context) {
    throw new Error("useCobrowse must be used within a CobrowseProvider");
  }
  return context;
}
