import React from "react";

export interface SelectOption<T extends string | number> {
  label: string;
  value: T;
  disabled?: boolean; // new
}

export default function SelectWithDisabled<T extends string | number>({
  className,
  options,
  value,
  onChange
}: {
  className?: string;
  options: Record<T, string> | SelectOption<T>[];
  value: T;
  onChange(value: T): void;
}) {
  function renderOptions() {
    const isArray = Array.isArray(options);
    if (!isArray) {
      const optionList = Object.keys(options) as T[];
      return (
        <>
          {optionList.map((c, i) => (
            <option key={i} value={c}>
              {(options as Record<T, string>)[c]}
            </option>
          ))}
        </>
      );
    } else {
      return (
        <>
          {(options as SelectOption<T>[]).map((c, i) => (
            <option key={i} value={c.value} disabled={c.disabled}>
              {c.label}
            </option>
          ))}
        </>
      );
    }
  }

  return (
    <select
      className={`cursor-pointer h-10 ${className || ""}`}
      value={value || ""}
      onChange={(e) => onChange(e.currentTarget.value as T)}
    >
      {renderOptions()}
    </select>
  );
}
