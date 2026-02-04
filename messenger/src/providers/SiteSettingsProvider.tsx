import React from "react";
import { SoundsContext } from "@/context/SoundsContext";
import { useCallback, useState } from "react";
import soundfile from "../audio/new_message.mp3";
import useStorage from "@/hooks/useStorage";
import SiteSettingsContext from "@/context/SiteSettingsContext";
import useApi from "@/hooks/useApi";
import { defaultSiteSettings, SiteSettings } from "@/types";

export function SiteSettingsProvider(props: { children: React.ReactNode }) {
  const [settings, setSettings] = useState<SiteSettings>(defaultSiteSettings);
  const api = useApi();

  React.useEffect(() => {
    async function fetchSiteSettings() {
      const response = await api.messaging.get("Messenger/SiteSettings");
      const settingsData = (await response.json()) as SiteSettings;
      setSettings(settingsData);
    }
    fetchSiteSettings();
  }, [api]);

  return (
    <SiteSettingsContext.Provider value={{ settings }}>
      {props.children}
    </SiteSettingsContext.Provider>
  );
}
