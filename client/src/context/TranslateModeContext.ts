import { createContext } from "react";

export type TranslateMode = "off" | "auto" | "original-translation";

export interface TranslateModeContextType {
  translateMode: TranslateMode;
  setTranslateMode: (mode: TranslateMode) => void;
}

const TranslateModeContext = createContext<TranslateModeContextType>({
  translateMode: "off",
  setTranslateMode: () => {}
});

export default TranslateModeContext;
