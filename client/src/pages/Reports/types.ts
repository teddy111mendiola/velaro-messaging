import { CalendarDate } from "@internationalized/date";
import { Column } from "@velaro/velaro-component-lib";

export interface ReportSettings {
  dateRange: DateRangeValue;
  conversationsSettings: ConversationsReportSettings;
}

export interface ConversationsReportSettings {
  groupBy: GroupBy;
  chartType: ConversationsReportChartType;
  columnSettings: ColumnSetting[];
  filterSettings: FilterSetting[];
}

export interface FilterSetting {
  column: string;
  operator: string;
  value: string;
}

export interface ColumnSetting {
  column: Column;
  enabled: boolean;
}

export interface Series {
  name: string;
  data: number[];
}

export interface DateRangeValue {
  from: CalendarDate;
  to: CalendarDate;
}

export type GroupBy = "hour" | "day" | "week" | "month";

export type ConversationsReportChartType = "line" | "area" | "bar";

export interface MenuItemDetails {
  label: string;
  route: string;
  children: SubMenuItemDetails[];
}

export interface SubMenuItemDetails {
  label: string;
  route: string;
}
