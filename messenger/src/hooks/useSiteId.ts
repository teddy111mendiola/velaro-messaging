import React from "react";
import { RootContext } from "@/context/RootContext";

export default function useSiteId() {
  const context = React.useContext(RootContext);

  return {
    siteId: context.siteId
  };
}
