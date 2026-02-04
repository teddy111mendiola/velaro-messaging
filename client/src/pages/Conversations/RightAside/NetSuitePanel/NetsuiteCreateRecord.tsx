import React, { useState, useContext, useEffect, useCallback } from "react";
import { IconClose1 } from "@velaro/velaro-component-lib";
import { PrimaryBlueButton } from "@velaro/velaro-component-lib";
import useApi from "@/hooks/useApi";
import IntegrationCompleteLogo from "@velaro/velaro-component-lib/dist/images/velaro_integrations-complete.png";
import { ProfileContext } from "@velaro/velaro-component-lib";
import { MultiSelect } from "react-multi-select-component";
import useTranslations from "@/hooks/useTranslations";
import { Contact } from "@/types";

interface IntegrationsNewAppProps {
  onClose: () => void;
  selectedRecordType: string;
  selectedConfig: number;
  contact: Contact;
}

interface Option {
  value: any;
  label: string;
  key?: string;
  disabled?: boolean;
}

export default function NetsuiteCreateRecord({
  onClose,
  selectedRecordType: propSelectedRecordType,
  selectedConfig,
  contact
}: IntegrationsNewAppProps) {
  const [appName, setAppName] = useState("");
  const [submitted, setSubmitted] = useState(false);
  const api = useApi();
  const [searchTypes, setSearchTypes] = useState<Option[]>([]);
  const translation = useTranslations();
  const [selectedRecordType, setSelectedRecordType] = useState(
    propSelectedRecordType
  );
  const [createFields, setCreateFields] = useState<
    { name: string; value: string }[]
  >([]);
  const [subsidiary, setSubsidiary] = useState<
    { value: string; text: string }[]
  >([]);

  useEffect(() => {
    setSelectedRecordType(propSelectedRecordType);
  }, [propSelectedRecordType]);

  useEffect(() => {
    const options = [
      "Customer",
      "Account",
      "SupportCase",
      "Lead",
      "Prospect",
      "Contact",
      "Order"
    ];
    const newOptions = Object.values(options).map((key) => ({
      value: key,
      label: translation.key(key.toLowerCase())
    })) as Option[];
    setSearchTypes(newOptions);
  }, []);

  const fetchCreateFields = useCallback(async () => {
    if (!selectedRecordType || !selectedConfig) return;

    const resp = await api.messaging.get(
      `NetSuite/Search/GetCreateFields/${selectedRecordType}/${selectedConfig}`
    );

    const json = await resp.json();
    const mergedFields = json.map((field: { name: string; value: string }) => {
      const contactValue = Object.entries(contact || {}).find(
        ([key]) => key.toLowerCase() === field.name.toLowerCase()
      )?.[1];

      return {
        name: field.name,
        value:
          contactValue !== undefined && contactValue !== null
            ? String(contactValue)
            : field.value
      };
    });

    setCreateFields(mergedFields);
  }, [api.messaging, selectedConfig, selectedRecordType, contact]);

  useEffect(() => {
    fetchCreateFields();
  }, [fetchCreateFields]);

  const fetchSubsidiary = useCallback(async () => {
    if (!selectedRecordType || !selectedConfig) return;

    const body = {
      relayType: "getList",
      recordType: [selectedRecordType],
      fields: [
        {
          recordType: selectedRecordType,
          netSuiteField: "subsidiary"
        }
      ]
    };

    const resp = await api.messaging.post(
      `Netsuite/Integrations/RelayToRestlet/${selectedConfig}`,
      body
    );

    const json = await resp.json();
    const subsidiaryField = json.Customer?.subsidiary || [];

    const options = subsidiaryField.map((item: any) => ({
      value: item.value,
      text: item.text?.replace(/&nbsp;/g, "")?.trim() || item.value
    }));

    setSubsidiary(options);
  }, [api.messaging, selectedConfig, selectedRecordType]);

  useEffect(() => {
    fetchSubsidiary();
  }, [fetchSubsidiary]);

  const saveNetSuiteRecord = useCallback(async () => {
    if (!selectedConfig || createFields.length === 0) return;

    const payload = createFields.reduce((acc, field) => {
      acc[field.name] = field.value;
      return acc;
    }, {} as Record<string, any>);

    try {
      const response = await api.messaging.post(
        `Netsuite/Integrations/AddUpdateRecord?configId=${selectedConfig}&recordType=${selectedRecordType}`,
        payload
      );

      if (!response.ok) {
        throw new Error("Failed to save NetSuite record");
      }

      console.log("Record saved successfully");
    } catch (error) {
      console.error("Error saving record:", error);
    }
  }, [api.messaging, selectedConfig, createFields]);

  const fieldNameMappings: Record<string, string> = {
    firstname: "First Name",
    lastname: "Last Name",
    email: "Email",
    city: "City",
    state: "State",
    phone: "Phone",
    subsidiary: "Subsidiary",
    companyname: "Company Name",
    jobtitle: "Job Title"
  };

  const capitalize = (str: any): string => {
    if (!str) return "";
    return str.charAt(0).toUpperCase() + str.slice(1).toLowerCase();
  };

  return (
    <div>
      <div className="self-stretch w-full p-6 border-b flex justify-between">
        <div className="text-xl font-medium">Add to Netsuite</div>
        <IconClose1
          className="h-6 w-6 cursor-pointer"
          onClick={() => {
            onClose();
          }}
        />
      </div>

      <div className="right-aside-container flex-grow overflow-auto bg-white">
        {submitted ? (
          <div className="text-center">
            <img
              className="w-40 place-self-center"
              src={IntegrationCompleteLogo}
              alt={IntegrationCompleteLogo}
            ></img>
            <div className="justify-start text-lg font-medium text-center"></div>
            <div className="w-80 inline-flex flex-col justify-start items-center gap-2">
              <div className="justify-start text-slate-800 text-lg font-medium font-['Rubik'] leading-7">
                Contact Added to NetSuite
              </div>
              <div className="self-stretch text-center justify-start">
                <span className="text-slate-600 text-sm font-medium font-['Rubik'] leading-none">
                  {`${capitalize(contact.firstName)} ${capitalize(
                    contact.lastName
                  )}`}
                </span>
                <span className="text-slate-600 text-sm font-normal font-['Rubik'] leading-none">
                  {" "}
                  has been successfully added to your selected NetSuite record.
                </span>
              </div>
            </div>
          </div>
        ) : (
          <div className="flex flex-col">
            <div className="border-b-2 border-gray-200 p-4">
              <div className="self-stretch w-full inline-flex flex-col justify-start items-start gap-1 mb-4">
                <div className="justify-start text-slay-gray-800 text-base font-bold font-['Rubik'] leading-tight">
                  Select Record
                </div>
                <div className="self-stretch justify-start text-slay-gray-600 text-xs font-normal font-['Rubik'] leading-none">
                  Choose the NetSuite record type to add this contact.
                </div>
              </div>
              <div className="relative text-slate-800 text-sm font-normal border border-slate-300 rounded-lg w-full mb-3">
                <select
                  className={`w-full bg-white rounded-lg border-none px-4 py-2 pr-9 appearance-none focus:outline-none focus:ring-0 
                      text-slate-400" 
                    `}
                  value={selectedRecordType}
                  onChange={(e) => setSelectedRecordType(e.target.value)}
                >
                  <option
                    className="text-slate-800 text-sm font-normal"
                    value=""
                    disabled
                    hidden
                  >
                    Select record type
                  </option>
                  {searchTypes.map((option, index) => (
                    <option key={index} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
                <div className="absolute right-3 top-1/2 transform -translate-y-1/2 pointer-events-none">
                  <i className="transition fa-solid fa-angle-down text-slate-400 mr-1"></i>
                </div>
              </div>
            </div>
            <div className="border-b-2 border-gray-200 p-4">
              <div className="mb-4">
                <div className="self-stretch inline-flex flex-col justify-start items-start gap-1">
                  <div className="justify-start text-slate-800 text-base font-medium font-['Rubik'] leading-tight">
                    Fill Out Details
                  </div>
                  <div className="self-stretch justify-start text-slate-600 text-xs font-normal font-['Rubik'] leading-none">
                    Enter the required information to create the NetSuite
                    record.
                  </div>
                </div>
              </div>
              {createFields.map((field, index) => {
                const fieldName = field.name.toLowerCase();
                const label = fieldNameMappings[fieldName] || field.name;
                const showOptional =
                  fieldName === "companyname" || fieldName === "jobtitle";

                return (
                  <div className="mb-4" key={index}>
                    <label className="text-slate-800 text-sm font-medium">
                      {label}{" "}
                      {showOptional && (
                        <span className="text-slate-500 text-sm font-normal">
                          (optional)
                        </span>
                      )}
                    </label>

                    {fieldName === "subsidiary" ? (
                      <select
                        className="px-4 w-full py-2 mt-2 bg-white rounded-lg border border-slate-300 hover:border-gray-500 focus:outline-none focus:border-cornflower-blue-500"
                        value={field.value}
                        onChange={(e) => {
                          const updated = [...createFields];
                          updated[index].value = e.target.value;
                          setCreateFields(updated);
                        }}
                      >
                        <option value="">Select a subsidiary</option>
                        {subsidiary.map((option) => (
                          <option key={option.value} value={option.value}>
                            {option.text}
                          </option>
                        ))}
                      </select>
                    ) : (
                      <input
                        type="text"
                        className="px-4 w-full py-2 mt-2 bg-white rounded-lg border border-slate-300 hover:border-gray-500 focus:outline-none focus:border-cornflower-blue-500"
                        value={field.value}
                        onChange={(e) => {
                          const updated = [...createFields];
                          updated[index].value = e.target.value;
                          setCreateFields(updated);
                        }}
                      />
                    )}
                  </div>
                );
              })}

              <button
                className="w-full py-2 bg-blue-500 text-white rounded hover:bg-blue-600 text-center"
                onClick={saveNetSuiteRecord}
              >
                Add Contact
              </button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
