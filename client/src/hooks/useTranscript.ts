import TranscriptContext from "@/context/TranscriptContext";
import React from "react";

export default function useTranscript() {
  return React.useContext(TranscriptContext);
}
