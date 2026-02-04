import useSurvey from "@/hooks/useSurvey";

export default function usePrechatSurvey() {
  const { survey, loading } = useSurvey("Messenger/Survey/prechat");
  return { prechatSurvey: survey, loadingPrechatSurvey: loading };
}
