import RestService from "./RestService";

export class TranslationService {
  constructor(private messaging: RestService) {}

  /**
   * Detects the language of a given text
   * @param text The text to detect language from
   * @returns Promise with detected language code and confidence
   */
  async detectLanguage(text: string): Promise<{ language: string; confidence: number }> {
    const response = await this.messaging.post('Messenger/Conversations/DetectLanguage', {
      text
    });

    if (!response.ok) {
      throw new Error('Failed to detect language');
    }

    return await response.json();
  }

  /**
   * Updates the contact's language preference
   * @param language The language code to set (e.g., 'en', 'es', 'fr')
   */
  async updateContactLanguage(language: string): Promise<void> {
    const response = await this.messaging.post('Messenger/Contact/Language', {
      language
    });

    if (!response.ok) {
      throw new Error('Failed to update contact language');
    }
  }
}
