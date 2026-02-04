import React, { useState } from "react";
import { ThumbsUp, ThumbsDown } from "@velaro/velaro-component-lib";
import useApi from "@/hooks/useApi";

type ThumbType = "positive" | "negative";

interface Props {
  messageId?: number;
  currentThumb?: ThumbType | null;
}

export default function ThumbsMenu(props: Props) {
  const [selectedThumb, setSelectedThumb] = useState<ThumbType | null>(
    props.currentThumb || null
  );
  const api = useApi();

  async function handleThumbSelect(type: ThumbType) {
    setSelectedThumb(type);
    const messageId = props.messageId || 0;
    const sentimentType = type === "positive" ? "positive" : "negative";
    console.log(`Thumb selected: ${type.valueOf()}`);
    console.log(`Message ID: ${props.messageId}`);
    const response = await api.messaging.post("Messenger/Sentiment", {
      messageId,
      sentimentType
    });
  }

  return (
    <div className="w-[44px] h-[18px] mt-2 text-slate-gray-400">
      <button
        onClick={() => handleThumbSelect("positive")}
        //disabled={selectedThumb !== null}
        className="disabled:opacity-50"
      >
        <ThumbsUp
          className={`w-[18px] h-[18px] mr-[5px] hover:text-success-green-500 ${
            selectedThumb === "positive" ? "text-success-green-500" : ""
          }`}
        />
      </button>
      <button
        onClick={() => handleThumbSelect("negative")}
        //disabled={selectedThumb !== null}
        className="disabled:opacity-50"
      >
        <ThumbsDown
          className={`w-[18px] h-[18px] hover:text-crimson-red-500 ${
            selectedThumb === "negative" ? "text-crimson-red-500" : ""
          }`}
        />
      </button>
    </div>
  );
}
