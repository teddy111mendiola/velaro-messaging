import AutoSizeTextArea from "@/components/AutoSizeTextArea";
import useApi from "@/hooks/useApi";
import React, { useCallback, useMemo, useReducer, lazy, Suspense } from "react";
import UploadButton from "./UploadButton";
import FileDropHandler from "@/components/FileDropHandler";
import MessageFormAttachments from "./MessageFormAttachments";
import IconEmoji from "@/icons/IconEmoji";
import { throttle } from "lodash";
import useConnection from "@/hooks/useConnection";
import SendIcon from "@/icons/IconSend";
import { useSendMessage } from "./hooks/useSendMessage";
import useConversationBase from "@/hooks/useConversationBase";
import useMessages from "./hooks/useMessages";
import useChatWindow from "@/hooks/useChatWindow";
import { getContrastedColor } from "@/util";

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

interface Props {
  setQuickReplies: React.Dispatch<React.SetStateAction<string[]>>;
}

export default function MessageForm({ setQuickReplies }: Props) {
  const { conversationBase: conversation } = useConversationBase();
  const [message, setMessage] = React.useState("");
  const [attachments, setAttachments] = React.useState<File[]>([]);
  const [showEmojiPicker, setShowEmojiPicker] = React.useState(false);
  const [selectionStart, setSelectionStart] = React.useState(0);
  const [selectionEnd, setSelectionEnd] = React.useState(0);
  const { dispatch } = useMessages();
  const emojiPickerStyling = "absolute bottom-12";
  // if (screenWidth < 768) {
  //   emojiPickerStyling = "absolute bottom-28 inset-x-0";
  // }

  const chatWindow = useChatWindow();

  const api = useApi();

  const { disconnectDetected } = useConnection();

  const sendMessage = useSendMessage({
    api,
    conversationBaseId: conversation.id,
    message,
    attachments,
    dispatchMessage: dispatch
  });

  function onSendMessage() {
    sendMessage(message);
    setMessage("");
    setAttachments([]);
    setQuickReplies([]);
  }
  const focusTextArea = useCallback(() => {
    const el = document.getElementById("txt-message");

    if (el) {
      el.focus();
    }
  }, []);

  const isTyping = useCallback(async () => {
    await api.messaging.post(
      `Messenger/Activity/VisitorTyping/${conversation.id}`
    );
  }, [api.messaging, conversation.id]);

  const throttledTyping = useMemo(() => throttle(isTyping, 1000), [isTyping]);

  let textAreaStyling = "p-4 flex flex-row items-end";
  if (disconnectDetected) {
    textAreaStyling += " bg-slate-gray-200";
  }

  return (
    <div className="relative">
      <div
        className="border-[1px] cursor-text bg-white"
        // onClick={() => focusTextArea()}
      >
        <div className={textAreaStyling}>
          <AutoSizeTextArea
            id="txt-message"
            className=""
            autoFocus
            value={message}
            placeholder="Send a message..."
            onChange={(e) => {
              setMessage(e.currentTarget.value);
              throttledTyping();
            }}
            onKeyDown={(e) => {
              if (e.keyCode === 13 && !e.shiftKey && !disconnectDetected) {
                e.preventDefault();
                onSendMessage();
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
          <FileDropHandler
            onDrop={(files) => {
              setAttachments((s) => [...s, ...files]);
            }}
          />
          <MessageFormAttachments
            attachments={attachments}
            onUpdate={(attachments) => setAttachments(attachments)}
          />
          <div className="flex gap-x-1 justify-end">
            <button
              className="h-7 w-7 flex text-slate-gray-400"
              onClick={(e) => {
                setShowEmojiPicker(!showEmojiPicker);
                e.stopPropagation();
              }}
            >
              <IconEmoji />
            </button>
            <div className="w-7 h-7">
              <UploadButton
                onAddAttachments={(files) => {
                  setAttachments((attachments) => [...attachments, ...files]);
                }}
              />
            </div>
            <button
              className="w-7 h-7 rounded-full flex items-center justify-center text-red"
              style={{
                backgroundColor: chatWindow.styleConfig.backgroundColor
              }}
              onClick={onSendMessage}
            >
              <SendIcon
                style={{
                  stroke: "none",
                  border: "none",
                  strokeOpacity: 1,
                  width: "20px",
                  height: "20px"
                }}
                color={
                  chatWindow.styleConfig.useContrastedColorBody
                    ? getContrastedColor(chatWindow.styleConfig.backgroundColor)
                    : chatWindow.styleConfig.bodyTextColor
                }
              />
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
