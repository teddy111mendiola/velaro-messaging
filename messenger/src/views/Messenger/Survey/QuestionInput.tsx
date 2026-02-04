import React, { useEffect, useState } from "react";
import {
  NetPromoterScoreInput,
  StarRatingInput,
  SurveyQuestion
} from "@velaro/velaro-component-lib";
import useApi from "@/hooks/useApi";

export function QuestionInput({
  question,
  value,
  error,
  update
}: {
  question: SurveyQuestion;
  value: string;
  error: string;
  update(value: string): void;
}) {
  const validationCss = error ? "border-red-500" : "";
  const label = question.required ? `* ${question.text}` : question.text;
  const options = question.options || [];
  const api = useApi();
  const [crmFieldOptions, setCrmFieldOptions] = useState<
    Array<{ value: string; label: string }>
  >([]);
  const [languageOptions, setLanguageOptions] = useState<
    Array<{ value: string; label: string }>
  >([]);
  const [loadingOptions, setLoadingOptions] = useState(false);

  useEffect(() => {
    const fetchCrmFieldOptions = async () => {
      if (!question.crmOptions || typeof question.crmOptions !== "object") {
        return;
      }
      setLoadingOptions(true);
      try {
        // Create a single NetSuite mapping from the crmOptions
        const mappings = [
          {
            recordType: question.crmOptions.recordType,
            netSuiteField: question.crmOptions.netSuiteField,
            control: "List"
          }
        ];
        const response = await api.messaging.post(
          "Messenger/Survey/netsuite/listfields",
          mappings
        );
        if (response.ok) {
          const fields = await response.json();
          // Extract the options for this specific field
          if (
            fields &&
            fields[question.crmOptions.recordType] &&
            fields[question.crmOptions.recordType][
              question.crmOptions.netSuiteField
            ]
          ) {
            const fieldOptions =
              fields[question.crmOptions.recordType][
                question.crmOptions.netSuiteField
              ];
            if (Array.isArray(fieldOptions)) {
              setCrmFieldOptions(
                fieldOptions.map((option: any) => ({
                  value: option.value,
                  label: option.text || option.label || option.value
                }))
              );
            }
          }
        }
      } catch (error) {
        console.error("Error fetching CRM field options:", error);
      } finally {
        setLoadingOptions(false);
      }
    };

    if (question.type === "crmField" && question.crmOptions) {
      fetchCrmFieldOptions();
    }
  }, [question.type, question.crmOptions, api.messaging]);

  useEffect(() => {
    const fetchLanguageOptions = async () => {
      setLoadingOptions(true);
      try {
        const response = await api.messaging.get("Messenger/Language");
        if (response.ok) {
          const allLanguages: Array<{ value: string; label: string }> =
            await response.json();
          // If admin selected specific languages, filter to only those
          // Options contains display names like "English", "Spanish"
          // Empty options = show all languages
          const filteredLanguages =
            options && options.length > 0
              ? allLanguages.filter((lang) => options.includes(lang.label))
              : allLanguages;
          setLanguageOptions(filteredLanguages);

          // Set default selection if no value is set yet
          // Priority: browser language -> English -> none
          if (!value && filteredLanguages.length > 0) {
            const browserLang = navigator.language?.split("-")[0]; // e.g., "fr" from "fr-FR"

            // Try to find browser language in available options
            const browserMatch = filteredLanguages.find(
              (lang) =>
                lang.value === browserLang ||
                lang.value.startsWith(browserLang + "-") ||
                lang.value === navigator.language
            );

            if (browserMatch) {
              update(browserMatch.value);
            } else {
              // Fallback to English if available
              const englishMatch = filteredLanguages.find(
                (lang) => lang.value === "en" || lang.value.startsWith("en-")
              );
              if (englishMatch) {
                update(englishMatch.value);
              }
              // Otherwise leave as empty (no selection)
            }
          }
        }
      } catch (error) {
        console.error("Error fetching language options:", error);
      } finally {
        setLoadingOptions(false);
      }
    };

    if (question.type === "language") {
      fetchLanguageOptions();
    }
  }, [question.type, options, api.messaging]);

  const renderInput = function () {
    switch (question.type) {
      case "name":
      case "email":
      case "text":
        return (
          <input
            type="text"
            className={`input w-full ${validationCss}`}
            value={value}
            onChange={(e) => update(e.currentTarget.value)}
          />
        );
      case "textArea":
        return (
          <textarea
            className={`input w-full ${validationCss}`}
            value={value}
            onChange={(e) => update(e.currentTarget.value)}
          />
        );
      case "choice": {
        return (
          <select
            className={`input w-full bg-white text-black cursor-pointer ${validationCss}`}
            onChange={(e) => update(e.currentTarget.value)}
            value={value}
          >
            <option value={""}>--select an option--</option>
            {options.map((o, i) => (
              <option key={i} value={o}>
                {o}
              </option>
            ))}
          </select>
        );
      }
      case "checkbox": {
        //delimit values with pipes for now
        const values = value.split("|");
        return options.map((option, i) => (
          <div key={i}>
            <label className="flex gap-2">
              <input
                type="checkbox"
                checked={containsOption(values, option)}
                onChange={() => {}}
                onClick={() => {
                  const newValue = containsOption(values, option)
                    ? values.filter((v) => v !== option).join("|")
                    : values.concat(option).join("|");

                  //remove trailing or leading pipes
                  newValue.replace(/^\||\|$/g, "");
                  update(newValue);
                }}
              />
              {option}
            </label>
          </div>
        ));
      }
      case "star":
        return (
          <div className="flex justify-center items-center">
            <StarRatingInput
              value={Number(value)}
              onChange={(e) => update(e.toString())}
            />
          </div>
        );
      case "netPromoterScore":
        return (
          <div className="flex justify-center items-center">
            <NetPromoterScoreInput
              value={Number(value)}
              onChange={(e) => update(e.toString())}
            />
          </div>
        );
      case "crmField":
        return (
          <select
            className={`input w-full ${validationCss} ${
              loadingOptions
                ? "bg-gray-100 text-gray-400 cursor-not-allowed"
                : "bg-white text-black cursor-pointer"
            }`}
            value={value}
            onChange={(e) => update(e.currentTarget.value)}
            disabled={loadingOptions}
          >
            <option value="">
              {loadingOptions ? "Loading options..." : "--select an option--"}
            </option>
            {crmFieldOptions.map((item, i) => (
              <option key={i} value={item.value}>
                {item.label}
              </option>
            ))}
          </select>
        );
      case "language":
        return (
          <select
            className={`input w-full ${validationCss} ${
              loadingOptions
                ? "bg-gray-100 text-gray-400 cursor-not-allowed"
                : "bg-white text-black cursor-pointer"
            }`}
            value={value}
            onChange={(e) => update(e.currentTarget.value)}
            disabled={loadingOptions}
          >
            <option value="">
              {loadingOptions ? "Loading options..." : "--select a language--"}
            </option>
            {languageOptions.map((item, i) => (
              <option key={i} value={item.value}>
                {item.label}
              </option>
            ))}
          </select>
        );
      case "label":
      default:
        return null;
    }
  };

  return (
    <div className="mb-3">
      <label className="flex left-0 text-black">{label}</label>
      {renderInput()}
      {error && <div className="text-red-500 text-sm">{error}</div>}
    </div>
  );
}
function containsOption(values: string[], option: string): boolean | undefined {
  return values.findIndex((v) => v === option) !== -1;
}

function CrmField({
  question,
  listFields
}: {
  question: SurveyQuestion;
  listFields?: any;
}) {
  let relevantListItems: any[] = [];

  if (listFields && typeof listFields === "object") {
    Object.keys(listFields).forEach((recordType) => {
      const recordData = listFields[recordType];
      if (recordData && typeof recordData === "object") {
        Object.keys(recordData).forEach((fieldName) => {
          if (fieldName === question.variable) {
            const fieldOptions = recordData[fieldName];
            if (Array.isArray(fieldOptions)) {
              relevantListItems = fieldOptions.map((option) => ({
                value: option.value,
                label: option.text || option.label
              }));
            }
          }
        });
      }
    });
  }

  return (
    <select className={`input w-full`}>
      <option value="">--select an option--</option>
      {relevantListItems.map((item, i) => (
        <option key={i} value={item.value || ""}>
          {item.label || "Unknown"}
        </option>
      ))}
    </select>
  );
}
