import React, { useCallback, useEffect, useRef, useState } from "react";
import { MessengerContext } from "@/context/MessengerContext";
import useMessageListeners from "@/hooks/useMessageListeners";
import { buildQueryString, resolveMessengerOrigin } from "@/util";
import useMobileMode from "@/hooks/useMobileMode";
import useScreenSize from "@/hooks/useScreenSize";
import useFrameVisibility from "@/hooks/useFrameVisibility";

export interface Props {
  children: React.ReactNode;
}

export const mainFrameName = "velaro-messenger-frame";
export const config = (window as any).__velaro;

// Resolve messenger origin with validation and fallback
// This happens once at module load time
export const messengerOrigin = resolveMessengerOrigin(
  config?.messengerOrigin,
  import.meta.env.VITE_MESSENGER_HOST
);

export function ParentMessengerProvider(props: Props) {
  const [messengerFrame, setMessengerFrame] =
    useState<HTMLIFrameElement | null>(null);
  const { addListener, removeListener } = useMessageListeners(messengerOrigin);
  const { width, height } = useScreenSize();
  const { mobileMode: isMobileMode } = useMobileMode();
  const { frameVisibility, setFrameVisibility } = useFrameVisibility();
  const sendMessage = useCallback(
    (message: any) => {
      if (messengerFrame && messengerFrame.contentWindow) {
        // Extract actual origin from iframe src to handle cross-domain deployments
        // where messenger might be served from a different domain than configured
        // Falls back to pre-validated messengerOrigin if URL parsing fails
        let targetOrigin = messengerOrigin;
        if (messengerFrame.src) {
          try {
            targetOrigin = new URL(messengerFrame.src).origin;
          } catch {
            // URL parsing failed, use configured messengerOrigin
            console.warn('[ParentMessengerProvider] Could not parse iframe src, using configured origin');
          }
        }

        try {
          messengerFrame.contentWindow.postMessage(message, targetOrigin);
        } catch (error) {
          // Catch genuine errors (e.g., iframe removed from DOM)
          console.error('[ParentMessengerProvider] Failed to send message:', error);
        }
      }
    },
    [messengerFrame]
  );

  //create iframe
  useEffect(() => {
    const qs = buildQueryString({
      embed: 1,
      siteId: config.siteId,
      deploymentId: config.deploymentId,
      href: window.location.href
    });

    const exisitngContainer = document.getElementById(mainFrameName);
    if (exisitngContainer) {
      exisitngContainer.remove();
    }

    const frame = document.createElement("iframe");
    frame.id = mainFrameName;
    frame.name = mainFrameName;
    frame.src = `${messengerOrigin}/chat.html?${qs}`;
    frame.style.border = "none";
    frame.style.position = "fixed";
    frame.style.zIndex = "2147483647";
    document.body.appendChild(frame);
    setMessengerFrame(frame);
    return () => {
      document.removeChild(frame);
    };
  }, []);

  //position iframe
  useEffect(() => {
    if (!messengerFrame) {
      return;
    }
    if (isMobileMode && frameVisibility === "maximized") {
      messengerFrame.style.right = "0px";
      messengerFrame.style.bottom = "0px";
    } else {
      messengerFrame.style.right = "20px";
      messengerFrame.style.bottom = "20px";
    }
  }, [frameVisibility, isMobileMode, messengerFrame]);

  //event listener for messages
  useEffect(() => {
    const onMessage = (event: MessageEvent) => {
      switch (event.data.message) {
        case "resize":
          if (messengerFrame) {
            messengerFrame.width = `${event.data.width}px`;
            messengerFrame.height = `${event.data.height}px`;
          } else {
            console.error("messenger frame not found");
          }
          break;
        case "getScreenSize":
          sendMessage({
            message: "screenSize",
            screenWidth: width,
            screenHeight: height
          });
          break;
        case "visibility_changed":
          setFrameVisibility(event.data.frameVisibility);
          break;
        default:
          break;
      }
    };
    addListener(onMessage);
    return () => {
      removeListener(onMessage);
    };
  }, [
    addListener,
    height,
    messengerFrame,
    removeListener,
    sendMessage,
    setFrameVisibility,
    width
  ]);

  //keep child up to date with screen size
  useEffect(() => {
    sendMessage({
      message: "screenSize",
      screenWidth: width,
      screenHeight: height
    });
  }, [height, sendMessage, width]);

  //keep child up to date with frame visibility
  useEffect(() => {
    sendMessage({
      message: "visibility_changed",
      frameVisibility
    });
  }, [frameVisibility, sendMessage]);

  return (
    <MessengerContext.Provider
      value={{
        sendMessage,
        addListener,
        removeListener
      }}
    >
      {props.children}
    </MessengerContext.Provider>
  );
}
