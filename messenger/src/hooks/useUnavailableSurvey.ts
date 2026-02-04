import useConversationBase from "./useConversationBase";
import useSurvey from "./useSurvey";

export default function useUnavailableSurvey() {
  const { conversationBase } = useConversationBase();
  const { survey, loading } = useSurvey(
    `Messenger/Survey/unavailable/${conversationBase.id}`
  );
  return { unavailableSurvey: survey, loadingUnavailableSurvey: loading };
}
