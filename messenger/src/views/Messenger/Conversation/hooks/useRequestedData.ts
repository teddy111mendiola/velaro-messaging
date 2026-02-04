import useSubscribe from "@/hooks/useSubscribe";
import { DataFieldRequest, HubMessages } from "@/types";
import { useEffect, useState } from "react";

export default function useRequestedData(initialValue?: DataFieldRequest[]) {
  const subscribe = useSubscribe();
  const [requestedData, setRequestedData] = useState<DataFieldRequest[]>(
    initialValue || []
  );

  useEffect(
    () =>
      subscribe(
        "receive-requested-data",
        (data: HubMessages.ReceiveRequestedData) => {
          setRequestedData(data.requestedData);
        }
      ),
    [subscribe]
  );

  useEffect(
    () =>
      subscribe("automation-done", (data: HubMessages.AutomationDone) => {
        setRequestedData([]);
      }),
    [subscribe]
  );

  return { requestedData, setRequestedData };
}
