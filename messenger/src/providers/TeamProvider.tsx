import TeamContext from "@/context/TeamContext";
import React, { useState } from "react";

export default function TeamProvider(props: { children: React.ReactNode }) {
  const urlParams = new URLSearchParams(window.location.search);
  const [teamId, setTeamId] = useState(parseInt(urlParams.get("teamId") || ""));

  return (
    <TeamContext.Provider value={{ teamId, setTeamId }}>
      {props.children}
    </TeamContext.Provider>
  );
}
