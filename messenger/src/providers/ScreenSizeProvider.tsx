import React, { useEffect, useState } from "react";
import { ScreenSizeContext } from "@/context/ScreenSizeContext";
import useMessenger from "@/hooks/useMessenger";

interface Props {
  children: React.ReactNode;
}

//keeps track of the size of the parent window
export default function ScreenSizeProvider(props: Props) {
  const [width, setWidth] = useState(0);
  const [height, setHeight] = useState(0);
  const { sendMessage, addListener, removeListener } = useMessenger();

  useEffect(() => {
    const onMessage = (event: MessageEvent) => {
      if (event.data.message === "screenSize") {
        setWidth(event.data.screenWidth);
        setHeight(event.data.screenHeight);
      }
    };
    addListener(onMessage);
    return () => removeListener(onMessage);
  }, [addListener, removeListener, sendMessage]);

  useEffect(() => {
    sendMessage({ message: "getScreenSize" });
  }, [sendMessage]);

  return (
    <ScreenSizeContext.Provider
      value={{
        width,
        height
      }}
    >
      {props.children}
    </ScreenSizeContext.Provider>
  );
}
