import React, { useState } from "react";
import { Link, useParams } from "react-router-dom";
import LoadingSpinner from "@velaro/velaro-shared/src/components/LoadingSpinner";
import useConversation from "@/hooks/useConversation";
import useUnreadMessages from "@/hooks/useUnreadMessages";
import useNotification from "@/hooks/useNotification";
import ConversationHeader from "./ConversationHeader";
import ConversationsContainer from "./ConversationsContainer";
import RightAside from "./RightAside/RightAside";
import useIsMobile from "@/hooks/useIsMobile";
import CallView from "./Calls/CallView";
import useTranscript from "@/hooks/useTranscript";
import CobrowseInfoBar from "@/components/CobrowseInfoBar";
import DisplayLanguageProvider from "@/providers/DisplayLanguageProvider";

export default function ConversationDetail() {
  const { conversationBaseId } = useParams<{ conversationBaseId: string }>();

  const { conversation, conversationLoading, dispatch } = useConversation(
    parseInt(conversationBaseId!)
  );

  const [showRightAside, setShowRightAside] = useState(false);

  const isMobile = useIsMobile();

  const unreadMessages = useUnreadMessages();
  const notification = useNotification();

  React.useEffect(() => {
    unreadMessages.setCurrentconversationBaseId(parseInt(conversationBaseId!));
    notification.setCurrentconversationBaseId(parseInt(conversationBaseId!));

    return () => {
      unreadMessages.setCurrentconversationBaseId(undefined);
      notification.setCurrentconversationBaseId(undefined);
    };
  }, [conversationBaseId, notification, unreadMessages]);

  if (conversationLoading) {
    return (
      <div className="flex h-screen justify-center items-center">
        <LoadingSpinner />
      </div>
    );
  }

  if (!conversation || !conversation.id) {
    return (
      <div className="flex h-screen justify-center items-center">
        <div className="text-2xl font-bold text-center">
          Conversation not found
        </div>
      </div>
    );
  }

  function renderConversationsContainer() {
    if (isMobile && showRightAside) {
      return <div></div>;
    } else {
      return (
        <DisplayLanguageProvider>
          <div className="conversation-container h-full w-full shrink-[1] min-w-0">
            <div className="h-full flex flex-col dark:bg-stone-300 relative">
              <div className="conversation-header-wrapper flex-none bg-white dark:bg-stone-300 dark:text-white z-10">
                <ConversationHeader conversation={conversation} />
              </div>
              {conversation.type === "Call" ? (
                <CallView call={conversation} />
              ) : (
                <div className="message-list-wrapper flex-1 overflow-y-auto relative">
                  <CobrowseInfoBar
                    conversationId={conversation.id}
                    className="absolute top-3 left-5 right-5 z-20 mr-[2px]"
                  />
                  <ConversationsContainer
                    conversation={conversation}
                    updateTopic={(t) =>
                      dispatch({ type: "UPDATE_TOPIC", topic: t })
                    }
                  />
                </div>
              )}
            </div>
          </div>
        </DisplayLanguageProvider>
      );
    }
  }

  function renderRightAside() {
    if (isMobile && !showRightAside) {
      return <div></div>;
    } else {
      return (
        <RightAside
          conversation={conversation}
          updateConversation={(c) => {
            dispatch({
              type: "SET_CONVERSATION",
              conversation: c
            });
          }}
        />
      );
    }
  }

  function renderDetailsText() {
    if (showRightAside) {
      return "Return to Conversation";
    }
    return "Conversation Details";
  }

  function handleAcceptCall() {}

  return (
    <div className="flex flex-col h-full text-sm">
      {/* mobile nav */}
      {isMobile && (
        <div className="flex items-center flex-none bg-white shadow h-12 px-4">
          <Link
            to="/conversations"
            className="h-12 w-8 flex items-center justify-center"
          >
            <i className="fa fa-angle-left"></i>
          </Link>
          <div className="font-semibold">{conversation.contact.name}</div>
          <div className="flex items-center ml-auto gap-2">
            <button
              className="h-12"
              onClick={() => {
                setShowRightAside(!showRightAside);
              }}
            >
              {renderDetailsText()}
            </button>
          </div>
        </div>
      )}
      <div className="conversation-detail flex-1 flex overflow-hidden bg-slate-gray-50">
        {/* conversation container */}
        {renderConversationsContainer()}
        {/* right aside container */}
        {renderRightAside()}
      </div>
    </div>
  );
}
