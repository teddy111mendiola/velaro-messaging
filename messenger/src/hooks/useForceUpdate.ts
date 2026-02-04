import React from "react";

export default function useForceUpdate() {
  const [, setValue] = React.useState(0);
  return () => setValue((value) => value + 1);
}
