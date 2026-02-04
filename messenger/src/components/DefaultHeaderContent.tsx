import useChatWindow from "@/hooks/useChatWindow";
import { getContrastedColor } from "@/util";
import React from "react";

export default function DefaultHeaderContent() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;
  const styleConfig = chatWindow.styleConfig;
  return (
    <div className="flex items-center w-full">
      {/* todo: headerImageUrl */}
      {/* {styleConfig.headerImageUrl && (
        <div className="mr-4">
          <img src={styleConfig.headerImageUrl} alt="" className="h-12" />
        </div>
      )} */}
      <div>
        <div
          className="text-2xl font-semibold"
          style={{
            color: styleConfig.useContrastedColorHeader
              ? getContrastedColor(styleConfig.backgroundColor)
              : styleConfig.headerTextColor
          }}
        >
          {languageConfig.title}
        </div>
        <div className="text-sm">{languageConfig.subtitle}</div>
      </div>
    </div>
  );
}
