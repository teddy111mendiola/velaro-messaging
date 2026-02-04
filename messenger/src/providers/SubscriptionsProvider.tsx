import { SubscriptionsContext } from "@/context/SubscriptionsContext";
import useApi from "@/hooks/useApi";
import React, { useCallback, useEffect, useState } from "react";

const defaultSubscription: Subscription = {
  id: 0,
  siteId: 0,
  enableWeb: false,
  enableEmail: false,
  enableSms: false,
  enableWhatsapp: false,
  enableFacebook: false,
  enableNetsuite: false,
  enableAutomation: false,
  enableAI: false,
  enableWorkflowRules: false,
  enableFormstack: false,
  enableContacts: false,
  enableKnowledgeBase: false,
  enableInvitations: false,
  enableTicketing: false,
  enableClickToCall: false
};

export interface Subscription {
  id: number;
  siteId: number;
  enableWeb: boolean;
  enableSms: boolean;
  enableEmail: boolean;
  enableWhatsapp: boolean;
  enableFacebook: boolean;
  enableNetsuite: boolean;
  enableAutomation: boolean;
  enableAI: boolean;
  enableWorkflowRules: boolean;
  enableFormstack: boolean;
  enableContacts: boolean;
  enableKnowledgeBase: boolean;
  enableInvitations: boolean;
  enableTicketing: boolean;
  enableClickToCall: boolean;
}

export function SubscriptionsProvider(props: { children: React.ReactNode }) {
  const [subscription, setSubscription] =
    useState<Subscription>(defaultSubscription);
  const [loading, setLoading] = useState(true);
  const api = useApi();

  const fetch = useCallback(async () => {
    const response = await api.messaging.get("Messenger/Subscription");
    const data = await response.json();
    setSubscription(data);
    setLoading(false);
    return data;
  }, [api.messaging]);

  useEffect(() => {
    fetch();
  }, [fetch]);

  return (
    <SubscriptionsContext.Provider value={{ subscription, loading }}>
      {props.children}
    </SubscriptionsContext.Provider>
  );
}
