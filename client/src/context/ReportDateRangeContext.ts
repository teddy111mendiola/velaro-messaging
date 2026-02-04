import { DateRangeValue, ReportSettings } from "@/pages/Reports/types";
import { CalendarDate } from "@internationalized/date";
import React from "react";

interface Props {
  reportSettings: ReportSettings;
  setReportSettings: (settings: ReportSettings) => void;
  changeDateRange: (value: DateRangeValue | null) => void;
}
const ReportSettingsContext = React.createContext<Props>({
  reportSettings: {
    dateRange: {
      from: new CalendarDate(0, 0, 0),
      to: new CalendarDate(0, 0, 0)
    },
    conversationsSettings: {
      groupBy: "day",
      chartType: "area",
      columnSettings: [],
      filterSettings: []
    }
  },
  setReportSettings: () => {},
  changeDateRange: () => {}
});

export default ReportSettingsContext;
