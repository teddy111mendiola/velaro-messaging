import React from "react";
import TranslationContext from "../context/TranslationContext";

export default function useTranslations() {
  return React.useContext(TranslationContext);
}
