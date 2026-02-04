import React from "react";

export interface ManualTranslationLanguageContextType {
  manualTranslationLanguage: string | null;
  setManualTranslationLanguage: (language: string | null) => void;
}

const ManualTranslationLanguageContext = React.createContext<ManualTranslationLanguageContextType>({
  manualTranslationLanguage: null,
  setManualTranslationLanguage: () => {}
});

export default ManualTranslationLanguageContext;
