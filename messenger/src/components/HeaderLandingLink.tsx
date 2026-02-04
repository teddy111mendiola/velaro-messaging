import useChatWindow from "@/hooks/useChatWindow";
import { getContrastedColor } from "@/util";
import { IconArrowLeft } from "@velaro/velaro-component-lib";
import React from "react";
import { Link } from "react-router-dom";

export default function HeaderLandingLink() {
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  return (
    <Link
      to="/landing"
      className="flex justify-center items-center h-10 w-10 text-center rounded"
      style={{
        color: styleConfig.useContrastedColorHeader
          ? getContrastedColor(styleConfig.backgroundColor)
          : styleConfig.headerTextColor
      }}
    >
      <IconArrowLeft />
    </Link>
  );
}
