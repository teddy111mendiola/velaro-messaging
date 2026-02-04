import { useEffect, useState } from "react";
import useApi from "./useApi";

interface NetSuiteSubsidiary {
  id: string;
  fullname: string;
}

export default function useNetSuiteSubsidiaries() {
  const [items, setItems] = useState<NetSuiteSubsidiary[]>([]);
  const api = useApi();

  useEffect(() => {
    async function fetchConfigs() {
      const resp = await api.messaging.post(
        "NetSuite/Integrations/GetSubsidiaryList"
      );
      const json = await resp.json();
      setItems(json.items);
    }

    fetchConfigs();
  }, [api.messaging]);

  return { items };
}
