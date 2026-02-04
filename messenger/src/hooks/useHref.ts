import React from "react";
import { RootContext } from "@/context/RootContext";

export default function useHref() {
  const context = React.useContext(RootContext);

  return {
    href: context.href
  };
}
