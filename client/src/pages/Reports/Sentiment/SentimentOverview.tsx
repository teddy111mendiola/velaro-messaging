import React, { useEffect, useMemo, useState } from "react";
import Panel from "../Panel";
import useApi from "@/hooks/useApi";
import { getLocalTimeZone } from "@internationalized/date";
import { GroupBy, ReportSettings, Series } from "../types";
import {
  BarChart11,
  LineChartUp02,
  LoadingSpinner,
  Tooltip
} from "@velaro/velaro-component-lib";
import Select from "@/components/Select";
import Chart from "react-apexcharts";
import ToggleGroup, { ItemDetails } from "@/components/ToggleGroup";
import useReportSettings from "@/hooks/useReportSettings";
import { DateRangePicker } from "@/components/ReportDatePicker"

type SentimentChartType = "bar" | "donut";
type SentimentViewType = "messages" | "conversations";

interface SentimentDatapoint {
  date: string;
  positive: number;
  negative: number;
  neutral?: number;
  total: number;
}

interface SentimentKpi {
  label: string;
  value: number;
  change?: number;
  percentPositive?: number;
  percentNegative?: number;
}

interface IntentCategory {
  intent: string;
  count: number;
}

interface ConversationSentimentResponse {
  data: SentimentDatapoint[];
  kpis: SentimentKpi[];
  topIntents: IntentCategory[];
  conversationsWithScores: number;
}

