import { Agent, ConversationBase, HubMessages, TeamListItem } from "@/types";
import React from "react";

interface Props {
  team: TeamListItem;
  notSelectable: boolean;
  selected?: boolean;
  setTeamInfo(team: TeamListItem): void;
}

export default function TeamItem(props: Props) {
  function activateTeamInfo() {
    props.setTeamInfo(props.team);
  }

  return (
    <>
      {!props.notSelectable && (
        <button
          className={
            props.selected
              ? "hover:bg-cornflower-blue-50 rounded-md bg-cornflower-blue-50"
              : "hover:bg-cornflower-blue-50 rounded-md"
          }
          onClick={() => activateTeamInfo()}
        >
          <div className="flex flex-row w-[352px] pb-2 py-2">
            <div className="flex pr-4"></div>
            <div className="flex w-[280px]">{props.team.name}</div>
          </div>
        </button>
      )}

      {props.notSelectable && (
        <div className="rounded-md">
          <div className="flex flex-row w-[352px] pb-2 py-4">
            <div className="flex w-[280px] text-sm leading-[21px] font-semibold items-center">
              {props.team.name}
            </div>
          </div>
        </div>
      )}
    </>
  );
}
