import { FrameVisibility } from "@/types";
import React from "react";

interface Props {
  frameVisibility: FrameVisibility;
  setFrameVisibility: (frameVisibility: FrameVisibility) => void;
}

export const FrameVisibilityContext = React.createContext<Props>({
  frameVisibility: "minimized",
  setFrameVisibility: () => {}
});
