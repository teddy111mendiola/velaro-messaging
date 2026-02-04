import { IconCheck, IconMinus } from "@velaro/velaro-component-lib";
import { MouseEventHandler } from "react";
import React from "react";

interface Props {
  onClick: MouseEventHandler<HTMLDivElement>;
  checked: boolean;
  label?: string;
  disabled?: boolean;
  indeterminate?: boolean;
}

function Checkbox({ onClick, checked, label, disabled, indeterminate }: Props) {
  const checkboxClass = `
  w-4 h-4 rounded border justify-center items-center gap-2 flex
  ${!checked && !indeterminate && !disabled ? "bg-white border-slate-300" : ""}
  ${
    checked && !disabled
      ? "bg-cornflower-blue-500 border-cornflower-blue-500 hover:bg-cornflower-blue-500 hover:shadow-[0_0_0_2px_#cfe2fa]"
      : ""
  }
  ${
    indeterminate && !disabled
      ? "bg-cornflower-blue-500 border-cornflower-blue-500 hover:shadow-[0_0_0_2px_#cfe2fa]"
      : !disabled
      ? "hover:border-cornflower-blue-500 hover:bg-cornflower-blue-50"
      : ""
  }
  ${
    disabled && !(checked || indeterminate)
      ? "bg-slate-100 border-slate-300 pointer-events-none"
      : ""
  }
  ${
    disabled && (checked || indeterminate)
      ? "bg-cornflower-blue-300 border-cornflower-blue-300 pointer-events-none"
      : ""
  }
`;

  return (
    <div className="h-[21px] justify-start items-center inline-flex">
      <div className="justify-start items-center gap-2 flex">
        <div className={checkboxClass} onClick={onClick}>
          {indeterminate && (
            <div>
              <IconMinus className="text-white" />
            </div>
          )}
          {checked && !indeterminate && (
            <div>
              <IconCheck className="text-white" />
            </div>
          )}
        </div>

        {label && (
          <div
            onClick={onClick}
            className={`text-base cursor-pointer ${
              disabled ? "text-slate-300" : "text-slate-800"
            }`}
          >
            {label}
          </div>
        )}
      </div>
    </div>
  );
}

export default Checkbox;
