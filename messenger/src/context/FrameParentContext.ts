import Postmate from "@barrman/postmate";
import React from "react";

interface Props {
  frameParent: Postmate.ChildAPI | undefined;
}

export const FrameParentContext = React.createContext<Props>({
  frameParent: undefined
});
