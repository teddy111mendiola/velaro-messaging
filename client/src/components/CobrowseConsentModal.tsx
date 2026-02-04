import React from "react";
import useAgentCobrowse from "@/hooks/useCobrowse";
import { CobrowseState } from "@/types";

interface CobrowseConsentModalProps {
  conversationId: number;
  cobrowseState: CobrowseState | null;
  sessionId?: string;
  rootUrl?: string;
}

export default function CobrowseConsentModal({
  conversationId,
  cobrowseState,
  sessionId,
  rootUrl
}: CobrowseConsentModalProps) {
  const { acceptCobrowse, declineCobrowse, initCobrowseScript } =
    useAgentCobrowse();

  const handleAccept = async () => {
    try {
      // Initialize the cobrowse script first if we have the URL
      if (rootUrl) {
        await initCobrowseScript(`${rootUrl}/dist/cobrowse.js`);
      }

      // Accept the request
      await acceptCobrowse(conversationId);
    } catch (error) {
      console.error("Error accepting cobrowse:", error);
    }
  };

  const handleDecline = () => {
    declineCobrowse(conversationId);
  };

  // Only show modal when cobrowse is pending
  if (cobrowseState !== "Pending") return null;

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl p-6 max-w-md w-full mx-4">
        <div className="text-center">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">
            Screen Sharing Request
          </h3>
          <p className="text-gray-600 mb-6">
            An agent would like to view your screen to help assist you. This
            will allow them to see what you see on your browser.
          </p>
          <p className="text-sm text-gray-500 mb-6">
            You can stop screen sharing at any time.
          </p>
          <div className="flex space-x-3 justify-center">
            <button
              onClick={handleDecline}
              className="px-4 py-2 text-sm font-medium text-gray-700 bg-gray-200 border border-gray-300 rounded-md hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-gray-500"
            >
              Decline
            </button>
            <button
              onClick={handleAccept}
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
