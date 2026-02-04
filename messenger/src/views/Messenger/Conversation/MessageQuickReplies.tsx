import React from "react";

interface Props {
  quickReplies: string[];
  onClick(value: string): void;
  onLoad: () => void;
}

export default function MessageQuickReplies({
  quickReplies,
  onClick,
  onLoad
}: Props) {
  React.useEffect(() => {
    onLoad();
  }, [onLoad]);

  if (quickReplies.length == 0) {
    return null;
  }

  return (
    <div className="flex items-end right-0 flex-col justify-center gap-2 px-2 pb-4">
      {quickReplies.map((q, i) => (
        <button
          onClick={() => onClick(q)}
          className="text-sm font-medium font-rubik text-cornflower-blue-500 border-cornflower-blue-500 border-[1.5px] cursor-pointer p-2 rounded-lg hover:bg-cornflower-blue-50 overflow-hidden bg-white break-all"
          key={i}
        >
          {q}
        </button>
      ))}
    </div>
  );
}
