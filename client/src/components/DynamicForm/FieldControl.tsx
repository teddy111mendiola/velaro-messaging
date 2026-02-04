import React from "react";
import NumberInput from "./controls/NumberInput";
import SelectInput from "./controls/SelectInput";
import TextAreaInput from "./controls/TextAreaInput";
import TextInput from "./controls/TextInput";
import { DynamicFormField } from "./types";

interface Props {
  field: DynamicFormField;
  value: any;
  onChange(value: any): void;
}

export default function FieldControl(props: Props) {
  const { field, ...rest } = props;

  switch (field.type) {
    case "text":
      return <TextInput field={field} {...rest} />;
    case "number":
      return <NumberInput field={field} {...rest} />;
    case "textarea":
      return <TextAreaInput field={field} {...rest} />;
    case "select":
      return <SelectInput field={field} {...rest} />;
    default:
      return <div>Unknown</div>;
  }
}
