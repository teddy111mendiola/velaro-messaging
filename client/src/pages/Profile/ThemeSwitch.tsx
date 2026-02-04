import Toggle from "@velaro/velaro-shared/src/components/Toggle";
import useTheme from "@/hooks/useTheme";
import IconMoon from "@/icons/IconMoon";
import React from "react";

export default function ThemeSwitch() {
  const { theme, setTheme } = useTheme();

  function toggleTheme() {
    setTheme(theme === "dark" ? "light" : "dark");
  }

  return (
    <div>
      <div className="mb-2 flex">
        <IconMoon className="h-6 w-6" />
        <label className="flex-1 ml-4">Dark Mode</label>
        <Toggle toggled={theme === "dark"} changeToggle={toggleTheme} />
      </div>
    </div>
  );
}
