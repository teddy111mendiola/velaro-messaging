import React, { useState, useEffect } from "react";
import { useTranslation } from "react-i18next";
import DisplayLanguageContext from "@/context/DisplayLanguageContext";
import TranslateModeContext, { TranslateMode } from "@/context/TranslateModeContext";
import ManualTranslationLanguageContext from "@/context/ManualTranslationLanguageContext";

export default function DisplayLanguageProvider({
  children
}: {
  children: React.ReactNode;
}) {
  const { i18n } = useTranslation();
  const [displayLanguage, setDisplayLanguage] = useState(i18n.language || "en");

  const [translateMode, setTranslateMode] = useState<TranslateMode>(() => {
    const saved = localStorage.getItem('translateMode');
    return (saved as TranslateMode) || "auto";
  });

  const [manualTranslationLanguage, setManualTranslationLanguage] = useState<string | null>(() => {
    const saved = sessionStorage.getItem('manualTranslationLanguage');
    return saved;
  });

  useEffect(() => {
    localStorage.setItem('translateMode', translateMode);
  }, [translateMode]);

  useEffect(() => {
    if (manualTranslationLanguage) {
      sessionStorage.setItem('manualTranslationLanguage', manualTranslationLanguage);
    } else {
      sessionStorage.removeItem('manualTranslationLanguage');
    }
  }, [manualTranslationLanguage]);

  useEffect(() => {
    const handleLanguageChange = (lng: string) => {
      setDisplayLanguage(lng);
    };

    i18n.on('languageChanged', handleLanguageChange);
    return () => {
      i18n.off('languageChanged', handleLanguageChange);
    };
  }, [i18n]);

  return (
    <DisplayLanguageContext.Provider value={{ displayLanguage, setDisplayLanguage }}>
      <TranslateModeContext.Provider value={{ translateMode, setTranslateMode }}>
        <ManualTranslationLanguageContext.Provider value={{ manualTranslationLanguage, setManualTranslationLanguage }}>
          {children}
        </ManualTranslationLanguageContext.Provider>
      </TranslateModeContext.Provider>
    </DisplayLanguageContext.Provider>
  );
}
