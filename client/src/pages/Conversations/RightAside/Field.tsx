import React from "react";

interface Props {
  icon: React.ReactNode;
  value: string;
  onClick: () => void;
  placeholder?: string;
}

export default function Field({ icon, value, onClick, placeholder }: Props) {
  return (
    <div onClick={onClick} className="flex text-sm my-2">
      <div className="text-slate-gray-400 mr-2">{icon}</div>
      {value && (
        <div className="text-slate-gray-800 dark:text-white whitespace-nowrap overflow-hidden text-ellipsis text-sm font-normal">
          {value}
        </div>
      )}
      {!value && (
        <div className="text-slate-gray-400 dark:text-white">{placeholder}</div>
      )}
    </div>
  );
}
