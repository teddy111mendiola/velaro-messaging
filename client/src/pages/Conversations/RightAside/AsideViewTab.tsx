import React, { useState } from "react";

interface Props {
  label: string;
  logo?: any;
  selected: boolean;
  onSelect: () => void;
}

export default function AsideViewTab({
  label,
  logo,
  selected,
  onSelect
}: Props) {
  return (
    <button
      className={`h-16 flex flex-col flex-1 items-center justify-center ${
        selected ? "border-b-2 border-cornflower-blue-500" : ""
      } relative group`}
      onClick={onSelect}
    >
      <div className="w-7 h-7 mt-1">
        {typeof logo === "string" ? (
          <img
            src={logo}
            className="w-full h-full object-contain"
            alt={label}
          />
        ) : (
          logo &&
          React.createElement(logo, {
            className: "w-full h-full",
            style: { color: selected ? "rgb(22 112 231)" : "inherit" }
          })
        )}
      </div>

      <div className="absolute bottom-0 left-1/2 transform translate-y-full -translate-x-1/2 mb-2 w-max p-1 text-xs bg-black text-white rounded opacity-0 group-hover:opacity-100 transition-opacity duration-300">
        {label}
        <div className="absolute left-1/2 transform -translate-x-1/2 top-full mt-2 w-0 h-0 border-l-4 border-r-4 border-t-4 border-transparent border-b-black"></div>
      </div>
    </button>
  );
}
