import React from "react";
import AppLoading from "@/components/AppLoading";
import useAuth from "@/hooks/useAuth";
import useApi from "@/hooks/useApi";

export default function Logout() {
  const auth = useAuth();
  const api = useApi();

  React.useLayoutEffect(() => {
    api.messaging.post("UserStatus", { status: "Offline" });
    auth.logout();
  }, [auth, api.messaging]);

  return <AppLoading />;
}
