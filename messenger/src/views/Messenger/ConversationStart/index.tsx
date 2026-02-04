import React, { useCallback, useState } from "react";
import { useNavigate } from "react-router-dom";
import Header from "@/components/Header";
import useApi from "@/hooks/useApi";
import useContactId from "@/hooks/useContactId";
import DefaultFooter from "@/components/DefaultFooterContent";
import LoadingSpinner from "@velaro/velaro-shared/src/components/LoadingSpinner";
import useConnection from "@/hooks/useConnection";
import useCallNumber from "@/hooks/useCallNumber";
import usePrechatSurvey from "@/hooks/usePrechatSurvey";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import ChannelsWidget from "@/views/Messenger/Landing/ChannelsWidget";
import Survey from "@/views/Messenger/Survey/Survey";
import { SurveySubmission } from "@velaro/velaro-component-lib";

export default function ConversationStart() {
  const api = useApi();
  const navigate = useNavigate();
  const { setContactId } = useContactId();
  const [starting, setStarting] = useState(false);
  const { prechatSurvey, loadingPrechatSurvey } = usePrechatSurvey();
  const [error, setError] = useState("");
  const { start: startHubConnection } = useConnection();
  const urlParams = new URLSearchParams(window.location.search);
  const deploymentId = urlParams.get("deploymentId") || "";
  const language = navigator.language;
  const { phoneNumber } = useCallNumber();
  const [surveyErrors, setSurveyErrors] = useState([]);

  const startConversation = useCallback(
    async (surveySubmissionForm?: SurveySubmission) => {
      if (starting) {
        return;
      }

      if (!deploymentId) {
        alert("No deploymentId given.");
        return;
      }
      setSurveyErrors([]);
      setStarting(true);

      await startHubConnection();

      let action = "Conversations";

      if (phoneNumber) {
        action = "Calls";
      }

      try {
        const response = await api.messaging.post(`Messenger/${action}`, {
          deploymentId,
          surveySubmissionForm,
          language,
          phoneNumber: phoneNumber || ""
        });
        if (response.ok) {
          const data = await response.json();
          navigate(`/conversation/${data.conversationBaseId}`);
          setContactId(data.contactId);
        } else {
          const error = await response.json();

          if (error.surveyErrors) {
            setSurveyErrors(error.surveyErrors);
            setStarting(false);
            return;
          }

          console.error(error);
          const errorMessage = getErrorMessage(error);
          setError(errorMessage);
        }
      } catch (error: any) {
        setError("An unexpected error occurred. Please try again.");
      }
    },
    [
      api.messaging,
      deploymentId,
      language,
      navigate,
      phoneNumber,
      setContactId,
      startHubConnection,
      starting
    ]
  );

  function getErrorMessage(error: any) {
    switch (error.errorCode) {
      case "email_blocked":
        return "An institutional email address is required.";
      default:
        return error.message || "Something went wrong. Please try again.";
    }
  }

  if (error) {
    return (
      <div className="h-full flex justify-center items-center text-red-600 p-6">
        {error}
      </div>
    );
  }

  if (starting || loadingPrechatSurvey) {
    return (
      <div className="h-full flex justify-center items-center">
        <LoadingSpinner />
      </div>
    );
  }

  return (
    <div className="conversation-start h-full w-full flex flex-col">
      <div className="flex-none">
        <Header logo="none">
          <div className="flex">
            <HeaderLandingLink />
            <div className="flex">
              <div className="flex items-center">
                <div>Begin Chat</div>
              </div>
            </div>
          </div>
        </Header>
      </div>
      <div className="flex-1 animated overflow-hidden fade-in">
        <div className="h-full overflow-y-auto p-4">
          {prechatSurvey && (
            <Survey
              type="prechat"
              survey={prechatSurvey}
              submitMessage="By submitting, you agree to share your data for communication
              purposes as detailed in our Privacy Policy."
              submitButtonText="Start chatting"
              showDisclosure={true}
              submit={startConversation}
              backendErrors={surveyErrors}
            />
          )}
          {!prechatSurvey && (
            <Survey
              type="consent-button"
              survey={{ id: 0, name: "consent-button", questions: [] }}
              submitButtonText="Start chatting"
              showDisclosure={true}
              submit={startConversation}
            />
          )}
        </div>
      </div>
      <div className=" bottom-0">
        <ChannelsWidget />
      </div>
      <div>
        <DefaultFooter />
      </div>
    </div>
  );
}
