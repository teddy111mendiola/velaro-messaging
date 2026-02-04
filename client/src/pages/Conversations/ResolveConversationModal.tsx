import Modal from "@velaro/velaro-shared/src/components/Modal";
import useApi from "@/hooks/useApi";
import { ConversationBase } from "@/types";
import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";
import useTranslations from "@/hooks/useTranslations";
import { PrimaryBlueButton, SecondaryBlueButton } from "@velaro/velaro-shared/src/components/Buttons/Buttons";

interface Props {
  conversation: ConversationBase;
  onClose(): void;
}

export default function ResolveConversationModal(props: Props) {
  const [topic, setTopic] = useState(props.conversation.topic);
  const [submitting, setSubmitting] = useState(false);
  const [resolvedBy, setResolvedBy] = React.useState<string>();
  const api = useApi();
  const navigate = useNavigate();
  const toastAlert = useToastAlert();
  const translation = useTranslations();

  const maxCharacters = 50;
  const currentLength = topic.length;
  const thresholdPercentage = 0.9; // 90% threshold
  const isNearLimit = currentLength >= maxCharacters * thresholdPercentage;
  const isExceeded = currentLength > maxCharacters;

  React.useEffect(() => {
    setResolvedBy(props.conversation.resolvedBy);
  }, [props.conversation.resolvedBy]);

  async function handleSubmit() {
    setSubmitting(true);
    let action = "Conversations";
    if (props.conversation.type === "Call") {
      action = "Call";
    }
    const resp = await api.messaging.post(
      `${action}/${props.conversation.id}/Resolve`,
      {
        topic
      }
    );

    if (resp.ok) {
      //navigate("/conversations");
      props.onClose();
      toastAlert.displayToast(
        Severity.Success,
        "Conversation resolved successfully"
      );
    } else {
      setSubmitting(false);
      toastAlert.displayToast(Severity.Error, "An unexpected error occurred");
    }
  }

  return (
    <Modal show={true}>
      <Modal.Header 
        title={translation.key("add_conversation_topic").split(' ').map(word => word.charAt(0).toUpperCase() + word.slice(1)).join(' ')} 
        onClose={() => props.onClose()} 
      />
      <Modal.Body>
        <div>
          <form
            onSubmit={(e) => {
              e.preventDefault();
              handleSubmit();
            }}
          >
            <div className="mb-3">
              <input
                type="text"
                className="block w-full input"
                autoFocus
                maxLength={50}
                required
                value={topic}
                onChange={(e) => setTopic(e.currentTarget.value)}
              />
              <div
                className={`text-right text-xs mt-1 transition-colors ${
                  isExceeded
                    ? "text-red-600 font-medium"
                    : isNearLimit
                      ? "text-amber-600"
                      : "text-gray-500"
                }`}
              >
                {currentLength} / {maxCharacters}
              </div>
            </div>
          </form>
        </div>
      </Modal.Body>
      <Modal.Footer>
        <div className="flex items-center pb-4">
          <div className="ml-auto flex gap-2">
            <SecondaryBlueButton
              label={translation.key("cancel")}
              onClick={() => props.onClose()}
            />
            <PrimaryBlueButton
              disabled={submitting}
              label={submitting ? translation.key("saving") + "..." : translation.key("save")}
              onClick={(e) => {
                e.preventDefault();
                handleSubmit();
              }}
            />
          </div>
        </div>
      </Modal.Footer>
    </Modal>
  );
}
