import { InboxFilters } from "@/types";
import {
  Checkbox,
  ChevronRight,
  ChevronUp
} from "@velaro/velaro-component-lib";
import React, { useState } from "react";

interface Props {
  title: string;
  category: keyof InboxFilters;
  options: { label: string; value: string }[];
  filters: InboxFilters;
  toggleFilter(category: keyof InboxFilters, value: string): void;
}

export default function FilterSection(props: Props) {
  const [isOpen, setIsOpen] = useState(true);

  function isChecked(value: string): boolean {
    const filters = props.filters[props.category] as string[];
    return filters.includes(value);
  }

  function formattedSelectedFilters(): string {
    const filters = props.filters[props.category] as string[];
    const replacements: Record<string, string> = {
      Web: "Chat",
      AutoClosed: "Auto Closed",
      ContactExited: "Contact Exited",
      TwilioSms: "SMS",
      BotChat: "Bot",
      Incoming: "Unassigned",
      Assigned: "Agent"
    };
    return filters.length > 0
      ? filters.map((f) => replacements[f] ?? f).join(", ")
      : "No filters selected";
  }

  return (
    <div className="w-full">
      <div
        className="flex justify-between items-center cursor-pointer w-full"
        onClick={(e) => {
          setIsOpen(!isOpen);
          e.stopPropagation();
        }}
      >
        <div className="text-sm font-normal text-slate-800">{props.title}</div>
        {isOpen ? (
          <ChevronUp className="text-slate-500" />
        ) : (
          <div className="flex overflow-hidden text-ellipsis whitespace-nowrap items-center ml-2">
            <div className="text-slate-400 truncate max-w-[150px]">
              {formattedSelectedFilters()}
            </div>
            <ChevronRight className="text-slate-500" />
          </div>
        )}
      </div>
      {isOpen && (
        <div className="flex justify-between mt-2 text-sm font-normal text-slate-800 mb-4">
          <div className="w-1/2">
            {props.options
              .slice(0, Math.ceil(props.options.length / 2))
              .map((opt) => (
                <label key={opt.value} className="flex items-center gap-2 mt-4">
                  <Checkbox
                    checked={isChecked(opt.value)}
                    onClick={(e) => {
                      props.toggleFilter(props.category, opt.value);
                      e.stopPropagation();
                    }}
                  />
                  <span>{opt.label}</span>
                </label>
              ))}
          </div>
          <div className="w-1/2 flex justify-start">
            <div>
              {props.options
                .slice(Math.ceil(props.options.length / 2))
                .map((opt) => (
                  <label
                    key={opt.value}
                    className="flex items-center gap-2 mt-4"
                  >
                    <Checkbox
                      checked={isChecked(opt.value)}
                      onClick={(e) => {
                        props.toggleFilter(props.category, opt.value);
                        e.stopPropagation();
                      }}
                    />
                    <span>{opt.label}</span>
                  </label>
                ))}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
