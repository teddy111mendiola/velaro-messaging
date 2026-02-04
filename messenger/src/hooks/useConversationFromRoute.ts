import { useParams } from "react-router-dom";

export default function useConversationIdFromRoute() {
  const { id } = useParams<{ id: string }>();
  return parseInt(id || "0");
}
