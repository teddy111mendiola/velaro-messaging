import React from "react";

interface Props {
  teamId: number;
  setTeamId(teamId: number): void;
}

export default React.createContext<Props>({
  teamId: 0,
  setTeamId: () => {}
});
