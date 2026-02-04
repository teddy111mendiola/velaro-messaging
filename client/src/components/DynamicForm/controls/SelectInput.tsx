import React from "react";
import { SelectField } from "../types";

interface Props {
  field: SelectField;
  value: any;
  onChange(value: any): void;
}

export default function SelectInput(props: Props) {
  return (
    <div>
      <label className="block" htmlFor="?">
        {props.field.label}
      </label>
      <select
        className="input w-full"
        value={props.value !== undefined ? props.value : ""}
        onChange={(e) => props.onChange(e.currentTarget.value)}
      >
        <option value=""></option>
        {props.field.options.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
    </div>
  );
}