export default function SentimentOverview() {
  const [data, setData] = useState<SentimentDatapoint[]>([]);
  const [kpis, setKpis] = useState<SentimentKpi[]>([]);
  const [topIntents, setTopIntents] = useState<IntentCategory[]>([]);
  const api = useApi();
  const [loading, setLoading] = useState(true);
  const [chartType, setChartType] = useState<SentimentChartType>("donut");
  const [viewType, setViewType] = useState<SentimentViewType>("messages");
  const [groupBy, setGroupBy] = useState<GroupBy>("day");
  const { reportSettings, changeDateRange } = useReportSettings();

  const dateRange = reportSettings.dateRange;

  useEffect(() => {
    async function fetch() {
      try {
        const payload = {
          start: dateRange.from.toDate(getLocalTimeZone()),
          end: dateRange.to.toDate(getLocalTimeZone()),
          groupBy: groupBy
        };

        const endpoint =
          viewType === "messages"
            ? "reports/sentiment-overview"
            : "reports/conversation-sentiment-overview";

        const result = await api.messaging.post(endpoint, payload);

        if (result.ok) {
          const responseData = await result.json();
          setData(responseData.data || []);

          // Ensure KPI values are valid numbers
          const validKpis = (responseData.kpis || []).map((kpi: any) => ({
            ...kpi,
            percentPositive:
              typeof kpi.percentPositive === "number" &&
              !isNaN(kpi.percentPositive)
                ? kpi.percentPositive
                : null,
            percentNegative:
              typeof kpi.percentNegative === "number" &&
              !isNaN(kpi.percentNegative)
                ? kpi.percentNegative
                : null
          }));

          setKpis(validKpis);
          setTopIntents(responseData.topIntents || []);
        } else {
          // Set empty data on API error
          setData([]);
          setKpis([]);
          setTopIntents([]);
        }
      } catch (error) {
        console.error("Error fetching sentiment overview:", error);
        setData([]);
        setKpis([]);
        setTopIntents([]);
      }
      setLoading(false);
    }

    fetch();
  }, [api.messaging, dateRange, groupBy, viewType]);

  const chartData = useMemo(() => {
    if (chartType === "donut") {
      const totals = data.reduce(
        (acc, point) => ({
          positive: acc.positive + point.positive,
          negative: acc.negative + point.negative,
          neutral: acc.neutral + (point.neutral || 0)
        }),
        { positive: 0, negative: 0, neutral: 0 }
      );

      // For conversations view, include neutral; for messages, exclude it
      const series =
        viewType === "conversations"
          ? [totals.positive, totals.negative, totals.neutral]
          : [totals.positive, totals.negative];

      const labels =
        viewType === "conversations"
          ? ["Positive", "Negative", "Neutral"]
          : ["Positive", "Negative"];

      const colors =
        viewType === "conversations"
          ? ["#10b981", "#ef4444", "#94a3b8"]
          : ["#10b981", "#ef4444"];

      const total =
        viewType === "conversations"
          ? totals.positive + totals.negative + totals.neutral
          : totals.positive + totals.negative;

      return {
        series,
        options: {
          chart: {
            type: "donut" as const,
            toolbar: { show: false }
          },
          labels,
          colors,
          plotOptions: {
            pie: {
              donut: {
                size: "70%",
                labels: {
                  show: true,
                  total: {
                    show: true,
                    label: "Total",
                    formatter: function () {
                      return total.toString();
                    }
                  }
                }
              }
            }
          },
          legend: {
            show: false
          },
          dataLabels: {
            enabled: false
          },
          tooltip: {
            y: {
              formatter: function (val: number) {
                return (
                  val +
                  (viewType === "messages" ? " messages" : " conversations")
                );
              }
            }
          }
        }
      };
    } else {
      const baseSeries = [
        {
          name: "Positive",
          data: data.map((d) => d.positive)
        },
        {
          name: "Negative",
          data: data.map((d) => d.negative)
        }
      ];

      // Add neutral series for conversations view
      const series =
        viewType === "conversations"
          ? [
              ...baseSeries,
              {
                name: "Neutral",
                data: data.map((d) => d.neutral || 0)
              }
            ]
          : baseSeries;

      const colors =
        viewType === "conversations"
          ? ["#10b981", "#ef4444", "#94a3b8"]
          : ["#10b981", "#ef4444"];

      const options = {
        chart: {
          type: chartType as "bar",
          toolbar: { show: false },
          zoom: { enabled: false }
        },
        colors,
        xaxis: {
          categories: data.map((d) => {
            const date = new Date(d.date);
            if (groupBy === "hour") {
              return date.toLocaleString("en-US", {
                month: "short",
                day: "numeric",
                hour: "numeric"
              });
            } else if (groupBy === "day") {
              return date.toLocaleDateString("en-US", {
                month: "short",
                day: "numeric"
              });
            } else {
              return date.toLocaleDateString("en-US", {
                month: "short",
                year: "numeric"
              });
            }
          })
        },
        yaxis: {
          title: {
            text:
              viewType === "messages"
                ? "Number of Messages"
                : "Number of Conversations"
          }
        },
        dataLabels: {
          enabled: false
        },
        stroke: {
          curve: "smooth" as const,
          width: 0
        },
        legend: {
          position: "top" as const
        },
        tooltip: {
          shared: true,
          intersect: false
        }
      };

      return { series, options };
    }
  }, [data, chartType, groupBy, viewType]);

  const chartTypeItems = [
    { value: "donut", content: "Donut" },
    { value: "bar", content: "Bar" }
  ];

  const viewTypeItems = [
    { value: "messages", content: "Positive/Negative Ratings" },
    { value: "conversations", content: "Sentiment" }
  ];

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <LoadingSpinner />
      </div>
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
      <div className="flex justify-between items-center">
        <DateRangePicker 
          presets={presets}
          value={dateRange} onChange={changeDateRange}
          className="w-75"/>
        <ToggleGroup
          items={viewTypeItems}
          value={viewType}
          onChange={(value: string) => setViewType(value as SentimentViewType)}
        />
      </div>
      <SentimentKpis kpis={kpis} />

      <Panel>
        <div className="flex justify-between items-center mb-4">
          <h3 className="text-lg font-medium">Ratings Distribution</h3>
          <div className="flex gap-4 items-center">
            {chartType !== "donut" && (
              <Select
                options={[
                  { label: "Hour", value: "hour" },
                  { label: "Day", value: "day" },
                  { label: "Month", value: "month" }
                ]}
                value={groupBy}
                onChange={(value) => setGroupBy(value as GroupBy)}
              />
            )}
            <ToggleGroup
              items={chartTypeItems}
              value={chartType}
              onChange={(value: string) =>
                setChartType(value as SentimentChartType)
              }
            />
          </div>
        </div>
        {chartType === "donut" ? (
          <div className="flex items-center h-[400px]">
            <div className="w-1/2 flex flex-col justify-center space-y-4 pr-4">
              <CustomLegendItem
                color="#10b981"
                label="Positive"
                percentage={
                  data.length > 0
                    ? (
                        (data.reduce((acc, point) => acc + point.positive, 0) /
                          data.reduce(
                            (acc, point) =>
                              acc +
                              point.positive +
                              point.negative +
                              (point.neutral || 0),
                            0
                          )) *
                        100
                      ).toFixed(1)
                    : "0.0"
                }
              />
              <CustomLegendItem
                color="#ef4444"
                label="Negative"
                percentage={
                  data.length > 0
                    ? (
                        (data.reduce((acc, point) => acc + point.negative, 0) /
                          data.reduce(
                            (acc, point) =>
                              acc +
                              point.positive +
                              point.negative +
                              (point.neutral || 0),
                            0
                          )) *
                        100
                      ).toFixed(1)
                    : "0.0"
                }
              />
              {viewType === "conversations" && (
                <CustomLegendItem
                  color="#94a3b8"
                  label="Neutral"
                  percentage={
                    data.length > 0
                      ? (
                          (data.reduce(
                            (acc, point) => acc + (point.neutral || 0),
                            0
                          ) /
                            data.reduce(
                              (acc, point) =>
                                acc +
                                point.positive +
                                point.negative +
                                (point.neutral || 0),
                              0
                            )) *
                          100
                        ).toFixed(1)
                      : "0.0"
                  }
                />
              )}
            </div>
            <div className="w-1/2">
              <Chart
                key={chartType}
                options={chartData.options}
                series={chartData.series}
                type={chartType}
                height={400}
              />
            </div>
          </div>
        ) : (
          <Chart
            key={chartType}
            options={chartData.options}
            series={chartData.series}
            type={chartType}
            height={400}
          />
        )}
      </Panel>

      {viewType === "conversations" && topIntents.length > 0 && (
        <Panel>
          <h3 className="text-lg font-medium mb-4">Top Customer Intents</h3>
          <div className="space-y-3">
            {topIntents.map((intent, index) => (
              <div key={index} className="flex items-center gap-3">
                <div className="w-8 text-sm text-gray-500">#{index + 1}</div>
                <div className="flex-1 bg-gray-100 rounded-full h-8 relative overflow-hidden">
                  <div
                    className="h-full transition-all duration-300 rounded-full"
                    style={{
                      width: `${(intent.count / topIntents[0].count) * 100}%`
                    }}
                  />
                  <div className="absolute inset-0 flex items-center px-3 text-sm text-gray-900">
                    <span className="truncate">{intent.intent}</span>
                  </div>
                </div>
                <div className="w-16 text-right text-sm font-medium">
                  {intent.count}
                </div>
              </div>
            ))}
          </div>
        </Panel>
      )}
    </>
  );
}

