import useConversationNotes from "@/hooks/useConversationNotes";
import useConversationTags from "@/hooks/useConversationTags";
import useConversationAttributes from "@/hooks/useConversationAttributes";
import React from "react";
import Notes from "../Notes";
import Tags from "../Tags";
import Panel from "./Panel";
import Attributes from "./ConversationAttributes";
import useTranslations from "@/hooks/useTranslations";
import RightAsideInfoItem from "./RightAsideInfoItem";
import { ConversationBase } from "@/types";
import { getLanguageName } from "@/utils/languageNames";

interface Props {
  conversation: ConversationBase;
}

export default function ConversationDetailsPanel(props: Props) {
  const conversationNotes = useConversationNotes(props.conversation.id);
  const conversationTags = useConversationTags(props.conversation.id);
  const { conversationAttributes } = useConversationAttributes(
    props.conversation.id
  );
  const translation = useTranslations();

  return (
    <Panel title={"Conversation Details"}>
      <div className="px-4">
        <div className="flex flex-col p-4 bg-slate-100 rounded-lg justify-start items-start gap-4 mb-4">
          <RightAsideInfoItem label="ID" value={"#" + props.conversation.id} />
          <RightAsideInfoItem
            label="Subject"
            value={props.conversation.topic || "No Subject"}
          />
          {/* <RightAsideInfoItem label="AI Chatbot" value={"None"} /> */}
          <RightAsideInfoItem
            label="Assignee"
            value={
              props.conversation.assignedUser?.name ||
              props.conversation.assignedBotName ||
              "Unassigned"
            }
          />
          <RightAsideInfoItem
            label="Customer Language"
            value={getLanguageName(props.conversation.contact?.language || 'en')}
          />
          {props.conversation.geoCountryCode && (
            <RightAsideInfoItem
              label="Country"
              value={
                new Intl.DisplayNames(["en"], { type: "region" }).of(
                  props.conversation.geoCountryCode || ""
                ) ||
                props.conversation.geoCountryCode ||
                ""
              }
            />
          )}
          {props.conversation.geoCountryCode && (
            <RightAsideInfoItem
              label="City"
              value={props.conversation.cityName || "N/A"}
            />
          )}
          {props.conversation.ipAddress && (
            <RightAsideInfoItem label="IP Address" value={props.conversation.ipAddress} />
          )}
          {props.conversation.latitude != null && props.conversation.longitude != null && (
            <RightAsideInfoItem
              label="Coordinates"
              value={`${props.conversation.latitude}, ${props.conversation.longitude}`}
            />
          )}
        </div>
        {props.conversation.ivrErrorCode && (
          <div className="mb-4">
            <div className="p-4 bg-red-50 border border-red-200 rounded-lg">
              <div className="flex items-start gap-2">
                <svg
                  className="w-5 h-5 text-red-600 mt-0.5 flex-shrink-0"
                  fill="currentColor"
                  viewBox="0 0 20 20"
                >
                  <path
                    fillRule="evenodd"
                    d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z"
                    clipRule="evenodd"
                  />
                </svg>
                <div className="flex-1">
                  <h4 className="text-sm font-semibold text-red-800 mb-1">
                    IVR Call Failed
                  </h4>
                  <p className="text-sm text-red-700 mb-2">
                    <span className="font-medium">Error Code:</span>{" "}
                    {props.conversation.ivrErrorCode}
                  </p>
                  <p className="text-sm text-red-700">
                    {props.conversation.ivrErrorMessage}
                  </p>
                  {props.conversation.ivrErrorTimestamp && (
                    <p className="text-xs text-red-600 mt-2">
                      {new Date(
                        props.conversation.ivrErrorTimestamp
                      ).toLocaleString()}
                    </p>
                  )}
                </div>
              </div>
            </div>
          </div>
        )}
        <div className="mb-4">
          <Notes
            label={translation.key("notes")}
            notes={conversationNotes.data}
            onAddNote={conversationNotes.add}
            conversationBaseId={props.conversation.id}
          />
        </div>
        <div className="mb-4">
          <Tags
            label={translation.key("tags")}
            allTags={conversationTags.all}
            selectedTags={conversationTags.selected}
            onSave={conversationTags.save}
            onRemove={conversationTags.remove}
            createTag={conversationTags.create}
            updateTag={conversationTags.update}
            saving={conversationTags.saving}
          />
        </div>
        {/* <div className="">
          <Attributes attributes={conversationAttributes} />
        </div> */}
      </div>
    </Panel>
  );
}
