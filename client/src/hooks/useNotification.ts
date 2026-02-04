import NotificationContext from "@/context/NotificationContext";
import React from "react";

export default function useNotification() {
  return React.useContext(NotificationContext);
}
