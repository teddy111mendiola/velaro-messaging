import useTheme from "@/hooks/useTheme";
import React from "react";

interface Props {
  className: string;
}

export default function ThemeButton(props: Props) {
  const { theme, setTheme } = useTheme();

  if (theme === "dark") {
    return (
      <button
        className={props.className}
        onClick={() => {
          setTheme("light");
        }}
      >
        <i className="far fa-moon"></i>
      </button>
    );
  } else {
    return (
      <button
        className={props.className}
        onClick={() => {
          setTheme("dark");
        }}
      >
        <i className="fas fa-sun"></i>
      </button>
    );
  }
}
