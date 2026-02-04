import { FrameParentContext } from "@/context/FrameParentContext";
import React from "react";

export default function useFrameParent() {
  return React.useContext(FrameParentContext);
}
