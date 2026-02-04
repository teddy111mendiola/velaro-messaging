import * as React from "react";
import ResizableTextArea from "@/components/ResizableTextArea";
import useApi from "@/hooks/useApi";
import { ConversationBase } from "@/types";
import CannedResponseSelect from "./CannedResponseSelect";
import useCannedResponses from "@/hooks/useCannedResponses";
import FileDropHandler from "@/components/FileDropHandler";
import MessageFormAttachments from "./MessageFormAttachments";
import UploadButton from "./UploadButton";
import IconEmoji from "@/icons/IconEmoji";
import data from "@emoji-mart/data";
import Picker from "@emoji-mart/react";
import useScreenWidth from "@/hooks/useScreenWidth";
import useTheme from "@/hooks/useTheme";
import { throttle } from "lodash";
import { useCallback } from "react";
import FormstackButton from "./FormstackButton";
import useSubscriptions from "@/hooks/useSubscriptions";
import AIChatButton from "./AIChatButton";
import IconTicket from "@/icons/IconTicket";
import useProfile from "@/hooks/useProfile";
import {
  PrimaryBlueButton,
  Send03,
  Severity,
  Tooltip
} from "@velaro/velaro-component-lib";
import useToastAlert from "@/hooks/useToastAlert";
import TakeOverConfirmationModal from "./TakeOverConfirmationModal";

interface Props {
  conversation: ConversationBase;
}

