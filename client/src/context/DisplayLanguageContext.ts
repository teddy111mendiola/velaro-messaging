import React from "react";

export interface DisplayLanguageContextType {
  displayLanguage: string;
  setDisplayLanguage: (language: string) => void;
}

const DisplayLanguageContext = React.createContext<DisplayLanguageContextType>({
  displayLanguage: "en",
  setDisplayLanguage: () => {}
});

export default DisplayLanguageContext;
