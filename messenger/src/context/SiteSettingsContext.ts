import { defaultSiteSettings, SiteSettings } from "@/types";
import React from "react";

export const defaultSiteSettingsContext = {
  settings: defaultSiteSettings
};

interface Props {
  settings: SiteSettings;
}

const SiteSettingsContext = React.createContext<Props>(
  defaultSiteSettingsContext
);

export default SiteSettingsContext;
