import React from "react";
import { FrameVisibility } from "@/types";
import { getContrastedColor } from "@/util";
import IconLauncherOpened from "@/icons/IconLauncherOpened";
import IconLauncherClosed from "@/icons/IconLauncherClosed";
import IconLauncherBackground from "@/icons/IconLauncherBackground";
import useMobileMode from "@/hooks/useMobileMode";
import useChatWindow from "@/hooks/useChatWindow";
interface Props {
  frameVisibility: FrameVisibility;
  onClick(): void;
}

export default function Launcher(props: Props) {
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  const { mobileMode: isMobileMode } = useMobileMode();

  let iconClassName =
    "transition h-16 w-16 rounded-full focus:outline-none outline-none duration-300";
  if (props.frameVisibility === "maximized" && !isMobileMode) {
    iconClassName =
      "transition h-16 w-16 rounded-full focus:outline-none outline-none rotate-[135deg] duration-300";
  }
  if (props.frameVisibility === "maximized" && isMobileMode) {
    iconClassName = "hidden";
  }
  return (
    <div>
      <button
        className={iconClassName}
        style={{ animationDuration: "900ms" }}
        onClick={() => {
          props.onClick();
        }}
      >
        {/* <div
          className="animated fade-in"
          style={{ animationDuration: "900ms" }}
        ></div> */}
        <IconLauncherBackground
          style={{
            color: getContrastedColor(styleConfig.backgroundColor),
            background: styleConfig.backgroundColor
          }}
        >
          {props.frameVisibility === "maximized" && <IconLauncherOpened />}
          {props.frameVisibility === "minimized" && (
            <IconLauncherClosed
              style={{ background: styleConfig.backgroundColor }}
            />
          )}
        </IconLauncherBackground>
      </button>
    </div>
  );
}
