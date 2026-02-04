import React from "react";
import useAgentCobrowse from "@/hooks/useCobrowse";

interface CobrowseInfoBarProps {
  conversationId: number;
  className?: string;
}

export default function CobrowseInfoBar({
  conversationId,
  className
}: CobrowseInfoBarProps) {
  const { stopCobrowse, isRecording } = useAgentCobrowse();

  const handleStopSharing = () => {
    stopCobrowse(conversationId);
  };

  if (!isRecording) return null;

  return (
    <div
      className={`flex items-center justify-between bg-blue-100 border border-blue-300 rounded-md p-3 text-sm ${
        className || ""
      }`}
    >
      <span className="text-blue-800">
        You are currently viewing a visitors screen.
      </span>
      <button
        onClick={handleStopSharing}
        className="text-blue-600 hover:text-blue-800 underline font-medium"
      >
        Stop viewing
      </button>
    </div>
  );
}
