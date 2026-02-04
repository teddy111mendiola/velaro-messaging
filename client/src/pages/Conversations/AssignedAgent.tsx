import React from "react";
import AgentSelect from "@/components/AgentSelect";
import useApi from "@/hooks/useApi";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

interface Props {
  conversationBaseId: number;
  assignedUserId?: number;
}

export default function AssignedAgent(props: Props) {
  const [assignedUserId, setAssignedUserId] = React.useState<number>();
  const api = useApi();
  const toastAlert = useToastAlert();

  React.useEffect(() => {
    setAssignedUserId(props.assignedUserId);
  }, [props.assignedUserId]);

  async function assignAgent(userId: number) {
    const response = await api.messaging.post("AssignAgent", {
      userId,
      conversationBaseId: props.conversationBaseId
    });

    if (!response.ok) {
      if (response.status === 400) {
        alert(await response.text());
      } else {
        toastAlert.displayToast(
          Severity.Error,
          "an unexpected error has occurred"
        );
      }
    } else {
      // onSuccess();
      toastAlert.displayToast(Severity.Success, "Agent assigned");
    }
  }

  return (
    <div>
      <div>Assign to agent:</div>
      <AgentSelect
        className="border px-2 py-1 rounded"
        defaultText="Unassigned"
        value={assignedUserId}
        onChange={(e) => {
          // todo:
          // setAssignedUserId(assignedUserId);
          // assignAgent(e.currentTarget.value);
        }}
      />
    </div>
  );
}
