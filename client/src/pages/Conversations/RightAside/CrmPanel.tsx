import Select from "@/components/Select";
import { CrmConfigDetail } from "@/types";
import React, { useMemo } from "react";

interface Props {
  crmConfigList: CrmConfigDetail[];
  onChange: (id: number) => void;
  selectedCrmId: number;
}

export default function CrmPanel(props: Props) {
  const crmOptions = useMemo(() => {
    return props.crmConfigList.map((c, i) => {
      return { label: c.displayName, value: c.id };
    });
  }, [props.crmConfigList]);

  return (
    <div>
      <Select
        options={crmOptions}
        onChange={props.onChange}
        value={props.selectedCrmId}
      />
    </div>
  );
}
