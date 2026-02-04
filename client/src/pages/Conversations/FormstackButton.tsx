import React from "react";
import { ConversationBase } from "@/types";
import ResolveConversationModal from "./ResolveConversationModal";
import useTranslations from "@/hooks/useTranslations";
import ChatAssignmentModal from "./ChatAssignmentModal";
import IconPersonAdd from "@/icons/IconPersonAdd";
import IconFormstackLogo from "@/icons/IconFormstackLogo";
import FormstackModal from "./FormstackModal";

interface Props {
  conversation: ConversationBase;
}

export default function FormstackButton(props: Props) {
  const [openAssignmentModal, setOpenFormstackModal] = React.useState(false);
  const translation = useTranslations();

  return (
    <>
      <div className="w-6 h-6 mr-2">
        <button
          className="h-8 w-8 mr-2 pl-1"
          onClick={() => setOpenFormstackModal(true)}
        >
          <div className="flex flex-col items-center">
            <IconFormstackLogo className="" />
            <div className="text-xs"></div>
          </div>
        </button>
      </div>
      {openAssignmentModal && (
        <FormstackModal
          conversation={props.conversation}
          onClose={() => setOpenFormstackModal(false)}
        />
      )}
    </>
  );
}
