import React from "react";
import DisplayLanguageContext from "@/context/DisplayLanguageContext";
import { useTranslation } from "react-i18next";

export default function useDisplayLanguage() {
  const context = React.useContext(DisplayLanguageContext);
  const { i18n } = useTranslation();

  if (!context) {
    return {
      displayLanguage: i18n.language || "en",
      setDisplayLanguage: () => {}
    };
  }
  return context;
}
