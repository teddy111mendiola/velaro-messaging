import { ScreenSizeContext } from "@/context/ScreenSizeContext";
import { useContext } from "react";

export default function useScreenSize() {
  return useContext(ScreenSizeContext);
}
