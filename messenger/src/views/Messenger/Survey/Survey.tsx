import React, { FormEvent, useEffect, useState } from "react";
import validate from "@velaro/velaro-shared/src/helpers/validate";
import { getContrastedColor } from "@/util";
import {
  LoadingSpinner,
  Survey,
  SurveyQuestion,
  SurveySubmission
} from "@velaro/velaro-component-lib";
import useApi from "@/hooks/useApi";
import { QuestionInput } from "./QuestionInput";
import useSiteSettings from "@/hooks/useSiteSettings";
import useChatWindow from "@/hooks/useChatWindow";

interface Props {
  survey: Survey;
  type: string;
  submit(submission: SurveySubmission): void;
  submitMessage?: string;
  submitButtonText: string;
  showDisclosure?: boolean;
  backendErrors?: string[];
}

const discloseMessage =
  "For quality and security purposes, this chat may be recorded and stored. By continuing, you consent to this.";

export default function SurveyForm({
  survey,
  type,
  submitMessage,
  submitButtonText,
  showDisclosure,
  backendErrors,
  submit
}: Props) {
  const [answers, setAnswers] = useState<string[]>([
    ...survey.questions.map(() => "")
  ]);
  const [errors, setErrors] = useState<string[]>(backendErrors || []);
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  const [dataDisclosureOptOut, setDataDisclosureOptOut] = useState(false);
  const [loading, setLoading] = useState(true);
  const api = useApi();
  const [submitting, setSubmitting] = useState(false);
  const siteSettings = useSiteSettings();

  useEffect(() => {
    if (backendErrors && backendErrors.length > 0) {
      setErrors(backendErrors);
      setSubmitting(false);
    }
  }, [backendErrors]);

  useEffect(() => {
    async function fetchDisclosureOptOut() {
      const result = await api.messaging.get(
        "Messenger/SiteSettings/DataDisclosureOptOut"
      );
      const optOut = await result.json();
      setDataDisclosureOptOut(optOut);
      setLoading(false);

      //just immediately submit if they've opted out and there are no questions
      if (optOut && survey.questions.length === 0) {
        submit({
          name: `${survey.name} submission`,
          type: type,
          answers: [],
          extractedData: {}
        });
      }
    }
    fetchDisclosureOptOut();
  }, [api.messaging, submit, survey, type]);

  const onSubmit = async function (e: FormEvent<HTMLFormElement>) {
    setSubmitting(true);
    e.preventDefault();
    setErrors([]);
    const errors: string[] = [];
    const data: Record<string, string> = {};
    const results = answers.map((answer, i) => {
      const question = survey.questions[i];

      const errorMessage = validate(answer, question.type, question.required);
      if (errorMessage) {
        errors[i] = errorMessage;
      }

      if (question.variable) {
        data[question.variable] = answer;
      }

      return {
        id: question.id,
        type: question.type,
        question: question.text,
        answer: answer
      };
    });

    if (errors.length > 0) {
      setErrors(errors);
      setSubmitting(false);
      return;
    }

    submit({
      name: `${survey.name} submission`,
      type: type,
      extractedData: data,
      answers: results
    });
  };

  if (loading || (survey.questions.length === 0 && dataDisclosureOptOut)) {
    return (
      <div className="h-full w-full flex items-center justify-center">
        <LoadingSpinner />
      </div>
    );
  }

  const showDisclosureMessage = showDisclosure && !dataDisclosureOptOut;
  const label = `${submitMessage || ""} ${
    showDisclosureMessage ? discloseMessage : ""
  }`.trim();

  return (
    <div className="text-slate-500 text-center text-sm">
      <div className="survey-widget border border-slate-gray-300 m-5 p-5 flex rounded-xl justify-center bg-white relative min-h-[236px]">
        <form onSubmit={onSubmit}>
          {survey.questions.map((q, i) => (
            <QuestionInput
              key={i}
              question={q}
              value={answers[i] || ""}
              error={errors[i] || ""}
              update={(val) => {
                const clone = [...answers];
                clone[i] = val;
                setAnswers(clone);
              }}
            />
          ))}
          <div className="flex flex-col justify-center items-center">
            {label && (
              <div className="pb-4 pt-1 text-xs text-center font-rubik text-slate-gray-500">
                {label}
              </div>
            )}
            <button
              type="submit"
              className="flex justify-center object-center items-center w-36 h-10 rounded-[8px] font-rubik text-sm mb-4"
              style={{
                color: getContrastedColor(styleConfig.backgroundColor),
                background: styleConfig.backgroundColor
              }}
            >
              {submitting ? "Loading..." : submitButtonText}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
