import React, { useCallback } from "react";
import { FrameVisibilityContext } from "@/context/FrameVisibilityContext";
import { FrameVisibility } from "@/types";
import useStorage from "@/hooks/useStorage";

export default function FrameVisibilityProvider(props: {
  children: React.ReactNode;
}) {
  const storage = useStorage();

  // Clean up any old "hidden" or "maximized" values from localStorage
  const storedVisibility = storage.get("frame_visibility");
  if (storedVisibility === "hidden" || storedVisibility === "maximized") {
    storage.set("frame_visibility", "minimized");
  }

  const [frameVisibility, setFrameVisibility] = React.useState<FrameVisibility>("minimized");

  const changeVisibility = useCallback(
    (visibility: FrameVisibility) => {
      // Filter out "hidden" state (legacy)
      const safeVisibility: FrameVisibility =
        visibility === "hidden" ? "minimized" : visibility;

      setFrameVisibility(safeVisibility);

      // Only persist "minimized" state, never "maximized" (prevents auto-open on reload)
      if (safeVisibility === "minimized") {
        storage.set("frame_visibility", safeVisibility);
      }
    },
    [storage]
  );

  return (
    <FrameVisibilityContext.Provider
      value={{ frameVisibility, setFrameVisibility: changeVisibility }}
    >
      {props.children}
    </FrameVisibilityContext.Provider>
  );
}
