import useTranslations from "@/hooks/useTranslations";
import IconSearch from "@/icons/IconSearch";
import { ConversationBase, Agent } from "@/types";
import React from "react";
import IconClose from "@velaro/velaro-shared/src/icons/IconClose";
import useApi from "@/hooks/useApi";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";
import { Avatar } from "@velaro/velaro-component-lib";
import useProfile from "@/hooks/useProfile";

interface Props {
  conversation: ConversationBase;
  onClose(): void;
}

export default function AgentAvailabilityPopover(props: Props) {
  const [searchFilter, setSearchFilter] = React.useState("");
  const translation = useTranslations();
  const [agents, setAgents] = React.useState<Agent[]>([]);
  const [selectedAgent, setSelectedAgent] = React.useState<Agent | null>();
  const { profile } = useProfile();

  const api = useApi();
  const toastAlert = useToastAlert();

  React.useEffect(() => {
    async function fetchAgents() {
      let url = `Users/List/`;
      if (!profile.roles?.includes("Administrator")) {
        url += `${props.conversation.groupId}`;
      }
      const response = await api.messaging.get(url);
      if (!response.ok) {
        toastAlert.displayToast(Severity.Error, "Failed to fetch agents");
      }
      setAgents(await response.json());
    }

    fetchAgents();
  }, [api.messaging, profile.roles, props.conversation.groupId, toastAlert]);

  return (
    <div
      className="
        absolute right-4 top-full mt-2 z-50
        w-[300px] max-h-[400px]
        bg-white rounded-2xl border border-slate-gray-200
        shadow-lg p-2
      "
    >
      <div className="flex pb-2 px-2 items-center">
        <div className="text-base font-semibold text-slate-800">
          Agent Availability
        </div>
        <button
          className="ml-auto h-10 w-6  justify-end items-center"
          onClick={() => props.onClose()}
        >
          <div className="w-6 h-6">
            <IconClose className="h-6" />
          </div>
        </button>
      </div>
      <div className="flex">
        <div className="mb-6 grow shrink basis-0 p-3 bg-white rounded-lg border border-zinc-200 justify-between items-center flex">
          <input
            className="h-6 pl-2  font-normal font-['Rubik'] leading-normal border-none border-0 outline-none w-full"
            placeholder={translation.key("search")}
            onChange={(e) => setSearchFilter(e.target.value)}
          />
          <div className="justify-center items-center flex">
            <div className="w-6 h-6 pr-2 relative text-slate-gray-200">
              <IconSearch />
            </div>
          </div>
        </div>
      </div>
      <div className="w-full px-2 max-h-[260px] overflow-y-auto flex flex-col gap-2">
        {agents
          .filter((x) => x.displayName.toLowerCase().includes(searchFilter))
          .map((agent) => (
            <AgentItem agent={agent} key={agent.id} />
          ))}
      </div>
    </div>
  );
}
interface AgentItemProps {
  agent: Agent;
}
const statusColorMap: Record<string, string> = {
  Available: "success-500",
  Away: "sweet-orange-500",
  Offline: "slate-500"
};

function AgentItem({ agent }: AgentItemProps) {
  const bgKey = statusColorMap[agent.status] ?? "slate-500";
  const availabilityClass = `bg-${bgKey}`;

  return (
    <div className="rounded-md w-full">
      <div className="flex items-center w-full p-2">
        <div className="shrink-0 pr-4">
          <span className={`block w-2 h-2 rounded-full ${availabilityClass}`} />
        </div>
        <div className="pr-4">
          <Avatar name={agent.displayName} url={agent.picture} size={24} />
        </div>
        <div className="flex-1 text-sm leading-[21px] text-slate-800">
          {agent.displayName}
        </div>
      </div>
    </div>
  );
}
