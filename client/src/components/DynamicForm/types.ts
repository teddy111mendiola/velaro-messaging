export interface SelectOption {
  label: string;
  value: string;
}

export type TextField = {
  type: "text";
  name: string;
  label: string;
};

export type NumberField = {
  type: "number";
  name: string;
  label: string;
};

export type TextAreaField = {
  type: "textarea";
  name: string;
  label: string;
};

export type SelectField = {
  type: "select";
  name: string;
  label: string;
  options: SelectOption[];
};

export type DynamicFormField =
  | TextField
  | NumberField
  | TextAreaField
  | SelectField;

export type DynamicFormValues = { [key: string]: any };
