import React from "react";

interface CobrowseInfoBarProps {
  show: boolean;
  onStopSharing: () => void;
  className?: string;
}

export default function CobrowseInfoBar({ show, onStopSharing, className }: CobrowseInfoBarProps) {
  if (!show) return null;

  return (
    <div className={`flex items-center justify-between bg-blue-100 border border-blue-300 rounded-md p-3 text-sm ${className || ""}`}>
      <div className="flex items-center">
        <svg 
          className="w-4 h-4 text-blue-600 mr-2" 
          fill="none" 
          viewBox="0 0 24 24" 
          stroke="currentColor"
        >
          <path 
            strokeLinecap="round" 
            strokeLinejoin="round" 
            strokeWidth={2} 
            d="M15 10l4.553-2.276A1 1 0 0121 8.618v6.764a1 1 0 01-1.447.894L15 14M5 18h8a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z" 
          />
        </svg>
        <span className="text-blue-800">You are currently sharing your screen with an agent.</span>
      </div>
      <button
        onClick={onStopSharing}
        className="text-blue-600 hover:text-blue-800 underline font-medium text-sm"
      >
        Stop sharing
      </button>
    </div>
  );
}