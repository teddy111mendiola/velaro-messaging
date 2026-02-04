import React from "react";
import CallNumberContext from "@/context/CallNumberContext";

export default function useCallNumber() {
  return React.useContext(CallNumberContext);
}
