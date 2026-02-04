import React, { useEffect, useState } from "react";
import Header from "@/components/Header";
import ChattingWith from "./ChattingWith";
import { ConversationBase } from "@/types";
import DefaultFooter from "@/components/DefaultFooterContent";
import useSounds from "@/hooks/useSounds";
import AITestMessageForm from "./AITestMessageForm";
import useSubscribe from "@/hooks/useSubscribe";
import useBottomScroll from "@/hooks/useBottomScroll";
import MessageItem from "./MessageItem";
import SafeMarkdown from "@/components/SafeMarkdown";
import HeaderLandingLink from "@/components/HeaderLandingLink";

interface Props {
  conversation: ConversationBase;
  contactId: string | undefined;
  aiConfigId: string;
}

export default function AITestConversationContent(props: Props) {
  const { toggleSoundsEnabled, soundsEnabled } = useSounds();
  const [messages, setMessages] = useState([] as any[]);
  const subscribe = useSubscribe();

  const messageContainer = React.useRef<HTMLDivElement>(null);

  const { currentlyAtBottom, scrollToBottom } =
    useBottomScroll(messageContainer);

  // Scroll to the bottom when the messages array changes as long
  // as the container was already scrolled to the bottom.

  React.useEffect(() => {
    if (currentlyAtBottom) {
      scrollToBottom();
    }
  }, [messages, scrollToBottom, currentlyAtBottom]);

  useEffect(
    () =>
      subscribe("receive-message", (data) => {
        console.log("received message", data);
        const clone = [...messages];
        clone.push(data.message);
        setMessages(clone);
      }),
    [messages, subscribe]
  );

  return (
    <>
      <div className="flex-none">
        <Header>
          <div className="flex">
            <HeaderLandingLink />
            <div>
              {props.conversation && (
                <ChattingWith profile={props.conversation.assignedUser} />
              )}
            </div>
          </div>
        </Header>
      </div>
      <div
        className="flex-1 animated overflow-auto fade-in"
        ref={messageContainer}
      >
        {messages.map((message, index) =>
          message.bot !== null ? (
            <>
              <div className="grouped-message-wrapper py-2 flex flex-col min-w-0 mx-3">
                <MessageItem className={`${"text-left pr-10"}`}>
                  <div className="inline-block max-w-full px-3 py-2 rounded-lg text-left bg-gray-200 ">
                    <div className="whitespace-pre-wrap break-words">
                      <SafeMarkdown text={message.text} />
                    </div>
                  </div>
                </MessageItem>
              </div>
            </>
          ) : (
            <>
              {message.text && (
                <div className="grouped-message-wrapper py-2 flex flex-col min-w-0 mx-3">
                  <MessageItem className={`${"text-right pl-10"}`}>
                    <div className="inline-block max-w-full px-3 py-2 rounded-lg text-left bg-cornflower-blue-600 text-white ">
                      <div className="whitespace-pre-wrap break-words">
                        <SafeMarkdown text={message.text} />
                      </div>
                    </div>
                  </MessageItem>
                </div>
              )}
            </>
          )
        )}
      </div>
      {!currentlyAtBottom && (
        <div className="sticky bottom-5 text-center">
          <button
            className="bg-white border border-blue text-blue px-4 py-2 rounded-full"
            onClick={() => scrollToBottom()}
          >
            Scroll to Bottom
          </button>
        </div>
      )}
      {props.conversation.status === "Resolved" && (
        <div className="pb-4 text-center">
          This conversation has been resolved.
        </div>
      )}
      {props.conversation.status === "Open" && (
        <div className="flex-none">
          <AITestMessageForm
            conversation={props.conversation}
            contactId={props.contactId}
            aiConfigId={props.aiConfigId}
          />
        </div>
      )}
      <div>
        <DefaultFooter />
      </div>
    </>
  );
}
