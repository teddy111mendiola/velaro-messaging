import React, { useMemo } from "react";
import useCobrowse from "@/hooks/useCobrowse";
import { CobrowseState } from "@/types";
import IconClipboardList from "@/icons/IconClipboardList";

interface CobrowseButtonProps {
  conversationId: number;
  cobrowseState?: CobrowseState | null;
  cobrowseSessionId?: string | null;
  disabled?: boolean;
  className?: string;
}

export default function CobrowseButton({ 
  conversationId, 
  cobrowseState, 
  cobrowseSessionId,
  disabled,
  className 
}: CobrowseButtonProps) {
  const { startCobrowse, stopCobrowse, joinCobrowseSession } = useCobrowse();

  const isActive = cobrowseState === "Recording";
  const isPending = cobrowseState === "Pending";
  
  const handleClick = () => {
    if (isActive || isPending) {
      stopCobrowse(conversationId);
    } else {
      startCobrowse(conversationId);
    }
  };

  const buttonText = useMemo(() => {
    if (isPending) return "Cancel Request";
    if (isActive) return "Stop Sharing";
    return "Request Screen Share";
  }, [isPending, isActive]);

  const buttonColor = useMemo(() => {
    if (isActive) return "bg-red-500 hover:bg-red-600 text-white";
    if (isPending) return "bg-yellow-500 hover:bg-yellow-600 text-white";
    return "bg-blue-500 hover:bg-blue-600 text-white";
  }, [isActive, isPending]);

  if (isActive && cobrowseSessionId) {
    return (
      <div className={`flex ${className || ""}`}>
        <button
          onClick={() => joinCobrowseSession(cobrowseSessionId)}
          disabled={disabled}
          className="flex items-center space-x-2 px-3 py-2 rounded-l-md text-sm font-medium transition-colors bg-green-500 hover:bg-green-600 text-white"
          title="View Screen Share"
        >
          <IconClipboardList className="w-4 h-4" />
          <span>View</span>
        </button>
        <button
          onClick={handleClick}
          disabled={disabled}
          className="flex items-center px-2 py-2 rounded-r-md text-sm font-medium transition-colors bg-red-500 hover:bg-red-600 text-white border-l border-red-600"
          title="Stop Screen Share"
        >
          <span>Stop</span>
        </button>
      </div>
    );
  }

  return (
    <button
      onClick={handleClick}
      disabled={disabled}
      className={`
        flex items-center space-x-2 px-3 py-2 rounded-md text-sm font-medium transition-colors
        ${buttonColor}
        ${disabled ? "opacity-50 cursor-not-allowed" : ""}
        ${className || ""}
      `}
      title={buttonText}
    >
      <IconClipboardList className="w-4 h-4" />
      <span>{buttonText}</span>
    </button>
  );
}