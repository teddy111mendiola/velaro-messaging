import React, { useEffect, useMemo, useState } from "react";
import Panel from "../Panel";
import useApi from "@/hooks/useApi";
import { getLocalTimeZone } from "@internationalized/date";
import Kpis from "../Kpis";
import {
  ConversationsReportChartType,
  GroupBy,
  ReportSettings,
  Series
} from "../types";
import {
  BarChart11,
  BarLineChart,
  LineChartUp02,
  LoadingSpinner,
  Tooltip
} from "@velaro/velaro-component-lib";
import Chart from "react-apexcharts";
import ToggleGroup, { ItemDetails } from "@/components/ToggleGroup";
import { ConversationStatus } from "@/types";
import useReportSettings from "@/hooks/useReportSettings";
import { DateRangePicker } from "@/components/ReportDatePicker";
import SelectWithDisabled from "@/components/SelectWithDisabled";

export default function ConversationsOverview() {
  const [data, setData] = useState<Datapoint[]>([]);
  const api = useApi();
  const [loading, setLoading] = useState(true);
  const { reportSettings, setReportSettings } = useReportSettings();

  const dateRange = reportSettings.dateRange;
  const settings = reportSettings.conversationsSettings;

  function setSettings(newSettings: ReportSettings["conversationsSettings"]) {
    setReportSettings({
      ...reportSettings,
      conversationsSettings: newSettings
    });
  }

  const rangeInDays = useMemo(() => {
    if (!dateRange?.from || !dateRange?.to) return 0;
    const from = dateRange.from.toDate(getLocalTimeZone());
    const to = dateRange.to.toDate(getLocalTimeZone());
    return Math.ceil((to.getTime() - from.getTime()) / (1000 * 60 * 60 * 24)) + 1;
  }, [dateRange]);

  const isSingleDate = rangeInDays === 1;

  useEffect(() => {
    let newGroupBy: GroupBy = settings.groupBy;

    if (isSingleDate) {
      newGroupBy = "hour";
    } else if (settings.groupBy === "hour") {
      newGroupBy = "day";
    } else if (rangeInDays < 7 && (settings.groupBy === "week" || settings.groupBy === "month")) {
      newGroupBy = "day";
    } else if (rangeInDays < 28 && settings.groupBy === "month") {
      newGroupBy = rangeInDays >= 7 ? "week" : "day";
    } else if (rangeInDays > 90 && settings.groupBy === "day") {
      newGroupBy = "week";
    }

    if (newGroupBy !== settings.groupBy) {
      setSettings({ ...settings, groupBy: newGroupBy });
    }
  }, [isSingleDate, rangeInDays, settings, setSettings]);

  useEffect(() => {
    async function fetchData() {
      if (!dateRange?.from || !dateRange?.to) return;

      const payloadStart = dateRange.from.toDate(getLocalTimeZone());
      const payloadEnd = settings.groupBy === "hour" ? dateRange.from.toDate(getLocalTimeZone()) : dateRange.to.toDate(getLocalTimeZone());

      const payload = { start: payloadStart, end: payloadEnd };

      const result = await api.messaging.post("reports/conversation-overview", payload);
      const fetchedData = await result.json();
      setData(fetchedData);
      setLoading(false);
    }

    fetchData();
  }, [api.messaging, dateRange, settings.groupBy]);

  const seriesData = useMemo(() => {
    if (!dateRange?.from || !dateRange?.to) return { xAxisResult: [], seriesResult: [] };

    const xAxisResult: string[] = [];
    const seriesResult: Series[] = [
      { name: "Total Conversations", data: [] },
      { name: "Open Conversations", data: [] },
      { name: "Resolved Conversations", data: [] },
      { name: "Missed Conversations", data: [] }
    ];

    const groupBy = settings.groupBy;

    const startDate = new Date(dateRange.from.toDate(getLocalTimeZone()));
    let endDate: Date;
    if (groupBy === "hour") {
      endDate = new Date(startDate);
      endDate.setHours(23, 0, 0, 0);
    } else {
      endDate = new Date(dateRange.to.toDate(getLocalTimeZone()));
    }

    const incrementDate = (date: Date) => {
      const newDate = new Date(date);
      switch (groupBy) {
        case "hour":
          newDate.setHours(newDate.getHours() + 1);
          break;
        case "day":
          newDate.setDate(newDate.getDate() + 1);
          break;
        case "week":
          newDate.setDate(newDate.getDate() + 7);
          break;
        case "month":
          newDate.setMonth(newDate.getMonth() + 1);
          break;
        default:
          throw new Error("Invalid groupBy setting");
      }
      return newDate;
    };

    for (let i = new Date(startDate); i <= endDate; i = incrementDate(i)) {
      const currentDate = new Date(i);

      if (groupBy === "hour") {
        const hour = currentDate.getHours();
        const ampm = hour >= 12 ? "PM" : "AM";
        const hour12 = hour % 12 === 0 ? 12 : hour % 12;
        xAxisResult.push(`${hour12} ${ampm}`);
      } else if (groupBy === "day") {
        xAxisResult.push(
          currentDate.toLocaleDateString("en-US", { month: "short", day: "numeric" })
        );
      } else if (groupBy === "week") {
        xAxisResult.push(
          currentDate.toLocaleDateString("en-US", { month: "short", day: "numeric" })
        );
      } else if (groupBy === "month") {
        xAxisResult.push(
          currentDate.toLocaleDateString("en-US", {
            month: "short",
            year: currentDate.getMonth() === 0 ? "numeric" : undefined
          })
        );
      }

      const chats = data.filter(({ date }) => {
        const chatDate = new Date(date);
        if (groupBy === "hour") {
          return (
            chatDate.getFullYear() === currentDate.getFullYear() &&
            chatDate.getMonth() === currentDate.getMonth() &&
            chatDate.getDate() === currentDate.getDate() &&
            chatDate.getHours() === currentDate.getHours()
          );
        } else if (groupBy === "day") {
          return (
            chatDate.getFullYear() === currentDate.getFullYear() &&
            chatDate.getMonth() === currentDate.getMonth() &&
            chatDate.getDate() === currentDate.getDate()
          );
        } else if (groupBy === "week") {
          const weekEnd = new Date(currentDate);
          weekEnd.setDate(weekEnd.getDate() + 6);
          return chatDate >= currentDate && chatDate <= weekEnd;
        } else if (groupBy === "month") {
          return (
            chatDate.getFullYear() === currentDate.getFullYear() &&
            chatDate.getMonth() === currentDate.getMonth()
          );
        }
        return false;
      });

      seriesResult[0].data.push(chats.length);
      seriesResult[1].data.push(chats.filter(c => c.status === "Open").length);
      seriesResult[2].data.push(chats.filter(c => c.status === "Resolved").length);
      seriesResult[3].data.push(chats.filter(c => c.status === "Missed").length);
    }

    return { xAxisResult, seriesResult };
  }, [data, dateRange, settings.groupBy]);

  if (loading) return <LoadingSpinner />;

  const presets = [
    { label: "Today", dateRange: { from: new Date(), to: new Date() } },
    { label: "Last 7 days", dateRange: { from: new Date(new Date().setDate(new Date().getDate() - 7)), to: new Date() } },
    { label: "Last 30 days", dateRange: { from: new Date(new Date().setDate(new Date().getDate() - 30)), to: new Date() } },
    { label: "Last 3 months", dateRange: { from: new Date(new Date().setMonth(new Date().getMonth() - 3)), to: new Date() } },
    { label: "Last 6 months", dateRange: { from: new Date(new Date().setMonth(new Date().getMonth() - 6)), to: new Date() } },
    { label: "Month to date", dateRange: { from: new Date(new Date().setDate(1)), to: new Date() } },
    { label: "Year to date", dateRange: { from: new Date(new Date().setFullYear(new Date().getFullYear(), 0, 1)), to: new Date() } },
  ];

  return (
    <>
      <div className="flex items-center justify-between">
        <DateRangePicker
          presets={presets}
          value={{
            from: reportSettings.dateRange.from,
            to: settings.groupBy === "hour" ? reportSettings.dateRange.from : reportSettings.dateRange.to
          }}
          onChange={(newRange) => {
            if (!newRange) return;

            const fromDateStr = newRange.from.toDate(getLocalTimeZone()).toDateString();
            const toDateStr = newRange.to.toDate(getLocalTimeZone()).toDateString();
            const singleDate = fromDateStr === toDateStr;

            const newRangeDays = Math.ceil(
              (newRange.to.toDate(getLocalTimeZone()).getTime() -
                newRange.from.toDate(getLocalTimeZone()).getTime()) /
                (1000 * 60 * 60 * 24)
            ) + 1;

            let newGroupBy: GroupBy = settings.groupBy;

            if (singleDate) newGroupBy = "hour";
            else if (settings.groupBy === "hour") newGroupBy = "day";
            else if (newRangeDays < 7 && (settings.groupBy === "week" || settings.groupBy === "month")) newGroupBy = "day";
            else if (newRangeDays < 28 && settings.groupBy === "month") newGroupBy = newRangeDays >= 7 ? "week" : "day";
            else if (newRangeDays > 90 && settings.groupBy === "day") newGroupBy = "week";

            setReportSettings({
              ...reportSettings,
              dateRange: newRange,
              conversationsSettings: { ...settings, groupBy: newGroupBy }
            });
          }}
          aria-label="Date Range"
          className="w-75"
        />
      </div>
      <Kpis data={data} />
      <Panel>
        <div className="h-[500px] flex flex-col gap-6">
          <div className="flex items-center justify-between">
            <label className="text-neutral-900 text-lg">Conversations Overview</label>
            <div className="flex gap-4 items-center z-50">
              <ToggleGroup<ConversationsReportChartType>
                onChange={(value) => setSettings({ ...settings, chartType: value })}
                value={settings.chartType}
                items={chartTypeItems}
              />
              <SelectWithDisabled<GroupBy>
                className="input"
                options={[
                  ...(rangeInDays === 1 ? [{ value: "hour" as GroupBy, label: "Hourly", disabled: false }] : []),
                  ...(rangeInDays > 1 && rangeInDays <= 90 ? [{ value: "day" as GroupBy, label: "Daily", disabled: false }] : []),
                  ...(rangeInDays >= 7 ? [{ value: "week" as GroupBy, label: "Weekly", disabled: false }] : []),
                  ...(rangeInDays >= 28 ? [{ value: "month" as GroupBy, label: "Monthly", disabled: false }] : [])
                ]}
                value={settings.groupBy}
                onChange={(v) => setSettings({ ...settings, groupBy: v })}
              />
            </div>
          </div>
          <Chart
            type={settings.chartType}
            height={430}
            series={seriesData.seriesResult}
            options={{
              xaxis: { categories: seriesData.xAxisResult },
              stroke: { curve: "smooth" },
              colors: ["#1670e7", "#2FBF71", "#FFB300", "#EB184B"]
            }}
          />
        </div>
      </Panel>
    </>
  );
}

const chartTypeItems = [
  {
    value: "bar",
    content: (
      <Tooltip text={"Bar"} direction="top">
        <BarChart11 />
      </Tooltip>
    )
  },
  {
    value: "line",
    content: (
      <Tooltip text={"Line"} direction="top">
        <LineChartUp02 />
      </Tooltip>
    )
  },
  {
    value: "area",
    content: (
      <Tooltip text={"Area"} direction="top">
        <BarLineChart />
      </Tooltip>
    )
  }
] as ItemDetails<ConversationsReportChartType>[];

export interface Datapoint {
  status: ConversationStatus;
  date: string;
}
