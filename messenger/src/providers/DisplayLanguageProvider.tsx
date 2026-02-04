import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';

export type TranslateMode = 'auto' | 'original-translation';

interface DisplayLanguageContextType {
  displayLanguage: string;
  setDisplayLanguage: (language: string) => void;
  translateMode: TranslateMode;
  setTranslateMode: (mode: TranslateMode) => void;
  showBothLanguages: boolean;
  setShowBothLanguages: (show: boolean) => void;
}

const DisplayLanguageContext = createContext<DisplayLanguageContextType | undefined>(undefined);

interface DisplayLanguageProviderProps {
  children: ReactNode;
}

export function DisplayLanguageProvider({ children }: DisplayLanguageProviderProps) {
  const [displayLanguage, setDisplayLanguageState] = useState<string>(() => {
    const browserLang = navigator.language || 'en';
    return browserLang.split('-')[0];
  });

  const [translateMode, setTranslateModeState] = useState<TranslateMode>(() => {
    const stored = localStorage.getItem('velaro-translate-mode');
    return (stored === 'original-translation') ? stored : 'auto';
  });

  const [showBothLanguages, setShowBothLanguagesState] = useState<boolean>(() => {
    const stored = localStorage.getItem('velaro-show-both-languages');
    return stored === 'true';
  });

  useEffect(() => {
    localStorage.setItem('velaro-translate-mode', translateMode);
  }, [translateMode]);

  useEffect(() => {
    localStorage.setItem('velaro-show-both-languages', showBothLanguages.toString());
  }, [showBothLanguages]);

  const setDisplayLanguage = (language: string) => {
    setDisplayLanguageState(language);
  };

  const setTranslateMode = (mode: TranslateMode) => {
    setTranslateModeState(mode);
  };

  const setShowBothLanguages = (show: boolean) => {
    setShowBothLanguagesState(show);
    setTranslateModeState(show ? 'original-translation' : 'auto');
  };

  return (
    <DisplayLanguageContext.Provider
      value={{
        displayLanguage,
        setDisplayLanguage,
        translateMode,
        setTranslateMode,
        showBothLanguages,
        setShowBothLanguages,
      }}
    >
      {children}
    </DisplayLanguageContext.Provider>
  );
}

export function useDisplayLanguage() {
  const context = useContext(DisplayLanguageContext);
  if (context === undefined) {
    const browserLang = (navigator.language || 'en').split('-')[0];
    return {
      displayLanguage: browserLang,
      setDisplayLanguage: () => {},
      translateMode: 'auto' as TranslateMode,
      setTranslateMode: () => {},
      showBothLanguages: false,
      setShowBothLanguages: () => {}
    };
  }
  return context;
}
