import React from "react";
import { SoundsContext } from "@/context/SoundsContext";
import { useCallback, useState } from "react";
import soundfile from "../audio/new_message.mp3";
import useStorage from "@/hooks/useStorage";

const sound = new Audio(soundfile);

export function SoundsProvider(props: { children: React.ReactNode }) {
  const storage = useStorage();
  const soundsEnabledStorage = storage.get("contact_sounds");

  const [soundsEnabled, setSoundsEnabled] = useState(
    soundsEnabledStorage === "true" || soundsEnabledStorage === undefined
      ? true
      : false
  );

  const playSound = useCallback(() => {
    if (soundsEnabled) {
      sound.play();
      console.log(sound);
    }
  }, [soundsEnabled]);

  const toggleSoundsEnabled = useCallback(() => {
    if (soundsEnabled) {
      storage.set("contact_sounds", "false");
      setSoundsEnabled(false);
    } else {
      storage.set("contact_sounds", "true");
      setSoundsEnabled(true);
    }
  }, [soundsEnabled, storage]);

  return (
    <SoundsContext.Provider
      value={{ playSound, toggleSoundsEnabled, soundsEnabled }}
    >
      {props.children}
    </SoundsContext.Provider>
  );
}
