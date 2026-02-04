import React, { useMemo, useState, useRef, useEffect } from "react";
import { createPortal } from "react-dom";
import {
  CONVERSATION_SOURCE,
  ConversationBase,
  conversationSources
} from "@/types";
import useProfile from "@/hooks/useProfile";
import useTranslations from "@/hooks/useTranslations";
import { FileCheck02, Share03, Tooltip } from "@velaro/velaro-component-lib";
import IconStop from "@/icons/IconStop";
import IconTeamAgentAvailability from "@/icons/IconTeamAgentAvailability";
import AgentAvailabilityPopover from "./AgentAvailabilityPopover";
import ResolveConversationModal from "./ResolveConversationModal";
import ChatAssignmentModal from "./ChatAssignmentModal";
import IconMessageCheckSquare from "@/icons/IconMessageCheckSquare";
import IconAgent from "@/icons/IconAgent";
import IconTranslate from "@/icons/IconTranslate";
import ExportTranscriptPanel from "./Transcripts/ExportTranscriptPanel";
import CobrowseButton from "@/components/CobrowseButton";
import useSubscriptions from "@/hooks/useSubscriptions";
import useTranslateMode from "@/hooks/useTranslateMode";
import useApi from "@/hooks/useApi";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

interface Props {
  conversation: ConversationBase;
}

interface LanguageModel {
  label: string;
  value: string;
}

