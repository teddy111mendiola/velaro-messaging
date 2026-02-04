import React, { useCallback, useEffect, useRef, useState } from "react";
import { FrameParentContext } from "@/context/FrameParentContext";
import { ChatWindow, LanguageConfig, StyleConfig } from "@/types";
import Postmate from "@barrman/postmate";

interface Props {
  children: React.ReactNode;
  onUpdateChatWindow: (chatWindow: ChatWindow) => void;
  onUpdatePreview(preview: string): void;
  onUpdateAiConfigId(id: string): void;
}

export default function PreviewParentProvider(props: Props) {
  const [frameParent, setFrameParent] = useState<Postmate.ChildAPI>();
  const el = useRef<HTMLDivElement>(null);

  const handShakeModel = React.useRef({
    updatePreview(preview: string) {
      props.onUpdatePreview(preview);
    },
    updateChatWindow(chatWindow: ChatWindow) {
      props.onUpdateChatWindow(chatWindow);
    },
    updateAiConfigId(id: string) {
      props.onUpdateAiConfigId(id);
    }
  });

  // const updateParentSize = useCallback(
  //   (height: number, width: number) => {
  //     console.log("UPDATE SIZE", height);
  //     frameParent?.emit("update_size", {
  //       height: `${height}px`,
  //       width: `${width}px`
  //     });
  //   },
  //   [frameParent]
  // );

  // useEffect(() => {
  //   if (el.current) {
  //     updateParentSize(el.current.scrollHeight, el.current.scrollWidth);
  //   }
  // });

  React.useEffect(() => {
    async function initHandshake() {
      const parent = await new Postmate.Model(handShakeModel.current);
      setFrameParent(parent);
    }

    initHandshake();
  }, []);

  /**
   * manage the size of the iframe container
   */

  return (
    <FrameParentContext.Provider value={{ frameParent: frameParent }}>
      <div className="h-full" ref={el}>
        {props.children}
      </div>
    </FrameParentContext.Provider>
  );
}
