import React from "react";
export const SoundsContext = React.createContext<{
  playSound: () => void;
  soundsEnabled: boolean;
  toggleSoundsEnabled: () => void;
}>({
  playSound: () => {},
  soundsEnabled: true,
  toggleSoundsEnabled: () => {}
});
