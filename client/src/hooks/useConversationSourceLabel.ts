import { ConversationSource } from "@/types";

function getConversationSourceLabel(src: ConversationSource) {
  switch (src) {
    case "Facebook":
      return "Facebook";
    case "TwilioSms":
      return "SMS";
    case "Twitter":
      return "Twtitter";
    case "Web":
      return "Web";
    case "TwilioIvr":
      return "IVR";
    default:
      return src;
  }
}

export default function useConversationSourceLabel() {
  return getConversationSourceLabel;
}
