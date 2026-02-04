import MessagesContext from "@/context/MessagesContext";
import { useContext } from "react";

export default function useMessages() {
  return useContext(MessagesContext);
}
