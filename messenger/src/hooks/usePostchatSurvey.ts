import useConversationBase from "./useConversationBase";
import useSurvey from "./useSurvey";

export default function usePostchatSurvey() {
  const { conversationBase } = useConversationBase();
  const { survey, loading } = useSurvey(
    `Messenger/Survey/postchat/${conversationBase.id}`
  );
  return { postchatSurvey: survey, loadingPostchatSurvey: loading };
}
