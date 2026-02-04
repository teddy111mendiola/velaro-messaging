import React, { useEffect, useState } from "react";
import StatusContext from "@/context/StatusContext";
import { UserStatusType } from "@/types";
import useApi from "@/hooks/useApi";
import useSubscribe from "@/hooks/useSubscribe";
import useProfile from "@/hooks/useProfile";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-component-lib";

export default function StatusProvider(props: { children: React.ReactNode }) {
  const [state, setState] = useState<UserStatusType>("Away");
  const api = useApi();
  const subscribe = useSubscribe();
  const { profile } = useProfile();
  const { displayToast } = useToastAlert();
  useEffect(() => {
    async function fetchStatus() {
      const resp = await api.messaging.get("UserStatus");
      const data = await resp.json();
      setState(data.status);
    }

    fetchStatus();
  }, [api.messaging]);

  function setStatus(status: UserStatusType) {
    setState(status);
    api.messaging.post("UserStatus", { status });
  }

  useEffect(
    () =>
      subscribe("user-status-updated", (data) => {
        if (data.user.id !== profile.id) {
          return;
        }

        setState(data.user.status);
        displayToast(
          Severity.Info,
          `Your status has been updated to ${data.user.status}.`
        );
      }),
    [displayToast, profile.id, subscribe]
  );

  return (
    <StatusContext.Provider value={{ status: state, setStatus }}>
      {props.children}
    </StatusContext.Provider>
  );
}
