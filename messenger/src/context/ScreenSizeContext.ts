import React from "react";

interface Props {
  width: number;
  height: number;
}

export const ScreenSizeContext = React.createContext<Props>({
  width: 0,
  height: 0
});
