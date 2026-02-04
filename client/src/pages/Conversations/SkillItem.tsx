import { SkillListItem } from "@/types";
import React from "react";

interface Props {
  skill: SkillListItem;
  notSelectable: boolean;
  selected?: boolean;
  setSkillInfo(skill: SkillListItem): void;
}

export default function SkillItem(props: Props) {
  function activateSkillInfo() {
    props.setSkillInfo(props.skill);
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
          onClick={() => activateSkillInfo()}
        >
          <div className="flex flex-row w-[352px] pb-2 py-2">
            <div className="flex pr-4"></div>
            <div className="flex w-[280px]">{props.skill.name}</div>
          </div>
        </button>
      )}

      {props.notSelectable && (
        <div className="rounded-md">
          <div className="flex flex-row w-[352px] pb-2 py-4">
            <div className="flex w-[280px] text-sm leading-[21px] font-semibold items-center">
              {props.skill.name}
            </div>
          </div>
        </div>
      )}
    </>
  );
}
