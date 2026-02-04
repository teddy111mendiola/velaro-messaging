import useApi from "@/hooks/useApi";
import { use } from "i18next";
import React, { useEffect } from "react";

export enum Status {
  Open,
  Resolved,
  AutoClose
}

interface Props {
  convoStatus: string;
}

export default function ConversationStatusSelect(props: Props) {
  const api = useApi();

  const statusStyles = {
    Open: "border border-cornflower-blue-500 bg-cornflower-blue-50",
    Resolved: "border border-success-green-500 bg-success-green-50",
    AutoClose: "border border-sweet-orange-500 bg-sweet-orange-50"
  };

  var style = props.convoStatus as keyof typeof Status;
  var activeStyle = statusStyles[style];

  // useEffect(() => {
  //   var style = props.convoStatus as keyof typeof Status;
  //   var activestyle = statusStyles[style];
  // }, [props.convoStatus]);

  return (
    <select
      value={props.convoStatus}
      className={
        "input w-[120px] h-10 rounded-lg border mx-2 p-2 " + activeStyle
      }
    >
      <option>Open</option>
      <option>Resolved</option>
      <option hidden>Auto-Close</option>
    </select>
  );
}
