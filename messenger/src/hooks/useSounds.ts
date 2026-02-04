import { SoundsContext } from "@/context/SoundsContext";
import React from "react";

export default function useSounds() {
  return React.useContext(SoundsContext);
}
