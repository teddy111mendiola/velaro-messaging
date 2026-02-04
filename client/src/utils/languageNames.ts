/**
 * Language code to display name mapping
 * Shared utility for displaying language names in the UI
 */

export interface LanguageInfo {
  code: string;
  name: string;
  nativeName: string;
}

export const LANGUAGE_MAP: Record<string, LanguageInfo> = {
  'en': { code: 'en', name: 'English', nativeName: 'English' },
  'es': { code: 'es', name: 'Spanish', nativeName: 'Español' },
  'fr': { code: 'fr', name: 'French', nativeName: 'Français' },
  'fr-ca': { code: 'fr-ca', name: 'Canadian French', nativeName: 'Français canadien' },
  'de': { code: 'de', name: 'German', nativeName: 'Deutsch' },
  'it': { code: 'it', name: 'Italian', nativeName: 'Italiano' },
  'pt': { code: 'pt', name: 'Portuguese', nativeName: 'Português' },
  'pt-br': { code: 'pt-br', name: 'Brazilian Portuguese', nativeName: 'Português brasileiro' },
  'ru': { code: 'ru', name: 'Russian', nativeName: 'Русский' },
  'ja': { code: 'ja', name: 'Japanese', nativeName: '日本語' },
  'zh': { code: 'zh', name: 'Chinese', nativeName: '中文' },
  'zh-cn': { code: 'zh-cn', name: 'Simplified Chinese', nativeName: '简体中文' },
  'zh-tw': { code: 'zh-tw', name: 'Traditional Chinese', nativeName: '繁體中文' },
  'ko': { code: 'ko', name: 'Korean', nativeName: '한국어' },
  'ar': { code: 'ar', name: 'Arabic', nativeName: 'العربية' },
  'hi': { code: 'hi', name: 'Hindi', nativeName: 'हिन्दी' },
  'nl': { code: 'nl', name: 'Dutch', nativeName: 'Nederlands' },
  'pl': { code: 'pl', name: 'Polish', nativeName: 'Polski' },
  'tr': { code: 'tr', name: 'Turkish', nativeName: 'Türkçe' },
  'vi': { code: 'vi', name: 'Vietnamese', nativeName: 'Tiếng Việt' },
  'th': { code: 'th', name: 'Thai', nativeName: 'ไทย' },
  'sv': { code: 'sv', name: 'Swedish', nativeName: 'Svenska' },
  'da': { code: 'da', name: 'Danish', nativeName: 'Dansk' },
  'no': { code: 'no', name: 'Norwegian', nativeName: 'Norsk' },
  'fi': { code: 'fi', name: 'Finnish', nativeName: 'Suomi' },
};

/**
 * Get the display name for a language code
 * @param code - Language code (e.g., 'es', 'fr', 'fr-CA', 'es-MX')
 * @param preferNative - If true, returns native name (e.g., 'Español'), otherwise English name (e.g., 'Spanish')
 * @returns Display name or the code itself if not found
 */
export function getLanguageName(code: string | undefined | null, preferNative: boolean = true): string {
  if (!code) return '';

  const lowerCode = code.toLowerCase();

  // Try exact match first (handles regional variants like fr-ca, pt-br)
  let lang = LANGUAGE_MAP[lowerCode];

  // If no exact match, try base language code (fr-CA -> fr, es-MX -> es)
  if (!lang && lowerCode.includes('-')) {
    const baseCode = lowerCode.split('-')[0];
    lang = LANGUAGE_MAP[baseCode];
  }

  // If still not found, return the code in uppercase
  if (!lang) return code.toUpperCase();

  return preferNative ? lang.nativeName : lang.name;
}

/**
 * Get language info for a code
 * @param code - Language code
 * @returns LanguageInfo object or undefined if not found
 */
export function getLanguageInfo(code: string | undefined | null): LanguageInfo | undefined {
  if (!code) return undefined;
  return LANGUAGE_MAP[code.toLowerCase()];
}
