import React from "react";

interface Props {
  label: string;
  value: string;
}

export default function RightAsideInfoItem(props: Props) {
  return (
    <div className="self-stretch inline-flex justify-between items-center text-slate-800 whitespace-nowrap">
      <div className="justify-center text-sm font-medium leading-none mr-2">
        {props.label}
      </div>
      <div className="justify-center text-sm font-normal leading-none overflow-hidden text-ellipsis whitespace-nowrap">
        {props.value}
      </div>
    </div>
  );
}
