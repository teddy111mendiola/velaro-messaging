import React from "react";
import TeamContext from "@/context/TeamContext";

export default function useTeam() {
  return React.useContext(TeamContext);
}
