import React from "react";

export default function FilePanel() {
  return (
    <div className="bg-white rounded-lg p-4 mb-4">
      <div className="text-sm font-semibold mb-4">File</div>
      <div className="w-full flex flex-col justify-center items-center">
        <div className="text-slate-400 text-xs">There is no file shared.</div>
      </div>
    </div>
  );
}
