import React from "react";
import { CobrowseState } from "@/types";

interface CobrowseConsentModalProps {
  show: boolean;
  sessionId?: string;
  rootUrl?: string;
  onAccept: () => void;
  onDecline: () => void;
}

export default function CobrowseConsentModal({ 
  show,
  sessionId, 
  rootUrl,
  onAccept,
  onDecline
}: CobrowseConsentModalProps) {
  if (!show) return null;

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl p-6 max-w-md w-full mx-4">
        <div className="text-center">
          <div className="mb-4">
            <svg 
              className="mx-auto h-12 w-12 text-blue-600" 
              fill="none" 
              viewBox="0 0 24 24" 
              stroke="currentColor"
            >
              <path 
                strokeLinecap="round" 
                strokeLinejoin="round" 
                strokeWidth={1} 
                d="M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" 
              />
            </svg>
          </div>
          <h3 className="text-lg font-semibold text-gray-900 mb-4">
            Screen Sharing Request
          </h3>
          <p className="text-gray-600 mb-6">
            An agent would like to view your screen to help assist you. This will allow them to see what you see on your browser.
          </p>
          <p className="text-sm text-gray-500 mb-6">
            You can stop screen sharing at any time.
          </p>
          <div className="flex space-x-3 justify-center">
            <button
              onClick={onDecline}
              className="px-4 py-2 text-sm font-medium text-gray-700 bg-gray-200 border border-gray-300 rounded-md hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-gray-500"
            >
              Decline
            </button>
            <button
              onClick={onAccept}
              className="px-4 py-2 text-sm font-medium text-white bg-blue-600 border border-transparent rounded-md hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500"
            >
              Allow Screen Sharing
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}