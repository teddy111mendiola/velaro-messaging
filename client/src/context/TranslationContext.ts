import React from "react";

export interface TranslationProps {
  key: (key: string) => string;
}

const TranslationContext = React.createContext<TranslationProps>({
  key: (key: string) => key
});

export default TranslationContext;
