import IconBarsFilter from "@/icons/IconBarsFilter";
import React, { useState, useEffect } from "react";
import useTranslations from "@/hooks/useTranslations";
import FilterPanel from "./FilterPanel";
import useInbox from "@/hooks/useInbox";

export default function ConversationFilter(Props: {
  showFilterPanel?: boolean;
  setShowFilterPanel?: (show: boolean) => void; // Add this
  setShowSortGroupPanel?: (show: boolean) => void;
}) {
  const { settings } = useInbox();
  const translation = useTranslations();
  const filterCount = Object.values(settings.filters).reduce(
    (count, filter) => count + filter.length,
    0
  );

  return (
    <div className="flex flex-row py-2">
      <div className="relative">
        {filterCount > 0 && (
          <button
            className="flex items-center px-4 py-2 bg-cornflower-blue-500 hover:bg-cornflower-blue-400 rounded-lg text-white"
            onClick={(e) => {
              if (Props.setShowFilterPanel) {
                Props.setShowFilterPanel(!Props.showFilterPanel);
              }
              if (Props.setShowSortGroupPanel) {
                Props.setShowSortGroupPanel(false);
              }
              e.stopPropagation();
            }}
          >
            <IconBarsFilter
              className="mr-2"
              style={{ height: "18px", width: "18px" }}
            />
            <span className="font-normal text-sm">Filter</span>
            <span className="ml-2 h-6 w-6 bg-white text-cornflower-blue-500 text-xs font-bold rounded-full flex items-center justify-center">
              {filterCount}
            </span>
          </button>
        )}
        {filterCount === 0 && (
          <button
            className="flex items-center px-4 py-2 group"
            onClick={(e) => {
              if (Props.setShowFilterPanel) {
                Props.setShowFilterPanel(!Props.showFilterPanel);
              }
              if (Props.setShowSortGroupPanel) {
                Props.setShowSortGroupPanel(false);
              }
              e.stopPropagation();
            }}
          >
            <IconBarsFilter
              className={`mr-2 dark:text-white ${
                Props.showFilterPanel
                  ? "text-cornflower-blue-500"
                  : "  group-hover:text-cornflower-blue-500 text-slate-500"
              }`}
              style={{ height: "18px", width: "18px" }}
            />
            <div
              className={`text-sm font-normal ${
                Props.showFilterPanel
                  ? "text-cornflower-blue-500"
                  : "t group-hover:text-cornflower-blue-500 text-slate-500"
              }`}
            >
              {translation.key("filter")}
            </div>
          </button>
        )}
        {Props.showFilterPanel && (
          <FilterPanel
            onClose={() => {
              if (Props.setShowFilterPanel) {
                Props.setShowFilterPanel(false);
              }
            }}
          />
        )}
      </div>
    </div>
  );
}
