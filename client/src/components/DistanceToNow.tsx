import React from "react";
import formatDistanceToNow from "date-fns/formatDistanceToNow";

interface Props {
  date: Date;
}

export default function DistanceToNow(props: Props) {
  const [started, setStarted] = React.useState("");
  React.useEffect(() => {
    const start = props.date;

    function calculateStarted() {
      setStarted(formatDistanceToNow(start, { addSuffix: true }));
    }

    const interval = setInterval(calculateStarted, 30000);
    calculateStarted();

    return () => {
      clearInterval(interval);
    };
  }, [props.date]);

  return <>{started}</>;
}
