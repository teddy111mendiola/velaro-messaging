import { useContext } from "react";
import TranslateModeContext from "@/context/TranslateModeContext";

export default function useTranslateMode() {
  return useContext(TranslateModeContext);
}
