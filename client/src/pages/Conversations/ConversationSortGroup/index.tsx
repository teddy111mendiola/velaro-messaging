import IconBarsFilter from "@/icons/IconBarsFilter";
import React, { useState, useEffect } from "react";
import useTranslations from "@/hooks/useTranslations";
import useInbox from "@/hooks/useInbox";
import SortGroupPanel from "./SortGroupPanel";
import { set } from "lodash";

export default function ConversationSortGroup(Props: {
  showGroupPanel?: boolean;
  setShowGroupPanel?: (show: boolean) => void;
  setShowFilterPanel?: (show: boolean) => void;
}) {
  const [showSortGroupPanel, setShowSortGroupPanel] = useState(false);
  const { settings } = useInbox();
  const translation = useTranslations();

  const sortGroupCount = settings.groupBy === "none" ? 1 : 2;

  return (
    <div className="flex flex-row py-2">
      <div className="relative">
        {sortGroupCount > 0 && (
          <button
            className="flex items-center px-4 py-2 bg-cornflower-blue-500 hover:bg-cornflower-blue-400 rounded-lg text-white"
            onClick={(e) => {
              if (Props.setShowGroupPanel) {
                Props.setShowGroupPanel(!Props.showGroupPanel);
              }
              if (Props.setShowFilterPanel) {
                Props.setShowFilterPanel(false);
              }
              e.stopPropagation();
            }}
          >
            <span className="font-normal text-sm">Sort/Group</span>
            <span className="ml-2 h-6 w-6 bg-white text-cornflower-blue-500 text-xs font-bold rounded-full flex items-center justify-center">
              {sortGroupCount}
            </span>
          </button>
        )}
        {Props.showGroupPanel && (
          <SortGroupPanel
            onClose={() => {
              if (Props.setShowGroupPanel) {
                Props.setShowGroupPanel(false);
              }
            }}
          />
        )}
      </div>
    </div>
  );
}
