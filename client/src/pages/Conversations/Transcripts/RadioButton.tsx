import React from "react";
import { useState } from "react";

interface Props {
  selected: boolean;
  value: string;
  label?: string;
  disabled?: boolean;
  onChange: (value: string) => void;
}

function RadioButton(props: Props) {
  const handleRadioButtonClick = () => {
    if (!props.disabled) {
      props.onChange(props.value);
    }
  };

  const radioButtonClass = `
    w-4 h-4 rounded-full border justify-center items-center gap-2 flex
    ${
      props.selected
        ? "bg-transparent border-cornflower-blue-500"
        : "bg-transparent border-slate-300"
    }
    ${
      !props.selected && !props.disabled
        ? "hover:bg-slate-100 hover:border-cornflower-blue-500"
        : ""
    }
    ${
      props.disabled && !props.selected
        ? "bg-slate-100 border-slate-300 pointer-events-none"
        : ""
    }
    ${
      props.disabled && props.selected
        ? "bg-transparent border-slate-300 pointer-events-none"
        : ""
    }
  `;

  const innerCircleClass = `
    w-2.5 h-2.5 relative rounded-full justify-center items-center gap-2 inline-flex
    ${
      props.selected && !props.disabled
        ? "bg-cornflower-blue-500"
        : props.disabled && props.selected
        ? "bg-slate-300"
        : "bg-transparent"
    }
  `;

  return (
    <div className="h-[21px] justify-start items-center gap-2 inline-flex">
      <div className="justify-start items-start gap-2 flex">
        <div className={radioButtonClass} onClick={handleRadioButtonClick}>
          {props.selected && <div className={innerCircleClass} />}
        </div>
      </div>
      <div
        className={`text-base ${
          props.disabled ? "text-slate-300" : "text-slate-800"
        }`}
      >
        {props.label}
      </div>
    </div>
  );
}

export default RadioButton;
