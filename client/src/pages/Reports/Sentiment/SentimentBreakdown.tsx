import React, { useEffect, useMemo, useState } from "react";
import Panel from "../Panel";
import useApi from "@/hooks/useApi";
import { getLocalTimeZone } from "@internationalized/date";
import useReportSettings from "@/hooks/useReportSettings";
import { DateRangePicker } from "@/components/ReportDatePicker"
import ToggleGroup from "@/components/ToggleGroup";
import {
  LoadingSpinner,
  TableBase,
  Column,
  SecondaryGrayButton,
  Upload01,
  Severity,
  Tooltip
} from "@velaro/velaro-component-lib";
import useToastAlert from "@/hooks/useToastAlert";
import { downloadBlobFromResponse } from "@/helpers/downloadBlob";

type SentimentViewType = "messages" | "conversations";

interface SentimentBreakdownItem {
  id: string;
  conversationId: string;
  contactName: string;
  agentName?: string;
  botName?: string;
  messageText?: string;
  messageTextDisplay?: any;
  sentiment: "positive" | "negative" | "neutral";
  contactSentiment?: "positive" | "negative" | "neutral";
  sentimentScore?: number;
  customerIntent?: string;
  customerIntentDisplay?: any;
  timestamp?: string;
  startTimestamp?: string;
  messageCount?: number;
  source?: "agent" | "bot" | "contact";
}

export const messageColumns = [
  { label: "Date/Time", accessor: "timestamp" },
  { label: "Conversation ID", accessor: "conversationId" },
  { label: "Contact", accessor: "contactName" },
  { label: "Source", accessor: "source" },
  { label: "Agent/Bot", accessor: "agentName" },
  { label: "Message", accessor: "messageTextDisplay" },
  { label: "Contact Rating", accessor: "contactSentiment" }
] as Column[];

export const conversationColumns = [
  { label: "Date/Time", accessor: "startTimestamp" },
  { label: "Conversation ID", accessor: "conversationId" },
  { label: "Contact", accessor: "contactName" },
  { label: "Rating", accessor: "sentiment" },
  { label: "Score", accessor: "sentimentScore" },
  { label: "Customer Intent", accessor: "customerIntentDisplay" },
  { label: "Messages", accessor: "messageCount" }
] as Column[];

export default function SentimentBreakdown() {
  const [data, setData] = useState<SentimentBreakdownItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [viewType, setViewType] = useState<SentimentViewType>("messages");
  const [sentimentFilter, setSentimentFilter] = useState<string>("all");
  const [sourceFilter, setSourceFilter] = useState<string>("all");
  const api = useApi();
  const { reportSettings, changeDateRange } = useReportSettings();
  const { displayToast } = useToastAlert();
  const dateRange = reportSettings.dateRange;

  useEffect(() => {
    async function fetch() {
      setLoading(true);
      const payload = {
        start: dateRange.from.toDate(getLocalTimeZone()),
        end: dateRange.to.toDate(getLocalTimeZone()),
        sentimentFilter: sentimentFilter !== "all" ? sentimentFilter : undefined,
        sourceFilter: viewType === "messages" && sourceFilter !== "all" ? sourceFilter : undefined
      };

      const endpoint = viewType === "messages"
        ? "reports/sentiment-breakdown"
        : "reports/conversation-sentiment-breakdown";

      const result = await api.messaging.post(endpoint, payload);
      const responseData = await result.json();

      if (viewType === "messages") {
        setData(formatMessageSentimentData(responseData || []));
      } else {
        setData(formatConversationSentimentData(responseData || []));
      }
      setLoading(false);
    }

    fetch();
  }, [api.messaging, dateRange, sentimentFilter, sourceFilter, viewType]);

  const filteredData = useMemo(() => {
    let filtered = [...data];

    if (sentimentFilter !== "all") {
      if (viewType === "messages") {
        filtered = filtered.filter(item =>
          item.contactSentiment?.toLowerCase() === sentimentFilter.toLowerCase()
        );
      } else {
        filtered = filtered.filter(item =>
          item.sentiment?.toLowerCase() === sentimentFilter.toLowerCase()
        );
      }
    }

    if (viewType === "messages" && sourceFilter !== "all") {
      filtered = filtered.filter(item =>
        item.source?.toLowerCase() === sourceFilter.toLowerCase()
      );
    }

    return filtered;
  }, [data, sentimentFilter, sourceFilter, viewType]);

  const columns = viewType === "messages" ? messageColumns : conversationColumns;

  const viewTypeItems = [
    { value: "messages", content: "Positive/Negative Ratings" },
    { value: "conversations", content: "Overall Ratings" }
  ];

  async function handleExport() {
    const payload = {
      start: dateRange.from.toDate(getLocalTimeZone()),
      end: dateRange.to.toDate(getLocalTimeZone()),
      sentimentFilter: sentimentFilter !== "all" ? sentimentFilter : undefined,
      sourceFilter: sourceFilter !== "all" ? sourceFilter : undefined
    };

    const result = await api.messaging.post(
      "reports/sentiment-breakdown/export",
      payload
    );
    
    if (result.status === 200) {
      downloadBlobFromResponse(result);
    } else {
      displayToast(Severity.Error, "Export failed");
    }
  }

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
      <div className="flex items-center justify-between">
        <DateRangePicker 
          presets={presets}
          value={dateRange} onChange={changeDateRange} 
          className="w-75"/>
        <div className="flex gap-4 items-center">
          <ToggleGroup
            items={viewTypeItems}
            value={viewType}
            onChange={(value: string) => setViewType(value as SentimentViewType)}
          />
          <SecondaryGrayButton
            label="Export"
            prefixIcon={<Upload01 />}
            onClick={handleExport}
          />
        </div>
      </div>
      <Panel className="overflow-auto h-full">
        <div className="flex flex-col h-full w-full gap-4">
          <div className="flex justify-between items-center w-full p-4">
            <label className="text-neutral-900 text-lg">
              {viewType === "messages" ? "Message" : "Conversation"} Rating Breakdown
            </label>
            <div className="flex gap-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Rating Filter
                </label>
                <select
                  className="block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
                  value={sentimentFilter}
                  onChange={(e) => setSentimentFilter(e.target.value)}
                >
                  <option value="all">All</option>
                  <option value="positive">Positive</option>
                  <option value="negative">Negative</option>
                  {viewType === "conversations" && <option value="neutral">Neutral</option>}
                </select>
              </div>

              {viewType === "messages" && (
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Source Filter
                  </label>
                  <select
                    className="block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
                    value={sourceFilter}
                    onChange={(e) => setSourceFilter(e.target.value)}
                  >
                    <option value="all">All</option>
                    <option value="agent">Agent</option>
                    <option value="bot">Bot</option>
                    <option value="contact">Contact</option>
                  </select>
                </div>
              )}
            </div>
          </div>

          <div className="px-4 flex gap-6 text-sm">
            <div className="flex items-center gap-2">
              <div className="w-3 h-3 bg-green-500 rounded-full"></div>
              <span>Positive: {filteredData.filter(d =>
                viewType === "messages"
                  ? d.contactSentiment?.toLowerCase() === "positive"
                  : d.sentiment?.toLowerCase() === "positive"
              ).length}</span>
            </div>
            <div className="flex items-center gap-2">
              <div className="w-3 h-3 bg-red-500 rounded-full"></div>
              <span>Negative: {filteredData.filter(d =>
                viewType === "messages"
                  ? d.contactSentiment?.toLowerCase() === "negative"
                  : d.sentiment?.toLowerCase() === "negative"
              ).length}</span>
            </div>
            {viewType === "conversations" && (
              <div className="flex items-center gap-2">
                <div className="w-3 h-3 bg-gray-400 rounded-full"></div>
                <span>Neutral: {filteredData.filter(d => d.sentiment?.toLowerCase() === "neutral").length}</span>
              </div>
            )}
          </div>

          <div className="grow overflow-auto h-full w-full">
            <TableBase
              columns={columns}
              data={filteredData}
            />
          </div>
        </div>
      </Panel>
    </>
  );
}

