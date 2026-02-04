import { useCallback, useMemo } from "react";
import useApi from "./useApi";
import TranslationService from "@/services/TranslationService";
import type { TranslatedMessage } from "@/types/translation";

export default function useTranslateConversation() {
  const api = useApi();

  const translationService = useMemo(
    () => new TranslationService(api.messaging),
    [api.messaging]
  );

  const translateConversation = useCallback(
    async (conversationBaseId: number, targetLanguage: string) => {
      try {
        const translatedMessages = await translationService.translateConversation(
          conversationBaseId,
          targetLanguage
        );
        return translatedMessages;
      } catch (error) {
        console.error("Failed to translate conversation:", error);
        throw error;
      }
    },
    [translationService]
  );

  return { translateConversation };
}
