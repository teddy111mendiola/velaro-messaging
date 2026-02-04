import React, { useMemo, useState } from "react";
import { Note } from "@/types";
import formatDisplayDate from "@/helpers/formatDisplayDate";
import { ChevronDown, ChevronUp } from "@velaro/velaro-component-lib";
import IconChevronDown from "@/icons/IconChevronDown";
import IconChevronUp from "@/icons/IconChevronUp";

interface Props {
  note: Note;
}

export default function NotePanel(props: Props) {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <div className="flex flex-col justify-start items-start gap-2 bg-slate-100 rounded-lg px-3 py-2 w-full">
      <div
        className="flex justify-between items-center cursor-pointer w-full"
        onClick={() => setIsOpen(!isOpen)}
      >
        <div className="flex whitespace-nowrap overflow-hidden text-ellipsis">
          <div className="text-slate-600 text-sm font-normal mr-1">
            {props.note.user}
          </div>
          <div className="text-slate-600 mr-1">{"•"}</div>
          <div className="text-slate-600 text-sm font-normal">
            {formatDisplayDate(props.note.date)}
          </div>
        </div>
        <div>
          {isOpen ? (
            <IconChevronUp className="text-slate-500" />
          ) : (
            <IconChevronDown className="text-slate-500" />
          )}
        </div>
      </div>
      <div
        className={`text-sm font-normal text-slate-800 w-full  ${
          !isOpen
            ? "truncate overflow-hidden whitespace-nowrap"
            : "break-words whitespace-normal"
        }`}
        dangerouslySetInnerHTML={{ __html: props.note.text }}
      ></div>
    </div>
  );
}
