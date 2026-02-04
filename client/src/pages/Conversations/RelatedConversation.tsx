import React, { useEffect, useLayoutEffect, useMemo } from "react";
import RelatedConversationMessages from "./RelatedConversationMessages";
import ConversationPanelHeader from "./ConversationPanelHeader";
import useApi from "@/hooks/useApi";
import { ConversationBase } from "@/types";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";
import useRelatedMessages from "@/hooks/useRelatedMessages";
import ChatUpdateMessageGroup from "./ChatUpdateMessageGroup";
import { UpdateStatus } from "./ChatUpdateMessageGroup";
import EndConversationSeparator from "./EndConversationSeparator";
import { LoadingSpinner } from "@velaro/velaro-component-lib";
import useTranscript from "@/hooks/useTranscript";

interface Props {
  conversation: ConversationBase;
  updateRelatedConvo(convo: Partial<ConversationBase>, convoId: number): void;
  ready(): void;
  selectConversation(conversationId: number): void;
  selectedConversations: number[];
  selectConvoModeEnabled: boolean;
}

export default function RelatedConversation(props: Props) {
  const [expanded, setExpanded] = React.useState(false);
  const api = useApi();
  const toastAlert = useToastAlert();
  const { groupedMessages, loadingMessages, fetch } = useRelatedMessages(
    props.conversation.id
  );
  const ref = React.useRef<HTMLDivElement>(null);
  const setTopic = React.useCallback(
    (topic: string, convoId: number) => {
      async function handleSubmit() {
        const resp = await api.messaging.put(`Conversations/${convoId}`, {
          topic
        });

        if (resp.ok) {
          props.updateRelatedConvo({ topic: topic }, props.conversation.id);
        } else {
          toastAlert.displayToast(
            Severity.Error,
            "An unexpected error occurred"
          );
        }
      }
      handleSubmit();
    },
    [api.messaging, props, toastAlert]
  );

  useEffect(() => {
    if (expanded) {
      fetch();
    }
  }, [expanded, fetch]);

  useLayoutEffect(() => {
    props.ready();
  }, [props]);

  if (loadingMessages) {
    return <LoadingSpinner />;
  }

  return (
    <div
      ref={ref}
      className={`bg-white rounded-lg flex-col items-start gap-2 w-full border border-slate-gray-50 ${
        props.selectConvoModeEnabled
          ? "hover:outline hover:outline-2 hover:outline-cornflower-blue-500"
          : ""
      }`}
      onClick={() => props.selectConversation(props.conversation.id)}
    >
      <ConversationPanelHeader
        conversation={props.conversation}
        expanded={expanded}
        onClick={() => setExpanded((e) => !e)}
        setTopic={(topic) => setTopic(topic, props.conversation.id)}
        selected={props.selectedConversations.includes(props.conversation.id)}
        selectConvoModeEnabled={props.selectConvoModeEnabled}
      />

      {expanded && (
        <div className=" px-4">
          <RelatedConversationMessages
            conversationSource={props.conversation.source}
            groupedMessages={groupedMessages}
          />
          {props.conversation.status == "Resolved" &&
            props.conversation.resolvedReason == "Agent-Closed" && (
              <>
                <EndConversationSeparator />
                <div className=" flex items-center justify-center text-slate-gray-500 text-xs">
                  <ChatUpdateMessageGroup
                    conversation={props.conversation}
                    status={UpdateStatus.Resolved}
                  />
                </div>
              </>
            )}
          {props.conversation.status == "Resolved" &&
            props.conversation.resolvedReason == "Auto-Closed" && (
              <>
                <EndConversationSeparator />
                <div className=" flex items-center justify-center text-slate-gray-500 text-xs">
                  <ChatUpdateMessageGroup
                    conversation={props.conversation}
                    status={UpdateStatus.AutoClosed}
                  />
                </div>
              </>
            )}
          {props.conversation.status == "Resolved" &&
            props.conversation.resolvedBy == null &&
            props.conversation.resolvedReason == null && (
              <>
                <EndConversationSeparator />
                <div className=" flex items-center justify-center text-slate-gray-500 text-xs">
                  <ChatUpdateMessageGroup
                    conversation={props.conversation}
                    status={UpdateStatus.Resolved}
                  />
                </div>
              </>
            )}
        </div>
      )}
    </div>
  );
}
