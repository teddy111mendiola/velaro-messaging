import AutoSizeTextArea from "@/components/AutoSizeTextArea";
import useApi from "@/hooks/useApi";
import React, { useCallback, useEffect, useMemo, lazy, Suspense } from "react";
import UploadButton from "./UploadButton";
import FileDropHandler from "@/components/FileDropHandler";
import MessageFormAttachments from "./MessageFormAttachments";
import useQuickReplies from "./hooks/useQuickReplies";
import MessageQuickReplies from "./MessageQuickReplies";
import { ConversationBase } from "@/types";
import useRequestedData from "./hooks/useRequestedData";
import IconEmoji from "@/icons/IconEmoji";

// Lazy load emoji picker components
const EmojiPicker = lazy(() => 
  Promise.all([
    import("@emoji-mart/react"),
    import("@emoji-mart/data")
  ]).then(([PickerModule, dataModule]) => {
    const Picker = PickerModule.default;
    const data = dataModule.default;
    // Return a component that wraps the Picker with data
    return {
      default: (props: any) => <Picker {...props} data={data} />
    };
  })
);
import { set, throttle } from "lodash";
import useConnection from "@/hooks/useConnection";
import useBottomScroll from "@/hooks/useBottomScroll";

interface Props {
  conversation: ConversationBase;
  contactId: string | undefined;
  aiConfigId: string;
}

export default function AITestMessageForm(props: Props) {
  const [message, setMessage] = React.useState("");
  const { quickReplies, setQuickReplies } = useQuickReplies(
    props.conversation.automationJob?.quickReplies
  );
  const { requestedData, setRequestedData } = useRequestedData(
    props.conversation.automationJob?.requstedData
  ); //not sure what we're doing with this yet
  const [showEmojiPicker, setShowEmojiPicker] = React.useState(false);
  const [selectionStart, setSelectionStart] = React.useState(0);
  const [selectionEnd, setSelectionEnd] = React.useState(0);
  const [initialMessage, setInitialMessage] = React.useState(true);
  const messageContainer = React.useRef<HTMLDivElement>(null);
  const { currentlyAtBottom, scrollToBottom } =
    useBottomScroll(messageContainer);

  const emojiPickerStyling = "absolute bottom-12";

  const api = useApi();

  const { disconnectDetected } = useConnection();

  const sendMessage = useCallback(
    async (text = "") => {
      text = text || message;

      setMessage("");
      setQuickReplies([]);
      if (!text || !text.trim()) {
        return;
      }

      const payload = {
        conversationBaseId: props.conversation.id,
        aiConfigId: props.aiConfigId,
        contactId: props.contactId,
        initialMessage: initialMessage,
        text
      };

      const result = await api.messaging.post("AIMessages", payload);

      if (!result.ok) {
        alert("An unexpected error occurred.");
      }
      setInitialMessage(false);
    },
    [
      api.messaging,
      initialMessage,
      message,
      props.aiConfigId,
      props.contactId,
      props.conversation.id,
      setQuickReplies
    ]
  );

  let textAreaStyling = "px-3 pt-3 flex";
  if (disconnectDetected) {
    textAreaStyling += " bg-slate-gray-200";
  }

  return (
    <div className="relative">
      <MessageQuickReplies
        quickReplies={quickReplies}
        onClick={sendMessage}
        onLoad={() => {
          if (currentlyAtBottom) {
            scrollToBottom();
          }
        }}
      />
      <div
        className="border-[1px] cursor-text bg-white"
        // onClick={() => focusTextArea()}
      >
        <div className={textAreaStyling}>
          <AutoSizeTextArea
            id="txt-message"
            className="ml-3"
            autoFocus
            value={message}
            placeholder="Send a message..."
            onChange={(e) => {
              setMessage(e.currentTarget.value);
            }}
            onKeyDown={(e) => {
              if (e.keyCode === 13 && !e.shiftKey && !disconnectDetected) {
                e.preventDefault();
                sendMessage();
              }
            }}
            onKeyUp={(e) => {
              setSelectionStart(e.currentTarget.selectionStart);
              setSelectionEnd(e.currentTarget.selectionEnd);
            }}
            onClick={(e) => {
              setSelectionStart(e.currentTarget.selectionStart);
              setSelectionEnd(e.currentTarget.selectionEnd);
            }}
            onFocus={(e) => {
              setSelectionStart(e.currentTarget.selectionStart);
              setSelectionEnd(e.currentTarget.selectionEnd);
            }}
          />
          <div className="flex mr-3">
            <button
              className="h-8 w-8 flex text-slate-gray-400"
              onClick={(e) => {
                setShowEmojiPicker(!showEmojiPicker);
                e.stopPropagation();
              }}
            >
              <IconEmoji />
            </button>
          </div>
        </div>
        <div className="message-form-actions px-1 flex items-end">
          <div className="text-gray-700 flex">
            {showEmojiPicker && (
              <div className={emojiPickerStyling}>
                <Suspense fallback={<div className="p-4">Loading emoji picker...</div>}>
                  <EmojiPicker
                    theme={"light"}
                    onEmojiSelect={(emoji: { native: string }) => {
                      setMessage((oldState) => {
                        return (
                          oldState.slice(0, selectionStart) +
                          emoji.native +
                          oldState.slice(selectionEnd)
                        );
                      });
                      // Each emoji technically adds 2 characters to the message length
                      // We manually increment our selectionStart and selectionEnd to make sure emojis are added to the end of the current string of emojis
                      // If we didnt do this step, emojis would always be added to the front of the string
                      setSelectionStart(selectionStart + 2);
                      setSelectionEnd(selectionEnd + 2);
                    }}
                    onClickOutside={() => setShowEmojiPicker(!showEmojiPicker)}
                    previewPosition={"none"}
                  />
                </Suspense>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
