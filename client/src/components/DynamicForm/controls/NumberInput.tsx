import React from "react";
import { NumberField } from "../types";

interface Props {
  field: NumberField;
  value: any;
  onChange(value: any): void;
}

export default function NumberInput(props: Props) {
  return (
    <div>
      <label className="block" htmlFor="?">
        {props.field.label}
      </label>
      <input
        className="input w-full"
        type="number"
        value={props.value !== undefined ? props.value : ""}
        onChange={(e) => props.onChange(e.currentTarget.value)}
      />
    </div>
  );
}
