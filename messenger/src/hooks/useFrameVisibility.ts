import React from "react";
import { FrameVisibilityContext } from "@/context/FrameVisibilityContext";

export default function useFrameVisibility() {
  return React.useContext(FrameVisibilityContext);
}
