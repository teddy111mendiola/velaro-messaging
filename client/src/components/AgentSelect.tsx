import useApi from "@/hooks/useApi";
import sortBy from "lodash/sortBy";
import startCase from "lodash/startCase";
import React from "react";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

interface AgentListItem {
  id: number;
  userName: string;
  name: string;
  picture: string;
}

interface Props {
  defaultText?: string;
}

export default function AgentSelect(
  props: Props &
    React.DetailedHTMLProps<
      React.SelectHTMLAttributes<HTMLSelectElement>,
      HTMLSelectElement
    >
) {
  const { defaultText, ...rest } = props;
  const api = useApi();
  const [agents, setAgents] = React.useState<AgentListItem[]>([]);
  const toastAlert = useToastAlert();

  React.useEffect(() => {
    async function fetchAgents() {
      const response = await api.messaging.get("Users/List");
      setAgents(await response.json());
      if (!response.ok) {
        toastAlert.displayToast(Severity.Error, "Failed to fetch agents");
      }
    }

    fetchAgents();
  }, [api.messaging, toastAlert]);

  const sortedList = React.useMemo(() => {
    const list = agents.map((agent) => {
      let value = agent.userName;

      if (agent.name) {
        value = startCase(agent.name);
      }

      return {
        key: agent.id,
        value
      };
    });

    return sortBy(list, "value");
  }, [agents]);

  return (
    <select {...rest}>
      <option value="">{defaultText || "No Agent"}</option>
      {sortedList.map((item) => (
        <option key={item.key} value={item.key}>
          {item.value}
        </option>
      ))}
    </select>
  );
}
