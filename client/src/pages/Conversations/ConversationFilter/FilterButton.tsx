import React from "react";

interface Props {
  label: string;
  onClick(): void;
  icon?: React.ReactNode;
}

export default function FilterButton(props: Props) {
  return (
    <button
      onClick={props.onClick}
      className="flex items-center px-6 w-full text-left h-12 hover:bg-slate-gray-100 dark:hover:bg-stone-100"
    >
      <span>{props.label}</span>
      {props.icon && <span className="ml-auto">{props.icon}</span>}
    </button>
  );
}
