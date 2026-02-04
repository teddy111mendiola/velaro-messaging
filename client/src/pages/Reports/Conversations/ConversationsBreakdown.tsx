import React, { useEffect, useMemo, useState } from "react";
import useApi from "@/hooks/useApi";
import { getLocalTimeZone, Time } from "@internationalized/date";
import useReportSettings from "@/hooks/useReportSettings";
import {
  Column,
  LoadingSpinner,
  SecondaryGrayButton,
  Severity,
  TableBase,
  Upload01
} from "@velaro/velaro-component-lib";
import Panel from "../Panel";
import ColumnSelector from "../ColumnSelector";
import { ColumnSetting, FilterSetting } from "../types";
import FilterButton from "../FilterButton";
import useConversationSourceLabel from "@/hooks/useConversationSourceLabel";
import { DateRangePicker } from "@/components/ReportDatePicker"
import useToastAlert from "@/hooks/useToastAlert";
import { downloadBlobFromResponse } from "@/helpers/downloadBlob";
export const columns = [
  { label: "Id", accessor: "id" },
  { label: "Team", accessor: "team" },
  { label: "Source", accessor: "source" },
  { label: "Status", accessor: "status" },
  { label: "Start", accessor: "start" },
  { label: "First Response", accessor: "firstResponse" },
  { label: "End", accessor: "end" },
  { label: "Duration", accessor: "duration" },
  { label: "Contact First Name", accessor: "contactFirstName" },
  { label: "Contact Last Name", accessor: "contactLastName" },
  { label: "Contact Email", accessor: "contactEmail" }
] as Column[];

interface Datapoint {
  id: number;
  siteId: number;
  team: string;
  source: string;
  start: string;
  firstResponse: string;
  end: string;
  duration: string;
  contactId: number;
  contactFirstName: string;
  contactLastName: string;
  contactEmail: string;
  status: string;
}

