import SiteSettingsContext from "@/context/SiteSettingsContext";
import React from "react";

export default function useSiteSettings() {
  return React.useContext(SiteSettingsContext);
}
