import { Note } from "@/types";
import React, { useMemo } from "react";
import NotePanel from "./NotePanel";
import AddNoteModal from "../AddNoteModal";

interface Props {
  label: string;
  notes: Note[];
  conversationBaseId?: number;
  onAddNote(text: string): void;
}

export default function Notes(props: Props) {
  const [showAddNoteModal, setShowAddNoteModal] = React.useState(false);
  const [visibleCount, setVisibleCount] = React.useState(2);

  function handleLoadMore() {
    setVisibleCount((prev) => prev + 2);
  }

  const hasMoreNotes = props.notes.length > visibleCount;

  return (
    <div>
      <div className="flex justify-between mb-2">
        <div className="text-slate-800 font-medium text-sm dark:text-white">
          {props.label}
        </div>
        <button
          className="group flex ml-1 items-center hover:text-cornflower-blue-600 hover:bg-cornflower-blue-50 whitespace-nowrap"
          onClick={() => setShowAddNoteModal(true)}
        >
          <i className="fa fa-plus px-1"></i>
          <div className="text-slate-600 font-medium text-sm group-hover:text-cornflower-blue-600">
            Add Note
          </div>
        </button>
        {showAddNoteModal && (
          <AddNoteModal
            onAddNote={props.onAddNote}
            conversationBaseId={props.conversationBaseId}
            onClose={() => setShowAddNoteModal(false)}
          />
        )}
      </div>
      <div className="flex flex-col space-y-4 mb-2">
        {props.notes.slice(0, visibleCount).map((note) => (
          <NotePanel key={note.id} note={note} />
        ))}
      </div>
      <div className="flex justify-center">
        {hasMoreNotes && (
          <button
            className="text-cornflower-blue-500 dark:text-cornflower-blue-200 whitespace-nowrap text-sm font-medium"
            onClick={handleLoadMore}
          >
            See more
          </button>
        )}
      </div>
    </div>
  );
}
