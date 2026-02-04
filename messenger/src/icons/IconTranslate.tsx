import React from "react";

interface Props {
  color?: string;
  className?: string;
}

export default function IconTranslate({ color = "#000000", className = "" }: Props) {
  return (
    <svg
      className={className}
      width="20"
      height="20"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
    >
      <path
        d="M3 5H15M9 3V5M10.048 12.086C9.422 13.198 8.565 14.178 7.536 14.965M13 17.998C13 17.998 11.208 16.692 9.5 14.5M9.5 14.5C8.13 12.945 7 10.975 7 10.975M9.5 14.5C10.792 16.192 13 17.998 13 17.998M5.5 21C5.5 21 6.375 19.5 7.536 17.965C8.125 17.197 9 16.192 9.5 15.5"
        stroke={color}
        strokeWidth="2"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
      <path
        d="M14 21H21M17.5 14V21"
        stroke={color}
        strokeWidth="2"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}
