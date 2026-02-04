import React from "react";
import { IconProps } from "../../../client/src/icons/types";

function IconLauncherClosed(props: IconProps) {
  return (
    <svg
      id="Launcher_close-1"
      data-name="Launcher close-1"
      xmlns="http://www.w3.org/2000/svg"
      width="60"
      height="60"
    >
      <animate attributeName="opacity" from="0" to="1" dur="300ms" />
      <g
        id="Group_1015"
        data-name="Group 1015"
        transform="translate(0.354 0.937)"
      >
        <g
          id="Group_993"
          data-name="Group 993"
          transform="translate(-0.354 -0.144)"
          opacity="0"
        >
          <line
            id="Line_13"
            data-name="Line 13"
            x2="24"
            y2="24"
            transform="translate(18 18)"
            fill="none"
            stroke="#fff"
            strokeLinecap="round"
            strokeWidth="3"
          />
          <line
            id="Line_14"
            data-name="Line 14"
            x1="24"
            y2="24"
            transform="translate(18 18)"
            fill="none"
            stroke="#fff"
            strokeLinecap="round"
            strokeWidth="3"
          />
        </g>
        <g
          id="Group_992"
          data-name="Group 992"
          transform="translate(-868.544 -106.25)"
        >
          <path
            id="Path_2119"
            data-name="Path 2119"
            d="M130.791,28.968a49.521,49.521,0,0,0-30.136,0l-.066.039c-4.272,10.722,0,23.715,0,23.715.8.26,1.6.486,2.388.7L101.5,58.355s5.263-.321,8.379-3.631a48.663,48.663,0,0,0,20.845-2l.066-.039c4.272-10.721,0-23.715,0-23.715"
            transform="translate(782.5 94.68)"
            fill="#fff"
          />
          <line
            id="Line_20"
            data-name="Line 20"
            x2="18.234"
            transform="translate(889.836 132.482)"
            fill="none"
            stroke={props.style?.background!.toString()}
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth="2.5"
          />
          <line
            id="Line_21"
            data-name="Line 21"
            x2="10.965"
            transform="translate(889.701 138.271)"
            fill="none"
            stroke={props.style?.background!.toString()}
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth="2.5"
          />
          <line
            id="Line_22"
            data-name="Line 22"
            x2="0.977"
            transform="translate(905.548 138.271)"
            fill="none"
            stroke={props.style?.background!.toString()}
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth="2.5"
          />
        </g>
      </g>
    </svg>
  );
}

export default IconLauncherClosed;
