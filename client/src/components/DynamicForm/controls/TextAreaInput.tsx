import React from "react";
import { TextAreaField } from "../types";

interface Props {
  field: TextAreaField;
  value: any;
  onChange(value: any): void;
}

export default function TextAreaInput(props: Props) {
  return (
    <div>
      <label className="block" htmlFor="?">
        {props.field.label}
      </label>
      <textarea
        className="input w-full"
        value={props.value !== undefined ? props.value : ""}
        onChange={(e) => props.onChange(e.currentTarget.value)}
      ></textarea>
    </div>
  );
}
