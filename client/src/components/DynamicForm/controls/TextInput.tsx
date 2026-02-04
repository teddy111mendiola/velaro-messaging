import React from "react";
import { TextField } from "../types";

interface Props {
  field: TextField;
  value: any;
  onChange(value: any): void;
}

export default function TextInput(props: Props) {
  return (
    <div>
      <label className="block" htmlFor="?">
        {props.field.label}
      </label>
      <input
        className="input w-full"
        type="text"
        value={props.value !== undefined ? props.value : ""}
        onChange={(e) => props.onChange(e.currentTarget.value)}
      />
    </div>
  );
}
