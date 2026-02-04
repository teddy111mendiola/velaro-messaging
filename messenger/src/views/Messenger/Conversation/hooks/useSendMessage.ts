import { MessageListAction } from "@/reducers/messageListReducer";
import { useCallback } from "react";

interface SendMessageParams {
  api: any;
  conversationBaseId: number;
  message?: string;
  attachments?: File[];
  dispatchMessage: React.Dispatch<MessageListAction>;
}

export const useSendMessage = ({
  api,
  conversationBaseId,
  message,
  attachments,
  dispatchMessage
}: SendMessageParams) =>
  useCallback(
    async (text: string = "") => {
      text = message || text;

      if (
        (!text || !text.trim()) &&
        (!attachments || attachments.length === 0)
      ) {
        return;
      }
      const tempId = Date.now().toString();

      dispatchMessage({
        type: "ADD_OPTIMISTIC_MESSAGE",
        text,
        tempId,
        conversationBaseId
      });

      const payload = {
        tempId,
        conversationBaseId,
        text
      };

      let result: Response;

      if (!attachments || attachments.length === 0) {
        result = await api.messaging.post("Messenger/Messages", payload);
      } else {
        const formData = new FormData();
        formData.append("payload", JSON.stringify(payload));

        for (const file of attachments) {
          formData.append("files", file);
        }

        result = await api.messaging.postFormData(
          "Messenger/Messages",
          formData
        );
      }

      if (!result.ok) {
        if (result.status === 400) {
          alert("An error occurred. " + (await result.text()));
          return;
        }
        alert("An unexpected error occurred.");
      }
    },
    [message, attachments, dispatchMessage, conversationBaseId, api.messaging]
  );
