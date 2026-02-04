import { defaultInboxFilters, inboxFilterOptions } from "@/constants";
import useInbox from "@/hooks/useInbox";
import useTranslations from "@/hooks/useTranslations";
import {
  AssignmentStatus,
  ConversationSource,
  InboxFilters,
  InboxSettings,
  InboxStatus
} from "@/types";
import {
  PrimaryBlueButton,
  SecondaryBlueButton
} from "@velaro/velaro-component-lib";
import React, { useEffect, useRef, useState } from "react";
import FilterSection from "./FilterSection";

interface Props {
  onClose: () => void;
}

export default function FilterPanel(props: Props) {
  const { setSettings, settings } = useInbox();
  const [workingSettings, setWorkingSettings] =
    useState<InboxSettings>(settings);
  const translation = useTranslations();
  const filters = workingSettings.filters || defaultInboxFilters;
  const filterCategories = Object.keys(inboxFilterOptions);

  const menuRef = useRef<HTMLDivElement>(null);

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

  function toggleFilter(category: keyof InboxFilters, value: string) {
    setWorkingSettings((prevSettings) => {
      // Get the current filter array with proper typing
      const currentFilter =
        (prevSettings.filters?.[category] as string[]) ?? [];

      // Create a new array
      const newFilter = currentFilter.includes(value)
        ? currentFilter.filter((item) => item !== value)
        : [...currentFilter, value];

      return {
        ...prevSettings,
        filters: {
          ...prevSettings.filters,
          [category]: newFilter
        }
      };
    });
  }

  function handleSaveFilters() {
    setSettings({
      ...settings,
      filters: workingSettings.filters
    });
    props.onClose();
  }

  function handleClearAll() {
    const newFilters = { ...filters };
    filterCategories.forEach((category) => {
      newFilters[category as keyof InboxFilters] = [];
    });
    setWorkingSettings({
      ...settings,
      filters: newFilters
    });
  }

  function handleSelectAll() {
    const newFilters = { ...filters };
    newFilters["status"] = [
      //"New",
      "Open",
      "AutoClosed",
      //"ContactExited",
      "Resolved"
    ];
    newFilters["channel"] = [
      "Web",
      "WhatsApp",
      "Twitter",
      "TwilioSms",
      "TwilioIvr",
      "Facebook",
      "Email"
    ];
    newFilters["assignment"] = ["Incoming", "Assigned", "BotChat"];
    setWorkingSettings({
      ...workingSettings,
      filters: newFilters
    });
  }

  const statusOptions: { label: string; value: InboxStatus }[] = [
    //{ label: "New", value: "New" },
    { label: "Open", value: "Open" },
    { label: "Auto Closed", value: "AutoClosed" },
    //{ label: "Contact Exited", value: "ContactExited" },
    { label: "Resolved", value: "Resolved" }
  ];

  const channelOptions: { label: string; value: ConversationSource }[] = [
    { label: "Chat", value: "Web" },
    { label: "WhatsApp", value: "WhatsApp" },
    { label: "Twitter", value: "Twitter" },
    { label: "SMS", value: "TwilioSms" },
    { label: "IVR", value: "TwilioIvr" },
    { label: "Facebook", value: "Facebook" },
    { label: "Email", value: "Email" }
  ];

  const assignmentOptions: { label: string; value: AssignmentStatus }[] = [
    { label: "Unassigned", value: "Incoming" },
    { label: "Agent", value: "Assigned" },
    { label: "Bot", value: "BotChat" }
  ];

  return (
    <div
      ref={menuRef}
      className="absolute top-10 left-0 w-[268px] p-4 z-10 bg-white dark:bg-slate-800 rounded-lg shadow-[0px_2px_12px_0px_rgba(30,41,59,0.25)] outline outline-1 outline-slate-300 flex flex-col justify-start items-start gap-2 overflow-hidden"
    >
      <div className="flex justify-between w-full text-sm font-medium pt-2 pb-4 border-b">
        <div className="text-slate-800">{translation.key("filters")}</div>
        <div className="flex gap-4">
          <div
            className="text-cornflower-blue-500 hover:cursor-pointer"
            onClick={() => handleSelectAll()}
          >
            Select all
          </div>
          <div
            className="text-cornflower-blue-500 hover:cursor-pointer"
            onClick={() => handleClearAll()}
          >
            Reset
          </div>
        </div>
      </div>
      <FilterSection
        title="Status"
        category="status"
        filters={workingSettings.filters}
        options={statusOptions}
        toggleFilter={toggleFilter}
      />
      <div className="w-full border-b"></div>
      <FilterSection
        title="Channel"
        category="channel"
        filters={workingSettings.filters}
        options={channelOptions}
        toggleFilter={toggleFilter}
      />
      <div className="w-full border-b"></div>
      {settings.selectedTab === "all" && (
        <>
          <FilterSection
            title="Assignee"
            category="assignment"
            filters={workingSettings.filters}
            options={assignmentOptions}
            toggleFilter={toggleFilter}
          />
          <div className="w-full border-b"></div>
        </>
      )}
      <div className="flex gap-2 mt-4 w-full">
        <SecondaryBlueButton
          onClick={() => {
            setWorkingSettings(settings);
            props.onClose();
          }}
          label="Cancel"
          className="grow"
        />
        <PrimaryBlueButton
          onClick={() => handleSaveFilters()}
          label="Apply"
          className="grow"
        />
      </div>
    </div>
  );
}
