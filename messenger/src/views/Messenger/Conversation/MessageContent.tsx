import React, { useState } from "react";
import SafeMarkdown from "@/components/SafeMarkdown";
import { Message, StyleConfig } from "@/types";
import { useDisplayLanguage } from "@/providers/DisplayLanguageProvider";
import { TranslationService } from "@/services/TranslationService";
import useApi from "@/hooks/useApi";
import { getContrastedColor } from "@/util";

interface MessageContentProps {
  message: Message;
  isContact: boolean;
  styleConfig: StyleConfig;
}

export default function MessageContent({ message, isContact, styleConfig }: MessageContentProps) {
  const { translateMode, showBothLanguages } = useDisplayLanguage();

  // Show original + translation mode (when checkbox is enabled)
  if ((translateMode === 'original-translation' || showBothLanguages) && message.originalText) {
    return (
      <div className="whitespace-pre-wrap break-words text-sm font-rubik font-normal">
        {/* Original text first */}
        <div>
          <SafeMarkdown text={message.originalText} />
        </div>

        {/* Translated text with divider */}
        <div
          className="mt-2 pt-2 border-t opacity-75 text-xs"
          style={{
            borderColor: isContact
              ? (styleConfig.useContrastedColorBody
                  ? getContrastedColor(styleConfig.backgroundColor)
                  : styleConfig.bodyTextColor)
              : '#cbd5e1'
          }}
        >
          <div className="mb-1 font-semibold">Translation:</div>
          <SafeMarkdown text={message.text} />
        </div>
      </div>
    );
  }

  // Default: Always show translated text in browser/selected language
  return (
    <div className="whitespace-pre-wrap break-words text-sm font-rubik font-normal">
      <SafeMarkdown text={message.text} />
    </div>
  );
}
