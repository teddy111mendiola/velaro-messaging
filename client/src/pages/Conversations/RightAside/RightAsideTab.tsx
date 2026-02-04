import React from "react";

interface Props {
  icon: React.ReactNode;
  selected: boolean;
  onSelect: () => void;
}

export default function RightAsideTab(props: Props) {
  return (
    <div
      className={`flex grow px-5 items-center justify-center ${
        props.selected
          ? "border-cornflower-blue-500 text-cornflower-blue-500 border-b-2"
          : "border-b"
      }`}
      onClick={props.onSelect}
    >
      {props.icon}
    </div>
  );
}
