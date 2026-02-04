import LanguageConfigContext from "@/context/LanguageConfigContext";
import React from "react";

export default function useLanguageConfig() {
  return React.useContext(LanguageConfigContext);
}
