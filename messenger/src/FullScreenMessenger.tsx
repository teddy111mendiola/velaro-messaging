import React from "react";
import Messenger from "./views/Messenger";

export default function FullScreenMessenger() {
  return (
    <div className="h-full w-full overflow-hidden">
      <Messenger />
    </div>
  );
}
