import GroupSelect from "@/components/GroupSelect";
import useApi from "@/hooks/useApi";
import React from "react";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

interface Props {
  conversationBaseId: number;
  onSuccess(): void;
}

export default function AssignGroup({ conversationBaseId, onSuccess }: Props) {
  const [groupId, setGroupId] = React.useState("");
  const api = useApi();
  const toastAlert = useToastAlert();

  async function assignGroup() {
    const response = await api.messaging.post("AssignGroup", {
      groupId,
      conversationBaseId
    });

    if (!response.ok) {
      toastAlert.displayToast(Severity.Error, "Group assignment failed.");
    } else {
      onSuccess();
      toastAlert.displayToast(Severity.Success, "Group successfully assigned");
    }
  }

  return (
    <form
      onSubmit={(e) => {
        e.preventDefault();
        assignGroup();
      }}
    >
      <div>Assign to Group:</div>
      <div className="flex">
        <GroupSelect
          className="input h-10 flex-1 mr-2"
          value={groupId}
          onChange={(e) => setGroupId(e.currentTarget.value)}
        />
        <button className="btn-green h-10 flex-none">Assign</button>
      </div>
    </form>
  );
}