export default function ConversationsBreakdown() {
  const [data, setData] = useState<Datapoint[]>([]);
  const api = useApi();
  const [loading, setLoading] = useState(true);
  const { reportSettings, setReportSettings, changeDateRange } =
    useReportSettings();
  const { columnSettings, filterSettings } =
    reportSettings.conversationsSettings;
  const [lastFetchedRange, setLastFetchedRange] = useState<{
    startString: string;
    endString: string;
  } | null>(null);
  const { displayToast } = useToastAlert();
  const getSourceLabel = useConversationSourceLabel();

  useEffect(() => {
    const start = reportSettings.dateRange.from;
    const end = reportSettings.dateRange.to;

    const startString = start.toString();
    const endString = end.toString();

    if (
      lastFetchedRange &&
      lastFetchedRange.startString === startString &&
      lastFetchedRange.endString === endString
    ) {
      return;
    }

    async function fetch() {
      setLoading(true);
      const payload = {
        start: start.toDate(getLocalTimeZone()),
        end: end.toDate(getLocalTimeZone()),
        filters: filterSettings
      };
      const result = await api.messaging.post(
        "reports/conversation-breakdown",
        payload
      );
      const rawData = await result.json();
      
      setData(formatConversationData(rawData, getSourceLabel));
      setLastFetchedRange({
        startString: startString,
        endString: endString
      });

      setLoading(false);
    }

    fetch();
  }, [
    api.messaging,
    filterSettings,
    getSourceLabel,
    lastFetchedRange,
    reportSettings
  ]);

  async function exportReport() {
    const start = reportSettings.dateRange.from;
    const end = reportSettings.dateRange.to;
    const payload = {
      start: start.toDate(getLocalTimeZone()),
      end: end.toDate(getLocalTimeZone()),
      filters: filterSettings
    };
    const response = await api.messaging.post("ExportReport", payload);
    if (response.status !== 200) {
      displayToast(Severity.Error, "There was a problem exporting the report.");
      return;
    }

    downloadBlobFromResponse(response);
  }

  const selectedColumns = useMemo(() => {
    return columnSettings
      .filter((setting) => setting.enabled)
      .map((setting) => setting.column);
  }, [columnSettings]);

  const noSelectedColumns = useMemo(() => {
    return columnSettings.every((setting) => !setting.enabled);
  }, [columnSettings]);

  if (loading) {
    return (
      <Panel className="flex items-center justify-center h-full">
        <LoadingSpinner />
      </Panel>
    );
  }
  
  const presets = [
    {
      label: "Today",
      dateRange: {
        from: new Date(),
        to: new Date(),
      },
    },
    {
      label: "Last 7 days",
      dateRange: {
        from: new Date(new Date().setDate(new Date().getDate() - 7)),
        to: new Date(),
      },
    },
    {
      label: "Last 30 days",
      dateRange: {
        from: new Date(new Date().setDate(new Date().getDate() - 30)),
        to: new Date(),
      },
    },
    {
      label: "Last 3 months",
      dateRange: {
        from: new Date(new Date().setMonth(new Date().getMonth() - 3)),
        to: new Date(),
      },
    },
    {
      label: "Last 6 months",
      dateRange: {
        from: new Date(new Date().setMonth(new Date().getMonth() - 6)),
        to: new Date(),
      },
    },
    {
      label: "Month to date",
      dateRange: {
        from: new Date(new Date().setDate(1)),
        to: new Date(),
      },
    },
    {
      label: "Year to date",
      dateRange: {
        from: new Date(new Date().setFullYear(new Date().getFullYear(), 0, 1)),
        to: new Date(),
      },
    },
  ]

  return (
    <>
      <div className="flex items-center justify-between">
        <DateRangePicker
          presets={presets}
          value={reportSettings.dateRange}
          onChange={changeDateRange}
          aria-label="Date Range"
          className="w-75"
        />
        <SecondaryGrayButton
          label="Export"
          prefixIcon={<Upload01 />}
          onClick={exportReport}
        />
      </div>
      <Panel className="overflow-auto h-full">
        <div className="flex flex-col h-full w-full gap-4">
          <div className="flex justify-between items-center w-full p-4">
            <label className="text-neutral-900 text-lg">
              Conversations Breakdown
            </label>
            <div className="flex gap-5">
              <FilterButton
                columns={columns}
                filterSettings={
                  reportSettings.conversationsSettings.filterSettings
                }
                onChangeFilterSettings={(filterSettings: FilterSetting[]) => {
                  setReportSettings({
                    ...reportSettings,
                    conversationsSettings: {
                      ...reportSettings.conversationsSettings,
                      filterSettings
                    }
                  });
                  setLastFetchedRange(null);
                }}
              />
              <ColumnSelector
                columnSettings={columnSettings}
                onChange={(columnSettings: ColumnSetting[]) => {
                  setReportSettings({
                    ...reportSettings,
                    conversationsSettings: {
                      ...reportSettings.conversationsSettings,
                      columnSettings
                    }
                  });
                }}
              />
            </div>
          </div>
          <div className="grow overflow-auto h-full w-full">
            {noSelectedColumns && (
              <div className="flex items-center justify-center h-full w-full text-slate-400 text-lg">
                No columns selected
              </div>
            )}
            {!noSelectedColumns && (
              <TableBase
                columns={selectedColumns}
                data={data}
                onClickRow={(index) => {
                  const convo = data[index];
                  window.open(`/conversations/${convo.id}`, "_blank");
                }}
              />
            )}
          </div>
        </div>
      </Panel>
    </>
  );
}

function stringToTime(str: string) {
  const parts = str.split(":").map((x) => Math.trunc(Number(x)));
  if (parts.length !== 3) {
    throw new Error("Invalid time format");
  }
  const [hours, minutes, seconds] = parts;
  return new Time(hours, minutes, seconds);
}

function formatConversationData(
  raw: Datapoint[],
  getSourceLabel: (source: any) => string | undefined
): Datapoint[] {
  return raw.map((item) => ({
    ...item,
    start: item.start && new Date(item.start).toLocaleString(),
    firstResponse:
      item.firstResponse && new Date(item.firstResponse).toLocaleString(),
    end: item.end && new Date(item.end).toLocaleString(),
    duration: stringToTime(item.duration).toString(),
    source: getSourceLabel(item.source) || item.source
  }));
}
