import StyleConfigContext from "@/context/StyleConfigContext";
import React from "react";

export default function useStyleConfig() {
  return React.useContext(StyleConfigContext);
}
