import usePostchatSurvey from "@/hooks/usePostchatSurvey";
import { LoadingSpinner, SurveySubmission } from "@velaro/velaro-component-lib";
import React, { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import Survey from "../Survey/Survey";
import Header from "@/components/Header";
import useConversationBase from "@/hooks/useConversationBase";
import useApi from "@/hooks/useApi";
import HeaderLandingLink from "@/components/HeaderLandingLink";

export default function ExitedConversation() {
  const { postchatSurvey, loadingPostchatSurvey } = usePostchatSurvey();
  const { conversationBase, update } = useConversationBase();
  const navigate = useNavigate();
  const api = useApi();

  useEffect(() => {
    if (loadingPostchatSurvey) {
      return;
    }

    if (postchatSurvey == null || conversationBase.submittedPostchatSurvey) {
      navigate("/landing");
      return;
    }
  }, [
    conversationBase.submittedPostchatSurvey,
    loadingPostchatSurvey,
    navigate,
    postchatSurvey
  ]);

  if (loadingPostchatSurvey) {
    return <LoadingSpinner />;
  }

  async function submit(submission: SurveySubmission) {
    const result = await api.messaging.post(
      "Messenger/ConversationBase/SubmitSurvey",
      {
        survey: submission,
        conversationBaseId: conversationBase.id
      }
    );

    if (result.status === 200) {
      update({ submittedPostchatSurvey: true });
      navigate("/landing");
      return;
    }

    console.error("Failed to submit survey", result);
  }

  return (
    <>
      <Header logo="none" conversationId={conversationBase.id}>
        <div className="flex items-center py-0.5">
          <HeaderLandingLink />
          <div className="text-sm font-normal font-rubik">Survey</div>
        </div>
      </Header>
      <div className="h-full">
        {postchatSurvey && (
          <Survey
            type="postchat"
            survey={postchatSurvey}
            submitButtonText="Submit"
            submit={submit}
          />
        )}
      </div>
    </>
  );
}
