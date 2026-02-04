import { useCallback, useEffect, useState } from "react";
import useApi from "./useApi";
import { Survey } from "@velaro/velaro-component-lib";

export default function useSurvey(url: string) {
  const [survey, setSurvey] = useState<Survey | null>(null);
  const [loading, setLoading] = useState(true);
  const api = useApi();

  const fetch = useCallback(async () => {
    const response = await api.messaging.get(url);
    if (response.status === 204) {
      setLoading(false);
      return;
    }

    const result = (await response.json()) as Survey;
    setSurvey(result);
    setLoading(false);
  }, [api.messaging, url]);

  useEffect(() => {
    fetch();
  }, [fetch]);

  return { survey, loading };
}
