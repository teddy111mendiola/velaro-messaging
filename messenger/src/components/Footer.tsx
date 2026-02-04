import React from "react";

interface Props {
  children: React.ReactNode;
}

export default function Footer(props: Props) {
  return (
    <div className="p-1 bg-white">
      <div className="m-auto p-1 justify-center text-center text-slate-gray-400">
        {props.children}
      </div>
    </div>
  );
}
