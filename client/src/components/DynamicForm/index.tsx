import React from "react";
import FieldControl from "./FieldControl";
import { DynamicFormField, DynamicFormValues } from "./types";

interface Props {
  fields: DynamicFormField[];
  values: DynamicFormValues;
  onChange(values: DynamicFormValues): void;
}

export default function DynamicForm(props: Props) {
  return (
    <div>
      {props.fields.map((field) => (
        <FieldControl
          key={field.name}
          field={field}
          value={props.values[field.name]}
          onChange={(value) =>
            props.onChange({ ...props.values, [field.name]: value })
          }
        />
      ))}
    </div>
  );
}
