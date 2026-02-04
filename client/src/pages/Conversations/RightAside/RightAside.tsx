import * as React from "react";
import LoadingSpinner from "@velaro/velaro-shared/src/components/LoadingSpinner";
import { ConversationBase, CrmConfigDetail } from "@/types";
import ContactPanel from "./ContactPanel";
import ConversationDetailsPanel from "./ConversationDetailsPanel";
import NetSuitePanel from "./NetSuitePanel/NetSuitePanel";
import { useCallback, useEffect, useState } from "react";
import useApi from "@/hooks/useApi";
import SurveySubmissions from "./SurveySubmissions";
import useToastAlert from "@/hooks/useToastAlert";
import { useResizeFrame } from "@/hooks/useResizeFrame";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";
import useTranslations from "@/hooks/useTranslations";
import RightAsideTab from "./RightAsideTab";
import IconUser01 from "@/icons/IconUser01";
import IconNetsuite from "@/icons/IconNetsuite";

interface Props {
  conversation: ConversationBase;
  updateConversation(conversation: ConversationBase): void;
}

type tab = "Contact" | "NetSuite" | "Ticket" | "KnowledgeBase";

export default function RightAside(props: Props) {
  const [selectedTab, setSelectedTab] = useState<tab>("Contact");
  const [crmConfigs, setCrmConfigs] = useState<CrmConfigDetail[]>([]);
  const api = useApi();
  const toastAlert = useToastAlert();
  const translation = useTranslations();

  const { width, onMouseDown } = useResizeFrame("left", 400);

  useEffect(() => {
    async function fetchCrmConfigs() {
      const resp = await api.messaging.get("Integration/Crms");

      if (!resp.ok) {
        toastAlert.displayToast(
          Severity.Error,
          "an unexpected error occurred while fetching crm configs"
        );
        return;
      }

      setCrmConfigs((await resp.json()) as CrmConfigDetail[]);
    }

    fetchCrmConfigs();
  }, [api.messaging, toastAlert]);

  const renderTabContent = useCallback(() => {
    //there is a the foundation started for a CRM tab that would have a dropdown to select the CRM
    //look at CrmPanel.tsx
    let panels = [];
    switch (selectedTab) {
      case "Contact":
        panels = [
          <ContactPanel
            key={0}
            contactUpdated={(contact) =>
              props.updateConversation({
                ...props.conversation,
                contact: contact
              })
            }
            contact={props.conversation.contact}
            conversation={props.conversation}
          />,
          <ConversationDetailsPanel
            key={1}
            conversation={props.conversation}
          />,
          <SurveySubmissions
            key={2}
            conversationBaseId={props.conversation.id}
          />
        ];
        break;
      case "NetSuite":
        panels = [
          <NetSuitePanel
            key={0}
            contact={props.conversation.contact}
            conversation={props.conversation}
          />
        ];
        break;
      case "Ticket":
        panels = [
          <NetSuitePanel
            key={0}
            contact={props.conversation.contact}
            conversation={props.conversation}
          />
        ];

        break;
      case "KnowledgeBase":
        panels = [
          <NetSuitePanel
            key={0}
            contact={props.conversation.contact}
            conversation={props.conversation}
          />
        ];
        break;
    }

    return panels.map((panel, i) => (
      <div key={i}>
        {panel}
        <div className="mx-4 border-b border-gray-200" />
      </div>
    ));
  }, [props, selectedTab]);

  if (!props.conversation.contact || !props.conversation.contact.id) {
    return (
      <div className="flex mt-16 items-center justify-center">
        <LoadingSpinner />
      </div>
    );
  }

  //using crmConfigs to know if tabs are needed. will need to add additional logic if non-crm tabs are added to app
  return (
    <>
      <div
        onMouseDown={onMouseDown}
        className="h-full w-[1px] border-l cursor-col-resize flex-grow"
      ></div>
      <div
        style={{ width: width + "px" }}
        className="right-aside-container w-96 flex-none bg-white flex flex-col"
      >
        <div className="sticky top-0 z-10 flex h-20 w-full bg-white">
          <RightAsideTab
            icon={<IconUser01 />}
            selected={selectedTab === "Contact"}
            onSelect={() => setSelectedTab("Contact")}
          />
          {/* <RightAsideTab
              icon={<IconTicket />}
              selected={selectedTab === "Ticket"}
              onSelect={() => setSelectedTab("Ticket")}
            />
            <RightAsideTab
              icon={<IconBookOpen01 />}
              selected={selectedTab === "KnowledgeBase"}
              onSelect={() => setSelectedTab("KnowledgeBase")}
            /> */}
          <RightAsideTab
            icon={<IconNetsuite />}
            selected={selectedTab === "NetSuite"}
            onSelect={() => setSelectedTab("NetSuite")}
          />
        </div>
        <div className="flex-1 overflow-auto">{renderTabContent()}</div>
      </div>
    </>
  );
}
