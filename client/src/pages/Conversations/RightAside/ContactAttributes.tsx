import React, { useState } from "react";
import DynamicForm from "@/components/DynamicForm";

import {
  DynamicFormField,
  DynamicFormValues
} from "@/components/DynamicForm/types";

export default function ContactAttributes() {
  const [fields, setFields] = useState<DynamicFormField[]>([
    { type: "text", name: "a", label: "a" },
    { type: "number", name: "b", label: "b" },
    { type: "textarea", name: "c", label: "c" },
    {
      type: "select",
      name: "d",
      label: "d",
      options: [{ label: "e", value: "e" }]
    }
  ]);

  const [values, setValues] = useState<DynamicFormValues>({
    a: "got it."
  });

  return (
    <div className="p-5">
      <h2>Contact Attributes:</h2>
      <form
        onSubmit={(e) => {
          e.preventDefault();
          console.log("submit", values);
        }}
      >
        <DynamicForm
          fields={fields}
          values={values}
          onChange={(s) => setValues(s)}
        />
        <button className="btn btn-green" type="submit">
          Save Changes
        </button>
        <button className="btn btn-green" type="button">
          Reset
        </button>
      </form>
    </div>
  );
}
