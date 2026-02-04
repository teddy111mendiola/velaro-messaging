import useApi from "@/hooks/useApi";
import React from "react";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

interface GroupListItem {
  id: number;
  name: string;
}

export default function GroupSelect(
  props: React.DetailedHTMLProps<
    React.SelectHTMLAttributes<HTMLSelectElement>,
    HTMLSelectElement
  >
) {
  const api = useApi();
  const [groups, setGroups] = React.useState<GroupListItem[]>([]);
  const toastAlert = useToastAlert();

  React.useEffect(() => {
    async function fetchGroups() {
      const response = await api.messaging.get("Groups/List");
      setGroups(await response.json());
      if (!response.ok) {
        toastAlert.displayToast(Severity.Error, "Failed to fetch groups");
      }
    }

    fetchGroups();
  }, [api.messaging, toastAlert]);

  return (
    <select {...props}>
      <option value={""}>No Group</option>
      {groups.map((group) => (
        <option key={group.id} value={group.id}>
          {group.name}
        </option>
      ))}
    </select>
  );
}
