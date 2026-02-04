import React, { useEffect, useMemo } from "react";
import useFrameVisibility from "../../hooks/useFrameVisibility";
import FrameVisibilityProvider from "../../providers/FrameVisibilityProvider";
import Launcher from "../Launcher";
import Messenger from "../Messenger";
import useScreenSize from "../../hooks/useScreenSize";
import MessengerProvider from "../../providers/MessengerProvider";
import useMobileMode from "../../hooks/useMobileMode";
import ScreenSizeProvider from "../../providers/ScreenSizeProvider";
import InvitationsProvider from "@/providers/InvitationsProvider";

//running in the iframe made by the parent page
export default function EmbeddedMessenger() {
  return (
    <FrameVisibilityProvider>
      <MessengerProvider>
        <ScreenSizeProvider>
          <InvitationsProvider>
            <EmbeddedContent />
          </InvitationsProvider>
        </ScreenSizeProvider>
      </MessengerProvider>
    </FrameVisibilityProvider>
  );
}

function EmbeddedContent() {
  const { frameVisibility, setFrameVisibility } = useFrameVisibility();
  const { width, height } = useScreenSize();
  const { mobileMode: isMobileMode } = useMobileMode();

  const padding = 128;

  const calculatedHeight = useMemo(() => {
    return Math.min(730, height - padding);
  }, [height]);

  if (frameVisibility === "hidden") {
    return null;
  }

  function renderMessenger() {
    if (frameVisibility !== "maximized") {
      return null;
    }
    if (isMobileMode) {
      return (
        <div
          style={{ width: `${width}px`, height: `${height}px` }}
          className={`overflow-hidden shadow-xl animated fade-in bg-slate-gray-100`}
        >
          <Messenger />
        </div>
      );
    }
    return (
      <div
        style={{ height: `${calculatedHeight}px` }}
        className={`overflow-hidden shadow-xl animated fade-in bg-slate-gray-100 m-3 mb-6 rounded-[32px] w-[370px] min-h-[300px]`}
      >
        <Messenger />
      </div>
    );
  }
  return (
    <div className="h-full flex flex-col overflow-hidden justify-end">
      {renderMessenger()}
      <div className={"flex flex-none mt-auto"}>
        <div className="ml-auto mr-3">
          <Launcher
            frameVisibility={frameVisibility}
            onClick={() => {
              frameVisibility === "minimized"
                ? setFrameVisibility("maximized")
                : setFrameVisibility("minimized");
            }}
          />
        </div>
      </div>
    </div>
  );
}
