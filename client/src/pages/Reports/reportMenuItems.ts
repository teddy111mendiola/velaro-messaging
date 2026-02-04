import { MenuItemDetails } from "./types";

const reportMenuItems = [
  {
    label: "Conversations",
    route: "conversations",
    children: [
      { label: "Overview", route: "overview" },
      { label: "Breakdown", route: "breakdown" }
    ]
  },
  {
    label: "Satisfaction",
    route: "sentiment",
    children: [
      { label: "Overview", route: "overview" },
      { label: "Breakdown", route: "breakdown" }
    ]
  }
] as MenuItemDetails[];

export default reportMenuItems;