export default function MessageForm(props: Props) {
  const [message, setMessage] = React.useState("");
  const [attachments, setAttachments] = React.useState<File[]>([]);
  const [toastError, setToastError] = React.useState("");
  const [selectionStart, setSelectionStart] = React.useState(0);
  const [selectionEnd, setSelectionEnd] = React.useState(0);
  const { cannedResponses } = useCannedResponses();
  const [showEmojiPicker, setShowEmojiPicker] = React.useState(false);
  const [showAiNotice, setShowAiNotice] = React.useState(false);
  const [loadingAiResponse, setLoadingAiResponse] = React.useState(false);
  const [firstDetectedEmojiClick, setFirstDetectedEmojiClick] =
    React.useState(false);

  const [showTakeOverConfirmation, setShowTakeOverConfirmation] =
    React.useState(false);

  const api = useApi();
  const subscription = useSubscriptions();
  const screenWidth = useScreenWidth();
  const { theme, setTheme } = useTheme();
  const { profile } = useProfile();
  const toastAlert = useToastAlert();

  React.useEffect(() => {
    setMessage("");
  }, [props.conversation?.id]);

  let emojiPickerStyling = "absolute bottom-28";
  if (screenWidth < 768) {
    emojiPickerStyling = "absolute bottom-28 inset-x-0";
  }

  const cannedResponseToken = React.useMemo(() => {
    if (message.length === 0) {
      return "";
    }

    if (message[0] != "/") {
      return "";
    }

    return message;
  }, [message]);

  const showCannedResponses = React.useMemo(
    () => !!cannedResponseToken,
    [cannedResponseToken]
  );

  const sendMessage = React.useCallback(
    async (text: string, attachments: File[]) => {
      if (text) {
        text = text.trim();
      }

      setMessage("");
      setAttachments([]);
      setShowAiNotice(false);

      if (!text && !attachments.length) {
        return;
      }

      let result: Response;

      const payload = {
        conversationBaseId: props.conversation.id,
        text
      };

      if (attachments.length === 0) {
        result = await api.messaging.post("Messages", payload);
      } else {
        const formData = new FormData();
        formData.append("payload", JSON.stringify(payload));

        for (const file of attachments) {
          formData.append("files", file);
        }

        result = await api.messaging.postFormData("Messages", formData);
      }

      if (result.status === 400) {
        setToastError(await result.text());
      }
    },
    [api.messaging, props.conversation.id]
  );

  const focusTextArea = React.useCallback(() => {
    const el = document.getElementById("txt-message");

    if (el) {
      el.focus();
    }
  }, []);

  const isTyping = useCallback(async () => {
    await api.messaging.post(
      `Agent/Activity/AgentTyping/${props.conversation.id}`
    );
  }, [api.messaging, props.conversation.id]);

  const throttledTyping = React.useMemo(
    () => throttle(isTyping, 1000),
    [isTyping]
  );

  const clearUnread = React.useCallback(async () => {
    await api.messaging.post("UnreadMessages/Clear", {
      conversationBaseId: props.conversation.id
    });
  }, [api.messaging, props.conversation.id]);

  const showJoinConversationButton =
    !props.conversation.assignedUser && props.conversation.status != "Resolved";

  const showTakeOverConversationButton =
    props.conversation.assignedUserId &&
    props.conversation.assignedUserId != profile.id &&
    props.conversation.status != "Resolved";

  async function assignToMe() {
    // setAssigning(true);

    const response = await api.messaging.post("AssignAgent", {
      userId: profile.id,
      conversationBaseId: props.conversation.id
    });

    // setAssigning(false);

    if (!response.ok) {
      if (response.status === 400) {
        alert(await response.text());
      } else {
        toastAlert.displayToast(Severity.Error, "an unexpected error occurred");
      }
    } else {
      // onSuccess();
    }
  }

  return (
    <div
      className={`relative ${
        showJoinConversationButton || showTakeOverConversationButton
          ? "pointer-events-none select-none"
          : ""
      }`}
    >
      <div className={loadingAiResponse == true ? "aianimation" : ""}>
        <div
          className={
            loadingAiResponse == true
              ? "aianimationcontent"
              : "outline outline-1 outline-offset-1 outline-slate-300 rounded-2xl "
          }
        >
          {toastError && (
            <div className="border-t-2 dark:border-stone-200">
              <div className="p-5 flex items-center justify-between">
                <div>
                  <div>
                    <strong>Error</strong>
                  </div>
                  <div className="text-crimson-red-500">{toastError}</div>
                </div>
                <i
                  title="Dismiss"
                  onClick={() => setToastError("")}
                  className="fa fa-times fa-xl cursor-pointer"
                ></i>
              </div>
            </div>
          )}
          {showCannedResponses && (
            <CannedResponseSelect
              token={cannedResponseToken}
              cannedResponses={cannedResponses}
              onSelect={(message) => {
                setMessage(message);
                focusTextArea();
              }}
            />
          )}

          <div className="bg-white gap-2 rounded-2xl">
            <div className="px-3 py-4">
              <FileDropHandler
                onDrop={(files) => {
                  setAttachments((s) => [...s, ...files]);
                }}
              />
              <MessageFormAttachments
                attachments={attachments}
                onUpdate={(attachments) => setAttachments(attachments)}
              />
              <div className="relative">
                <ResizableTextArea
                  id="txt-message"
                  tabIndex={showJoinConversationButton ? -1 : 0}
                  className="pr-12 text-sm dark:bg-stone-500 dark:text-white h-10"
                  autoFocus={props.conversation.status !== "Resolved"}
                  onFocusCapture={clearUnread}
                  value={message}
                  placeholder="Type a message or start with '/' to select a canned response."
                  onChange={(e) => {
                    setMessage(e.currentTarget.value);
                    throttledTyping();
                  }}
                  onKeyDown={(e) => {
                    if (showCannedResponses) {
                      if (
                        e.key === "ArrowUp" ||
                        e.key === "ArrowDown" ||
                        e.key === "Enter"
                      ) {
                        e.preventDefault();
                      }
                    } else if (e.key === "Enter" && !e.shiftKey) {
                      e.preventDefault();
                      sendMessage(message, attachments);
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
              </div>
            </div>
            <div className="message-form-actions px-3 pb-3 flex items-end">
              <div className="text-slate-gray-500 flex items-center w-full">
                <div className="flex justify-between w-full items-center">
                  <div className="flex">
                    <UploadButton
                      onAddAttachments={(files) => {
                        setAttachments((attachments) => [
                          ...attachments,
                          ...files
                        ]);
                      }}
                      tabIndex={showJoinConversationButton ? -1 : 0}
                    />
                    <Tooltip text="Add emoji" direction="top" offset="10px">
                      <button
                        className="flex items-center justify-center hover:text-cornflower-blue-500 mx-2"
                        onClick={(e) => {
                          setShowEmojiPicker(!showEmojiPicker);
                          e.stopPropagation();
                        }}
                        tabIndex={showJoinConversationButton ? -1 : 0}
                      >
                        <IconEmoji />
                      </button>
                    </Tooltip>

                    {showEmojiPicker && (
                      <div className={emojiPickerStyling}>
                        <Picker
                          data={data}
                          theme={theme}
                          onEmojiSelect={(emoji: { native: string }) => {
                            setMessage((oldState) => {
                              console.log(oldState);
                              console.log(oldState.slice(0, selectionStart));
                              console.log(oldState.slice(selectionEnd));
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
                          onClickOutside={() =>
                            setShowEmojiPicker(!showEmojiPicker)
                          }
                          previewPosition={"none"}
                        />
                      </div>
                    )}
                    <AIChatButton
                      conversation={props.conversation}
                      message={message}
                      setLoadingAiResponse={setLoadingAiResponse}
                      setShowAiNotice={setShowAiNotice}
                      setMessage={setMessage}
                      tabIndex={showJoinConversationButton ? -1 : 0}
                    />
                    {subscription.subscription.enableFormstack == true && (
                      <FormstackButton conversation={props.conversation} />
                    )}
                    <div className="w-px h-7 bg-slate-300 mx-2"></div>

                    {subscription.subscription.enableTicketing && (
                      <div className="mt-[3px] ml-3" onClick={() => {}}>
                        <Tooltip
                          text="Create a ticket"
                          direction="top"
                          offset="10px"
                        >
                          <IconTicket className="hover:text-cornflower-blue-500 hover:cursor-pointer" />
                        </Tooltip>
                      </div>
                    )}
                  </div>
                  <div className="flex">
                    <div className="w-px h-7 bg-slate-300 mr-3"></div>
                    <Tooltip text="Send message" direction="left" offset="10px">
                      <div
                        className="hover:text-cornflower-blue-500 hover:cursor-pointer"
                        onClick={() => {
                          sendMessage(message, attachments);
                        }}
                      >
                        <Send03 />
                      </div>
                    </Tooltip>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      {showAiNotice && (
        <div className="pt-4 text-slate-gray-500 animate-fade-in-quick">
          Generated with AI, please check its responses before sharing.
        </div>
      )}
      {showJoinConversationButton && (
        <div className="absolute inset-0 z-10 bg-white bg-opacity-60 flex items-center justify-center rounded-2xl pointer-events-auto">
          <PrimaryBlueButton
            label="Join Conversation"
            onClick={() => {
              assignToMe();
            }}
          />
        </div>
      )}
      {showTakeOverConversationButton && (
        <div className="absolute inset-0 z-10 bg-white bg-opacity-60 flex items-center justify-center rounded-2xl pointer-events-auto">
          <PrimaryBlueButton
            label="Take Over Conversation"
            onClick={() => {
              setShowTakeOverConfirmation(true);
            }}
          />
        </div>
      )}
      {showTakeOverConfirmation && (
        <TakeOverConfirmationModal
          onClose={() => setShowTakeOverConfirmation(false)}
          onTakeOver={async () => {
            setShowTakeOverConfirmation(false);
            await assignToMe();
          }}
        />
      )}
    </div>
  );
}