function SentimentKpis({ kpis }: { kpis: SentimentKpi[] }) {
  return (
    <div className="flex gap-4">
      {kpis.map((kpi, index) => (
        <SentimentKpi key={index} kpi={kpi} />
      ))}
    </div>
  );
}

function SentimentKpi({ kpi }: { kpi: SentimentKpi }) {
  return (
    <div className="h-full flex flex-col items-left justify-between gap-2 grow">
      <Panel>
        <div className="self-stretch text-sm">{kpi.label}</div>
        <div className="text-black text-3xl leading-9">{kpi.value}</div>
        {((kpi.percentPositive !== undefined && kpi.percentPositive !== null) ||
          (kpi.percentNegative !== undefined &&
            kpi.percentNegative !== null)) && (
          <div className="flex gap-2 text-xs">
            {kpi.percentPositive !== undefined &&
              kpi.percentPositive !== null && (
                <span className="text-green-600">
                  {kpi.percentPositive.toFixed(1)}% positive rating
                </span>
              )}
            {kpi.percentNegative !== undefined &&
              kpi.percentNegative !== null && (
                <span className="text-red-600">
                  {kpi.percentNegative.toFixed(1)}% negative rating
                </span>
              )}
          </div>
        )}
      </Panel>
    </div>
  );
}

function CustomLegendItem({
  color,
  label,
  percentage
}: {
  color: string;
  label: string;
  percentage: string;
}) {
  return (
    <div className="flex items-center justify-between w-full">
      <div className="flex items-center gap-2">
        <div
          className="w-3 h-3 rounded-full"
          style={{ backgroundColor: color }}
        />
        <span className="text-base font-normal">{label}</span>
      </div>
      <span className="text-base font-medium">{percentage}%</span>
    </div>
  );
}
