import React from "react";
import formatDistanceToNow from "date-fns/formatDistanceToNow";

interface Props {
  dateStr: string;
}

export default function LastActivity(props: Props) {
  const formatted = React.useMemo(() => {
    const date = new Date(props.dateStr);
    return formatDistanceToNow(date, { addSuffix: true });
  }, [props.dateStr]);

  if (!props.dateStr) {
    return null;
  }

  return <div className="text-slate-gray-400">active {formatted}</div>;
}
