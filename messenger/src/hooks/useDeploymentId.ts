import React from "react";
import { RootContext } from "@/context/RootContext";

export default function useDeploymentId() {
  const context = React.useContext(RootContext);

  return {
    deploymentId: context.deploymentId
  };
}
