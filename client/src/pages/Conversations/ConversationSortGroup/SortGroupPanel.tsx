import useInbox from "@/hooks/useInbox";
import { InboxGroupBy, InboxSortBy } from "@/types";
import { Check } from "@velaro/velaro-component-lib";
import React, { useEffect, useRef, useState } from "react";

interface Props {
  onClose: () => void;
}

export default function SortGroupPanel(props: Props) {
  const { settings, setSettings } = useInbox();
  const [selectedSort, setSelectedSort] = useState<InboxSortBy>(
    settings.sortBy
  );
  const [selectedGroup, setSelectedGroup] = useState<InboxGroupBy>(
    settings.groupBy
  );

  const sortOptions: InboxSortBy[] = [
    "newest",
    "oldest",
    "longest",
    "priority"
  ];

  function handleSortChange(value: InboxSortBy) {
    const newSettings = { ...settings };
    setSelectedSort(value);
    newSettings.sortBy = value;
    setSettings(newSettings);
  }

  function handleGroupChange(value: InboxGroupBy) {
    const newSettings = { ...settings };
    setSelectedGroup(value);
    newSettings.groupBy = value;
    setSettings(newSettings);
  }

  const groupOptions: InboxGroupBy[] = ["none", "agent", "status", "channel"];

  const menuRef = useRef<HTMLDivElement>(null);

  const replacements: Record<InboxSortBy | InboxGroupBy, string> = {
    newest: "Newest",
    oldest: "Oldest",
    longest: "Longest",
    priority: "Priority",
    none: "None",
    agent: "Agent",
    status: "Status",
    channel: "Channel"
  };

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        props.onClose();
      }
    };

    document.body.addEventListener("click", handleClickOutside);

    return () => {
      document.body.removeEventListener("click", handleClickOutside);
    };
  }, [props]);

  const renderSortOption = (value: InboxSortBy, selected: boolean) => (
    <button
      key={value}
      onClick={() => handleSortChange(value)}
      className={`flex items-center justify-between w-full text-left px-4 py-2 rounded-md ${
        selected
          ? "bg-cornflower-blue-50 text-cornflower-blue-500 font-normal"
          : "text-slate-800 hover:bg-slate-100"
      }`}
    >
      <span>{replacements[value]}</span>
      {selected && <Check className="w-4 h-4" />}
    </button>
  );

  const renderGroupOption = (value: InboxGroupBy, selected: boolean) => (
    <button
      key={value}
      onClick={() => handleGroupChange(value)}
      className={`flex items-center justify-between w-full text-left px-4 py-2 rounded-md ${
        selected
          ? "bg-cornflower-blue-50 text-cornflower-blue-500 font-normal"
          : "text-slate-800 hover:bg-slate-100"
      }`}
    >
      <span>{replacements[value]}</span>
      {selected && <Check className="w-4 h-4" />}
    </button>
  );

  return (
    <div
      ref={menuRef}
      className="absolute top-10 left-0 w-[200px] p-4 z-10 bg-white dark:bg-slate-800 rounded-lg shadow-[0px_2px_12px_0px_rgba(30,41,59,0.25)] outline outline-1 outline-slate-300 flex flex-col justify-start items-start gap-2 overflow-hidden"
    >
      <div className="w-full">
        <div className="pb-1 text-sm font-medium text-slate-800">Sort by</div>
        <div className="space-y-1">
          {sortOptions.map((option) =>
            renderSortOption(option, selectedSort === option)
          )}
        </div>
      </div>

      <div className="w-full border-t border-gray-200 pt-2">
        <div className="pb-1 text-sm font-medium text-slate-800">Group by</div>
        <div className="space-y-1">
          {groupOptions.map((option) =>
            renderGroupOption(option, selectedGroup === option)
          )}
        </div>
      </div>
    </div>
  );
}
