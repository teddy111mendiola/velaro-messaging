import React from "react";

export function ActionButton({
  onClick,
  icon,
  text
}: {
  onClick: () => void;
  icon: any;
  text: string;
}) {
  const Icon = icon;
  return (
    <button
      onClick={onClick}
      className="h-9 px-4 py-2.5 bg-white rounded-lg border border-slate-300 justify-center items-center gap-2 flex cursor-pointer hover:border-blue-400 group"
    >
      <Icon className="text-blue-400" />
      <div className="text-center text-slate-800 text-sm font-normal font-['Rubik'] leading-none group-hover:text-blue-400">
        {text}
      </div>
    </button>
  );
}
