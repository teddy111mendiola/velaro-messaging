import React from "react";
import { IconProps } from "../../../client/src/icons/types";

function IconLauncherBackground(props: IconProps) {
  return (
    <svg
      id="Launcher_close-1"
      data-name="Launcher close-1"
      xmlns="http://www.w3.org/2000/svg"
      width="60"
      height="60"
    >
      <path
        id="Rectangle_2121"
        data-name="Rectangle 2121"
        d="M30,0h0A30,30,0,0,1,60,30v0A30,30,0,0,1,30,60H0a0,0,0,0,1,0,0V30A30,30,0,0,1,30,0Z"
        fill={props.style?.background!.toString()}
      />
      <g
        id="Group_1015"
        data-name="Group 1015"
        transform="translate(0.354 0.937)"
      ></g>
      {props.children}
    </svg>
  );
}

export default IconLauncherBackground;
