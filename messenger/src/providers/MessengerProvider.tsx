import React, { useCallback, useEffect, useState } from "react";
import { parseQueryString, getValidOrigin } from "@/util";
import { MessengerContext } from "@/context/MessengerContext";
import useMessageListeners from "@/hooks/useMessageListeners";
import useFrameVisibility from "@/hooks/useFrameVisibility";

interface Props {
  children: React.ReactNode;
}

const params = parseQueryString(window.location.search);
let parentOrigin = "*";

// Parse parent origin from href parameter
if (params.href) {
  const extractedOrigin = getValidOrigin(params.href);

  if (extractedOrigin) {
    parentOrigin = extractedOrigin;
    console.log('[MessengerProvider] Using parent origin:', parentOrigin);
  } else {
    console.warn('[MessengerProvider] Invalid href parameter, using wildcard:', params.href);
  }

  // Note: We DO allow same-origin scenarios (valid for testing/some deployments)
}

export default function MessengerProvider(props: Props) {
  const { addListener, removeListener } = useMessageListeners(parentOrigin);
  const { frameVisibility, setFrameVisibility } = useFrameVisibility();
  const sendMessage = useCallback((message: any) => {
    try {
      window.parent.postMessage(message, parentOrigin);
    } catch (error) {
      // Catch genuine errors (e.g., parent window closed)
      console.error('[MessengerProvider] Failed to send message to parent:', error);
    }
  }, []);

  //event listener for messages
  useEffect(() => {
    const onMessage = (event: MessageEvent) => {
      switch (event.data.message) {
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
  }, [addListener, removeListener, setFrameVisibility]);

  //keep parent update to date with iframe size
  useEffect(() => {
    // Send initial resize message on mount
    const postResize = () => {
      const height = document.body.scrollHeight;
      const width = document.body.scrollWidth;
      sendMessage({ message: "resize", width, height });
    };

    // Post a resize message whenever the content changes
    const observer = new ResizeObserver(postResize);
    observer.observe(document.body);

    // Clean up on unmount
    return () => {
      observer.disconnect();
    };
  }, [sendMessage]);

  //keep parent update to date with iframe visibility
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
