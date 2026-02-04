import { MessengerContext } from "@/context/MessengerContext";
import { useContext } from "react";

export default function useMessenger() {
  return useContext(MessengerContext);
}