export default function ConversationHeader({ conversation }: Props) {
  const [showResolveModal, setShowResolveModal] = React.useState(false);
  const [showAssignmentModal, setShowAssignmentModal] = React.useState(false);
  const { profile } = useProfile();
  const translation = useTranslations();
  const [showAvailabilityPopover, setShowAvailabilityPopover] = useState(false);
  const [showTranscriptPanel, setShowTranscriptPanel] = useState(false);
  const [showTranslateMenu, setShowTranslateMenu] = useState(false);
  const { subscription, loading } = useSubscriptions();
  const { translateMode, setTranslateMode } = useTranslateMode();
  const api = useApi();
  const toastAlert = useToastAlert();
  const [languages, setLanguages] = useState<LanguageModel[]>([]);
  const [loadingLanguages, setLoadingLanguages] = useState(false);
  const [visitorLanguage, setVisitorLanguage] = useState<string>(conversation.contact.language || '');
  const [updatingVisitorLanguage, setUpdatingVisitorLanguage] = useState(false);
  const translateButtonRef = useRef<HTMLDivElement>(null);
  const [menuPosition, setMenuPosition] = useState({ top: 0, left: 0 });

  const translationsEnabled = true;

  // Update menu position when it opens
  useEffect(() => {
    if (showTranslateMenu && translateButtonRef.current) {
      const rect = translateButtonRef.current.getBoundingClientRect();
      setMenuPosition({
        top: rect.bottom + 8,
        left: rect.right - 256 // 256 = w-64 (16rem)
      });
    }
  }, [showTranslateMenu]);

  // Load available languages when translation menu opens
  React.useEffect(() => {
    if (showTranslateMenu && languages.length === 0 && !loadingLanguages) {
      setLoadingLanguages(true);
      api.messaging.get("Language")
        .then(response => response.json())
        .then(data => {
          setLanguages(data);
          setLoadingLanguages(false);
        })
        .catch(error => {
          console.error('Failed to load languages:', error);
          setLoadingLanguages(false);
        });
    }
  }, [showTranslateMenu, languages.length, loadingLanguages, api.messaging]);

  const translateModeLabel = useMemo(() => {
    switch (translateMode) {
      case "off":
        return "Off";
      case "auto":
        return "Auto";
      case "original-translation":
        return "Both";
      default:
        return "Off";
    }
  }, [translateMode]);

  const assignedUser = useMemo(() => {
    if (conversation.assignedUser) {
      let n =
        conversation.assignedUser.name ?? conversation.assignedUser.userName;

      if (conversation.assignedUserId == profile.id) {
        n = translation.key("me");
      }
      //Hardcoded for now due to translations not being setup for the component library, but this should be a translation key
      return `Assigned to ${n}`;
    } else if (conversation.assignedBotName) {
      return `Assigned to ${conversation.assignedBotName}`;
    } else {
      return translation.key("unassigned");
    }
  }, [
    conversation.assignedUser,
    conversation.assignedBotName,
    conversation.assignedUserId,
    profile.id,
    translation
  ]);

  const showCloseButton =
    conversation.status == "Open" &&
    (!conversation.assignedUserId ||
      conversation.assignedUserId == profile.id ||
      profile.roles?.includes("Administrator"));

  // Close translate menu when clicking outside
  React.useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      const target = event.target as HTMLElement;
      if (showTranslateMenu && !target.closest('.translate-menu-container')) {
        setShowTranslateMenu(false);
      }
    };

    if (showTranslateMenu) {
      document.addEventListener('mousedown', handleClickOutside);
      return () => document.removeEventListener('mousedown', handleClickOutside);
    }
  }, [showTranslateMenu]);

  return (
    <>
      <div className="flex items-center p-5 relative h-20 border-b">
        <div className="">
          <div className="text-lg font-medium text-slate-800">
            {conversation.contact.name || conversation.contact.fallbackName}
          </div>
          <div className="text-xs text-slate-gray-600">{assignedUser}</div>
        </div>
        <div className="ml-auto flex items-center text-slate-500 gap-4">
          {showCloseButton && (
            <div className="relative z-20 pointer-events-auto">
              <Tooltip text="Mark as resolved" direction="bottom" offset="10px">
                <div onClick={() => setShowResolveModal(true)}>
                  <IconMessageCheckSquare className="hover:text-cornflower-blue-500 hover: cursor-pointer" />
                </div>
              </Tooltip>
            </div>
          )}
          {translationsEnabled && (
            <div className="relative z-20 pointer-events-auto translate-menu-container" ref={translateButtonRef}>
              <Tooltip text={`Translate: ${translateModeLabel}`} direction="bottom" offset="10px">
                <div
                  onClick={() => setShowTranslateMenu(!showTranslateMenu)}
                  className={`hover:text-cornflower-blue-500 hover:cursor-pointer ${translateMode !== 'off' ? 'text-cornflower-blue-500' : ''}`}
                >
                  <IconTranslate />
                </div>
              </Tooltip>
              {showTranslateMenu && createPortal(
                <div
                  className="fixed bg-white rounded-lg shadow-lg border border-slate-200 py-2 w-64 z-[9999] translate-menu-container"
                  style={{ top: menuPosition.top, left: menuPosition.left }}
                >
                  <div className="px-3 py-2 text-xs font-semibold text-slate-600 border-b border-slate-200">
                    Translation Mode
                  </div>
                  <button
                    onClick={() => {
                      setTranslateMode("off");
                      setShowTranslateMenu(false);
                    }}
                    className={`w-full text-left px-4 py-2 text-sm hover:bg-slate-50 ${translateMode === 'off' ? 'bg-cornflower-blue-50 text-cornflower-blue-700' : 'text-slate-700'}`}
                  >
                    <div className="font-medium">Off</div>
                    <div className="text-xs text-slate-500">Show original messages only</div>
                  </button>
                  <button
                    onClick={() => {
                      setTranslateMode("auto");
                      setShowTranslateMenu(false);
                    }}
                    className={`w-full text-left px-4 py-2 text-sm hover:bg-slate-50 ${translateMode === 'auto' ? 'bg-cornflower-blue-50 text-cornflower-blue-700' : 'text-slate-700'}`}
                  >
                    <div className="font-medium">Auto-translate</div>
                    <div className="text-xs text-slate-500">Show translated messages only</div>
                  </button>
                  <button
                    onClick={() => {
                      setTranslateMode("original-translation");
                      setShowTranslateMenu(false);
                    }}
                    className={`w-full text-left px-4 py-2 text-sm hover:bg-slate-50 ${translateMode === 'original-translation' ? 'bg-cornflower-blue-50 text-cornflower-blue-700' : 'text-slate-700'}`}
                  >
                    <div className="font-medium">Original + Translation</div>
                    <div className="text-xs text-slate-500">Show both original and translated</div>
                  </button>

                  <div className="px-3 py-2 text-xs font-semibold text-slate-600 border-t border-slate-200 mt-2">
                    Visitor Language
                  </div>
                  <div className="px-4 py-2">
                    <select
                      className="w-full px-3 py-2 text-sm border border-slate-300 rounded-md focus:outline-none focus:ring-2 focus:ring-cornflower-blue-500 focus:border-cornflower-blue-500"
                      value={visitorLanguage}
                      onChange={async (e) => {
                        const value = e.target.value;
                        const selectedLang = languages.find(l => l.value === value);

                        if (!value) return;

                        setUpdatingVisitorLanguage(true);
                        try {
                          const response = await api.messaging.put(
                            `Contacts/${conversation.contact.id}/language`,
                            { language: value }
                          );

                          if (response.ok) {
                            setVisitorLanguage(value);
                            toastAlert.displayToast(
                              Severity.Success,
                              `Visitor language changed to ${selectedLang?.label || value}`
                            );
                          } else {
                            toastAlert.displayToast(
                              Severity.Error,
                              'Failed to update visitor language'
                            );
                          }
                        } catch (error) {
                          console.error('Failed to update visitor language:', error);
                          toastAlert.displayToast(
                            Severity.Error,
                            'Failed to update visitor language'
                          );
                        } finally {
                          setUpdatingVisitorLanguage(false);
                          setTimeout(() => setShowTranslateMenu(false), 300);
                        }
                      }}
                      disabled={loadingLanguages || updatingVisitorLanguage}
                    >
                      <option value="">
                        Select Language
                      </option>
                      {languages.map((lang) => (
                        <option key={lang.value} value={lang.value}>
                          {lang.label}
                        </option>
                      ))}
                    </select>
                    <div className="text-xs text-slate-500 mt-2">
                      {visitorLanguage ? (
                        <span className="text-cornflower-blue-600">
                          Messages will be translated to {languages.find(l => l.value === visitorLanguage)?.label || visitorLanguage}
                        </span>
                      ) : (
                        <span>No language set - auto-detection enabled</span>
                      )}
                    </div>
                  </div>
                </div>,
                document.body
              )}
            </div>
          )}
          <div className="relative z-20 pointer-events-auto">
            <Tooltip text="Reassign Chat" direction="bottom" offset="10px">
              <div onClick={() => setShowAssignmentModal(true)}>
                <IconAgent className="hover:text-cornflower-blue-500 hover:cursor-pointer" />
              </div>
            </Tooltip>
          </div>
          <div className="relative z-20 pointer-events-auto">
            <Tooltip text="Send transcript" direction="bottom" offset="10px">
              <div
                className="hover:text-cornflower-blue-500 hover:cursor-pointer"
                onClick={() => setShowTranscriptPanel(!showTranscriptPanel)}
              >
                <FileCheck02 />
              </div>
            </Tooltip>
            {showTranscriptPanel && (
              <ExportTranscriptPanel
                conversationId={conversation.id}
                contactId={conversation.contact.id}
                onClose={() => setShowTranscriptPanel(false)}
              />
            )}
          </div>
          {/* <div className="hover:text-cornflower-blue-500 hover:cursor-pointer">
            <IconStop />
          </div> */}

          <div className="relative z-20 pointer-events-auto">
            <Tooltip text="Team availability" direction="bottom" offset="10px">
              <div
                className="hover:text-cornflower-blue-500 hover:cursor-pointer"
                onClick={() =>
                  setShowAvailabilityPopover(!showAvailabilityPopover)
                }
              >
                <IconTeamAgentAvailability />
              </div>
            </Tooltip>
          </div>
          {showAvailabilityPopover && (
            <AgentAvailabilityPopover
              conversation={conversation}
              onClose={() =>
                setShowAvailabilityPopover(!showAvailabilityPopover)
              }
            />
          )}

          <div className="relative z-20 pointer-events-auto">
            <Tooltip text="Open in new tab" direction="bottom" offset="10px">
              <div
                className="hover:text-cornflower-blue-500 hover:cursor-pointer"
                onClick={() => {
                  window.open(`/conversations/${conversation.id}`, "_blank");
                }}
              >
                <Share03 />
              </div>
            </Tooltip>
          </div>
          {subscription &&
            subscription.enableCoBrowse &&
            conversation.source === CONVERSATION_SOURCE.WEB && (
              <div className="relative z-20 pointer-events-auto">
                <CobrowseButton
                  conversationId={conversation.id}
                  cobrowseState={conversation.cobrowseState}
                  cobrowseSessionId={conversation.cobrowseSessionId}
                  className="hover:text-cornflower-blue-500"
                />
              </div>
            )}
        </div>
      </div>
      {showResolveModal && (
        <ResolveConversationModal
          conversation={conversation}
          onClose={() => setShowResolveModal(false)}
        />
      )}
      {showAssignmentModal && (
        <ChatAssignmentModal
          conversation={conversation}
          onClose={() => setShowAssignmentModal(false)}
        />
      )}
    </>
  );
}
