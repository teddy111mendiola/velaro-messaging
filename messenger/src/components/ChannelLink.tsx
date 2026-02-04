import React from "react";
import { Link } from "react-router-dom";
import Tooltip from "@velaro/velaro-shared/src/components/Tooltip";

interface Props {
  active: boolean;
  link: string;
  icon: React.ReactNode;
  name: string;
}

export default function ChannelLink(props: Props) {
  return (
    <div className="flex flex-col px-0.5 justify-center relative">
      <Tooltip text={"Chat via " + props.name} direction="top" offset="25px">
        <Link to={props.link}>{props.icon}</Link>
      </Tooltip>
      {props.active && (
        <div
          className={`absolute flex-none bottom-0 w-full right-0 bg-cornflower-blue-500 rounded-t-md`}
          style={{ height: 4 }}
        ></div>
      )}
    </div>
  );
}