function formatMessageSentimentData(rawData: any[]): SentimentBreakdownItem[] {
  return rawData.map((item) => {
    const fullText = item.messageText || "";
    const isTruncated = fullText.length > 100;
    const truncatedText = isTruncated ? fullText.substring(0, 100) + "..." : fullText;

    return {
      ...item,
      timestamp: new Date(item.timestamp).toLocaleString("en-US", {
        month: "short",
        day: "numeric",
        year: "numeric",
        hour: "numeric",
        minute: "2-digit"
      }),
      conversationId: item.conversationId?.toString(),
      messageText: fullText,
      messageTextDisplay: isTruncated ? (
        <Tooltip text={fullText} direction="top">
          <span className="cursor-help">{truncatedText}</span>
        </Tooltip>
      ) : (
        <span>{truncatedText}</span>
      ),
      agentName: item.agentName || item.botName || "-",
      source: item.source?.charAt(0).toUpperCase() + item.source?.slice(1),
      contactSentiment: item.contactSentiment
        ? item.contactSentiment.charAt(0).toUpperCase() + item.contactSentiment.slice(1)
        : "-"
    };
  });
}

function formatConversationSentimentData(rawData: any[]): SentimentBreakdownItem[] {
  return rawData.map((item) => {
    const fullIntent = item.customerIntent || "-";
    const isTruncated = fullIntent !== "-" && fullIntent.length > 60;
    const truncatedIntent = isTruncated ? fullIntent.substring(0, 60) + "..." : fullIntent;

    return {
      ...item,
      startTimestamp: new Date(item.startTimestamp).toLocaleString("en-US", {
        month: "short",
        day: "numeric",
        year: "numeric",
        hour: "numeric",
        minute: "2-digit"
      }),
      conversationId: item.id?.toString(),
      sentiment: item.sentiment
        ? item.sentiment.charAt(0).toUpperCase() + item.sentiment.slice(1)
        : "-",
      sentimentScore: item.sentimentScore ? `${item.sentimentScore}/10` : "-",
      customerIntent: fullIntent,
      customerIntentDisplay: isTruncated ? (
        <Tooltip text={fullIntent} direction="top">
          <span className="cursor-help">{truncatedIntent}</span>
        </Tooltip>
      ) : (
        <span>{truncatedIntent}</span>
      ),
      messageCount: item.messageCount || 0
    };
  });
}