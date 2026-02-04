import { useContext } from "react";
import ManualTranslationLanguageContext from "@/context/ManualTranslationLanguageContext";

export default function useManualTranslationLanguage() {
  return useContext(ManualTranslationLanguageContext);
}
