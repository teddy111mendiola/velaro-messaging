import ReportSettingsContext from "@/context/ReportDateRangeContext";
import React from "react";

export default function useReportSettings() {
  return React.useContext(ReportSettingsContext);
}
