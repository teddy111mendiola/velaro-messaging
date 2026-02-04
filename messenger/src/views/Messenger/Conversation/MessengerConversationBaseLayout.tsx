import DefaultFooter from "@/components/DefaultFooterContent";
import React from "react";
import useVisitorCobrowse from "@/hooks/useCobrowse";
import CobrowseConsentModal from "@/components/CobrowseConsentModal";
export default function MessengerConversationBaseLayout({
  children
}: {
  children: React.ReactNode;
}) {
  const cobrowse = useVisitorCobrowse();

  return (
    <div className="conversation h-full w-full flex flex-col text-slate-gray-600 bg-slate-gray-100">
      {/* todo: move header here eventually */}
      {children}
      <DefaultFooter />

      <CobrowseConsentModal
        show={cobrowse.showConsentModal}
        sessionId={cobrowse.currentRequest?.sessionId}
        rootUrl={cobrowse.currentRequest?.rootUrl}
        onAccept={cobrowse.acceptCobrowse}
        onDecline={cobrowse.declineCobrowse}
      />
    </div>
  );
}
