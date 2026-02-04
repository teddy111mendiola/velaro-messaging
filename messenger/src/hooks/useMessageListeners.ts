import { useCallback, useEffect, useState } from "react";
import { MessageListener } from "@/types";

export default function useMessageListeners(validOrigin: string) {
  const [messageListeners, setMessageListeners] = useState<MessageListener[]>(
    []
  );

  const addListener = useCallback(
    (callback: MessageListener) => {
      setMessageListeners((prevListeners) => [...prevListeners, callback]);
    },
    [setMessageListeners]
  );

  const removeListener = useCallback(
    (callback: MessageListener) => {
      setMessageListeners((prevListeners) =>
        prevListeners.filter((listener) => listener !== callback)
      );
    },
    [setMessageListeners]
  );

  useEffect(() => {
    const onReceiveMessage = (message: MessageEvent) => {
      // If validOrigin is wildcard "*", accept all origins (fallback mode)
      // Otherwise, enforce strict origin checking
      if (validOrigin !== "*" && message.origin !== validOrigin) {
        return;
      }
      messageListeners.forEach((listener) => listener(message));
    };

    window.addEventListener("message", onReceiveMessage);
    return () => {
      window.removeEventListener("message", onReceiveMessage);
    };
  }, [messageListeners, validOrigin]);

  return { addListener, removeListener };
}
