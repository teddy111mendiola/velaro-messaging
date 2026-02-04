import React, { useEffect, useState } from "react";
import { ScreenSizeContext } from "@/context/ScreenSizeContext";

interface Props {
  children: React.ReactNode;
}

export default function ParentScreenSizeProvider(props: Props) {
  const [width, setWidth] = useState(
    window.document.documentElement.clientWidth
  );
  const [height, setHeight] = useState(
    window.document.documentElement.clientHeight
  );

  useEffect(() => {
    function updateScreenSize() {
      setWidth(window.document.documentElement.clientWidth);
      setHeight(window.document.documentElement.clientHeight);
    }
    window.addEventListener("resize", updateScreenSize);
    return () => {
      window.removeEventListener("resize", updateScreenSize);
    };
  }, []);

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
