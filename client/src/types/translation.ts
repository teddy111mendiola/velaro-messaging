import type { Message } from "../types";

// The server returns a full Message object when translating
// We use the base Message type for translated messages
export type TranslatedMessage = Message;

export interface TranslateRequest {
  targetLanguage: string;
}
