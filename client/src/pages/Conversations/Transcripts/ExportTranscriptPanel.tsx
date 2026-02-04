import React from "react";
import RadioButton from "./RadioButton";
import useTranscript from "@/hooks/useTranscript";
import IconEmail01 from "@/icons/IconEmail01";
import {
  IconClose,
  PrimaryBlueButton,
  Severity
} from "@velaro/velaro-component-lib";
import useApi from "@/hooks/useApi";
import useToastAlert from "@/hooks/useToastAlert";

type TranscriptConversationOptions = "all" | "selected" | "current";

interface Props {
  conversationId: number;
  contactId: number;
  onClose(): void;
}

export default function ExportTranscriptPanel(props: Props) {
  const {
    setSelectConvoModeEnabled,
    clearSelectedConversations,
    selectedConversations
  } = useTranscript();
  const menuRef = React.useRef<HTMLDivElement>(null);
  const [selectedOption, setSelectedOption] =
    React.useState<TranscriptConversationOptions>("current");
  const [sending, setSending] = React.useState(false);
  const api = useApi();
  const toastAlert = useToastAlert();

  const handleOptionChange = (option: TranscriptConversationOptions) => {
    clearSelectedConversations();
    setSelectConvoModeEnabled(option === "selected");
    setSelectedOption(option);
  };

  const sendEmail = async () => {
    setSending(true);
    let response;
    switch (selectedOption) {
      case "all":
        response = await api.messaging.post("Transcript/EmailTranscript", {
          selectedConversationIds: [],
          sendAllConversations: true,
          contactId: props.contactId
        });
        break;
      case "selected":
        if (selectedConversations.length === 0) {
          toastAlert.displayToast(
            Severity.Error,
            "Please select at least one conversation."
          );
          setSending(false);
          return;
        }
        response = await api.messaging.post("Transcript/EmailTranscript", {
          selectedConversationIds: selectedConversations,
          sendAllConversations: false,
          contactId: props.contactId
        });
        break;
      case "current":
        if (props.conversationId == null) {
          toastAlert.displayToast(
            Severity.Error,
            "No current conversation selected."
          );
          setSending(false);
          return;
        }
        response = await api.messaging.post("Transcript/EmailTranscript", {
          selectedConversationIds: [props.conversationId],
          sendAllConversations: false,
          contactId: props.contactId
        });
    }
    if (response.ok) {
      props.onClose();
      toastAlert.displayToast(
        Severity.Success,
        "Transcript sent successfully."
      );
    } else if (response.status === 400) {
      const errorResponse = await response.json();
      if (errorResponse.errors == null) {
        toastAlert.displayToast(Severity.Error, errorResponse);
        return;
      }
      //setErrors(errorResponse.errors);
    } else {
      toastAlert.displayToast(Severity.Error, "An unexpected error occurred");
    }
    setSending(false);
    setSelectConvoModeEnabled(false);
    clearSelectedConversations();
  };

  function handleOnClose() {
    setSelectConvoModeEnabled(false);
    clearSelectedConversations();
    props.onClose();
  }

  return (
    <div
      ref={menuRef}
      className="absolute top-10 right-0 w-96 p-4 z-50 bg-white dark:bg-slate-800 rounded-2xl shadow-[0px_2px_12px_0px_rgba(30,41,59,0.25)] outline outline-1 outline-slate-300 flex flex-col justify-start items-start gap-2 overflow-hidden"
    >
      <div className="flex justify-between items-center w-full">
        <div className="text-slate-800 text-base font-medium">
          Select Conversation
        </div>
        <div className="cursor-pointer" onClick={handleOnClose}>
          <IconClose className="w-6 h-6" />
        </div>
      </div>

      <div className="text-slate-600 text-sm font-normal">
        To select multiple conversations, hover over each one and tick the
        checkbox that appears.
      </div>
      <div className="flex">
        <RadioButton
          onChange={(value) =>
            handleOptionChange(value as TranscriptConversationOptions)
          }
          value="all"
          selected={selectedOption === "all"}
        />
        <div className="text-slate-800 text-sm font-normal ml-2">
          All Conversations
        </div>
      </div>
      <div className="flex">
        <RadioButton
          onChange={(value) =>
            handleOptionChange(value as TranscriptConversationOptions)
          }
          value="selected"
          selected={selectedOption === "selected"}
        />
        <div className="text-slate-800 text-sm font-normal ml-2">
          Selected Conversations
        </div>
      </div>
      <div className="flex">
        <RadioButton
          onChange={(value) =>
            handleOptionChange(value as TranscriptConversationOptions)
          }
          value="current"
          selected={selectedOption === "current"}
        />
        <div className="text-slate-800 text-sm font-normal ml-2">
          Current Conversation
        </div>
      </div>
      <div className="mt-4 w-full flex">
        <PrimaryBlueButton
          label="Email"
          prefixIcon={<IconEmail01 />}
          onClick={() => sendEmail()}
          disabled={sending}
        />
      </div>
    </div>
  );
}
