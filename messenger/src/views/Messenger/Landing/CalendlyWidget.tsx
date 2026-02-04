import useChatWindow from "@/hooks/useChatWindow";
import IconArrowCircleRight from "@/icons/IconArrowCircleRight";
import React from "react";
import { Link } from "react-router-dom";

export default function CalendlyWidget() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;
  return (
    <div>
      <div className="calendly-widget border border-slate-gray-300 m-5 p-4 flex rounded-xl bg-white">
        <Link className="flex w-full no-underline" to={`/calendly`}>
          <div className="flex flex-col w-3/4 cursor-pointer">
            <div className="font-medium text-sm">
              {languageConfig.calendlyTitle}
            </div>
            <div className="text-sm text-slate-gray-500 font-rubik pt-1">
              {languageConfig.calendlySubTitle}
            </div>
          </div>
          <div className="flex flex-col ml-auto justify-center">
            <div className="ml-auto">
              <IconArrowCircleRight className="hover:fill-cornflower-blue-500 fill-slate-gray-400" />
            </div>
          </div>
        </Link>
      </div>
    </div>
  );
}
