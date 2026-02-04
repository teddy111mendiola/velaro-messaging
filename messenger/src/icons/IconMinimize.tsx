import React from "react";
import { IconProps } from "../../../client/src/icons/types";

function IconMinimize(props: IconProps) {
  return (
    <svg
      id="Minimize"
      xmlns="http://www.w3.org/2000/svg"
      width={props.width}
      height={props.height}
      viewBox="0 0 24 24"
      fill={props.fill}
      {...props}
    >
      <rect
        id="Rectangle_628"
        data-name="Rectangle 628"
        width={props.width}
        height={props.height}
        fill={props.fill}
        opacity="0"
      />
      <path
        id="Path_2054"
        data-name="Path 2054"
        d="M-3591.067-1287.679h-14.222a.828.828,0,0,1-.889-.75.828.828,0,0,1,.889-.75h14.222a.828.828,0,0,1,.889.75A.828.828,0,0,1-3591.067-1287.679Z"
        transform="translate(3610.179 1300.179)"
        fill={props.fill}
      />
    </svg>
  );
}

export default IconMinimize;
