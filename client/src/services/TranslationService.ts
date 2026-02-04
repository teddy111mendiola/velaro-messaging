import RestService from "./RestService";
import type { TranslatedMessage, TranslateRequest } from "@/types/translation";

export default class TranslationService {
  private restService: RestService;

  constructor(restService: RestService) {
    this.restService = restService;
  }

  async translateConversation(
    conversationBaseId: number,
    targetLanguage: string
  ): Promise<TranslatedMessage[]> {
    const response = await this.restService.post(
      `Conversations/${conversationBaseId}/Translate`,
      {
        targetLanguage
      }
    );

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(
        `Failed to translate conversation: ${response.statusText} - ${errorText}`
      );
    }

    return response.json();
  }

  async translateMessage(
    conversationBaseId: number,
    messageId: number,
    targetLanguage: string
  ): Promise<TranslatedMessage> {
    const response = await this.restService.post(
      `Conversations/${conversationBaseId}/Messages/${messageId}/Translate`,
      {
        targetLanguage
      }
    );

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(
        `Failed to translate message: ${response.statusText} - ${errorText}`
      );
    }

    return response.json();
  }
}
