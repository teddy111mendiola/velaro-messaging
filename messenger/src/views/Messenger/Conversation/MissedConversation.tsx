import useUnavailableSurvey from "@/hooks/useUnavailableSurvey";
import { LoadingSpinner, SurveySubmission } from "@velaro/velaro-component-lib";
import React from "react";
import { useNavigate } from "react-router-dom";
import Survey from "../Survey/Survey";
import Header from "@/components/Header";
import useConversationBase from "@/hooks/useConversationBase";
import useApi from "@/hooks/useApi";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import useConversations from "@/hooks/useConversations";
import { getContrastedColor } from "@/util";
import useChatWindow from "@/hooks/useChatWindow";

export default function MissedConversation() {
  const { unavailableSurvey, loadingUnavailableSurvey } =
    useUnavailableSurvey();
  const { setRecentConversations } = useConversations();
  const { conversationBase, update } = useConversationBase();
  const navigate = useNavigate();
  const api = useApi();
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;

  if (loadingUnavailableSurvey) {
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

    if (result.status !== 200) {
      console.error("Failed to submit survey", result);
      return;
    }

    exit();
  }

  async function exit() {
    await api.messaging.post(
      `Messenger/Activity/VisitorLeftChat/${conversationBase.id}`
    );

    setRecentConversations((prev) =>
      prev.map((conversation) =>
        conversation.id === conversationBase.id
          ? { ...conversation, contactStatus: "Exited" }
          : conversation
      )
    );
    update({ submittedUnavailableSurvey: true, contactStatus: "Exited" });
    navigate("/landing");
  }

  return (
    <>
      <Header logo="none">
        <div className="flex items-center py-0.5">
          <HeaderLandingLink />
          <div className="text-sm font-normal font-rubik">Survey</div>
        </div>
      </Header>
      <div className="h-full">
        {unavailableSurvey && (
          <Survey
            type="unavailable"
            survey={unavailableSurvey}
            submitButtonText="Submit"
            submit={submit}
          />
        )}

        {!unavailableSurvey && (
          <div className="flex flex-col items-center justify-center h-full">
            <div className="text-center text-lg font-semibold font-rubik">
              {"We're sorry we missed you!"}
            </div>
            <button
              onClick={exit}
              className="flex justify-center object-center items-center w-36 h-10 rounded-[8px] font-rubik text-sm"
              style={{
                color: getContrastedColor(styleConfig.backgroundColor),
                background: styleConfig.backgroundColor
              }}
            >
              {"Return"}
            </button>
          </div>
        )}
      </div>
    </>
  );
}
