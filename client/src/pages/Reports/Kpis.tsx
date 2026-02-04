import React from "react";
import Panel from "./Panel";
import { Datapoint } from "./Conversations/ConversationsOverview";

export default function Kpis({ data }: { data: Datapoint[] }) {
  const totalConvos = data.length;
  const openConvos = data.filter((d) => d.status === "Open").length;
  const resolvedConvos = data.filter((d) => d.status === "Resolved").length;
  const missedConvos = data.filter((d) => d.status === "Missed").length;

  return (
    <div className="flex gap-4">
      <Kpi label="Total Conversations" value={totalConvos} />
      <Kpi label="Open Conversations" value={openConvos} />
      <Kpi label="Resolved Conversations" value={resolvedConvos} />
      <Kpi label="Missed Conversations" value={missedConvos} />
    </div>
  );
}

function Kpi({ label, value }: { label: string; value: number }) {
  return (
    <div className="h-full flex flex-col items-left justify-between gap-2 grow">
      <Panel>
        <div className="self-stretch text-sm">{label}</div>
        <div className="text-black text-3xl leading-9">{value}</div>
      </Panel>
    </div>
  );
}
