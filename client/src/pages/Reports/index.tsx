import React, { useMemo, useState } from "react";
import { CalendarDate, getLocalTimeZone, today } from "@internationalized/date";
import { useLocalStorage } from "@velaro/velaro-component-lib";
import ReportsMenu from "./ReportsMenu";
import { Outlet } from "react-router-dom";
import DateRangeInput from "@/components/DateRangePicker";
import { DateRangeValue, ReportSettings } from "./types";
import ReportSettingsContext from "@/context/ReportDateRangeContext";
import ReportsHeader from "./ReportsHeader";
import { columns } from "./Conversations/ConversationsBreakdown";

export default function Reports() {
  const [reportSettingsloaded, setReportSettings] =
    useLocalStorage<ReportSettings>("report_settings", defaultReportSettings());

 
  const reportSettings = useMemo(() => {
    const from = reportSettingsloaded.dateRange.from;
    const to = reportSettingsloaded.dateRange.to;

    // Validate and provide fallbacks
    const isValidDate = (d: any) => d?.year && d?.month && d?.day;

    if (!isValidDate(from) || !isValidDate(to)) {
      // Return default settings if stored dates are invalid
      return defaultReportSettings();
    }

    return {
      ...reportSettingsloaded,
      //this is needed to get a full calendar date object back from local storage
      dateRange: {
        from: new CalendarDate(from.year, from.month, from.day),
        to: new CalendarDate(to.year, to.month, to.day)
      }
    };
  }, [reportSettingsloaded]);

  const [menuVisible, setMenuVisible] = useState(true);

  function changeDateRange(value: DateRangeValue | null) {
    if (value === null) {
      return;
    }
    console.log("Changing date range", value);

    // Convert Date objects to CalendarDate if needed
    const from = value.from instanceof Date
      ? new CalendarDate(value.from.getFullYear(), value.from.getMonth() + 1, value.from.getDate())
      : value.from;
    const to = value.to instanceof Date
      ? new CalendarDate(value.to.getFullYear(), value.to.getMonth() + 1, value.to.getDate())
      : value.to;

    setReportSettings({
      ...reportSettings,
      dateRange: { from, to }
    });
  }

  return (
    <div className="flex h-screen">
      {menuVisible && <ReportsMenu />}
      <div className="grow flex flex-col h-screen overflow-auto">
        <ReportsHeader
          toggleSidebar={() => {
            setMenuVisible((x) => !x);

            //hack to make sure the chart doesn't get cut off when the menu is opened
            window.dispatchEvent(new Event("resize"));
          }}
        />
        <div className="flex flex-col gap-6 p-6 overflow-auto h-full">
          <ReportSettingsContext.Provider
            value={{ reportSettings, setReportSettings, changeDateRange }}
          >
            <Outlet />
          </ReportSettingsContext.Provider>
        </div>
      </div>
    </div>
  );
}

function defaultReportSettings(): ReportSettings {
  const todaysDate = today(getLocalTimeZone());

  return {
    dateRange: {
      from: todaysDate.subtract({ weeks: 1 }),
      to: todaysDate
    },
    conversationsSettings: {
      groupBy: "day",
      chartType: "line",
      columnSettings: columns.map((x) => {
        return {
          column: x,
          enabled: true
        };
      }),
      filterSettings: []
    }
  };
}
