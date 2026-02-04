import LoadingSpinner from "@velaro/velaro-shared/src/components/LoadingSpinner";
import useApi from "@/hooks/useApi";
import useNetSuiteConfigs from "@/hooks/useNetSuiteConfigs";
import { ConversationBase } from "@/types";
import React, {
  useCallback,
  useEffect,
  useMemo,
  useRef,
  useState
} from "react";
import { MultiSelect } from "react-multi-select-component";
import CrmSearchResult from "../CrmSearchResult";
import Panel from "../Panel";
import NetSuiteModal from "./NetSuiteModal";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";
import useTranslations from "@/hooks/useTranslations";
import useConversationAttributes from "@/hooks/useConversationAttributes";
import NetsuiteFileUploader from "./NetsuiteFileUploader";
import { Contact } from "@/types";
import NetsuiteCreateRecord from "./NetsuiteCreateRecord";
import { useResizeFrame } from "@/hooks/useResizeFrame";
import IconSearch from "@/icons/IconSearch";

interface Props {
  contact: Contact;
  conversation: ConversationBase;
}

interface NetSuiteSearchResult {
  recordType: string;
  id: string;
  fields: Record<string, any>;
  showInSearchFields: string[];
  showOnSelectFields: string[];
}

interface Option {
  value: any;
  label: string;
  key?: string;
  disabled?: boolean;
}

export default function NetSuitePanel(props: Props) {
  const [contact, setContact] = useState({
    ...props.conversation.contact
  });
  if (contact.id !== props.conversation.contact.id) {
    setContact({
      ...props.conversation.contact
    });
  }
  const { items, loading } = useNetSuiteConfigs();
  const [searchText, setSearchText] = useState("");
  const [searchFieldType, setSearchFieldType] = useState<Option[]>([]);
  const [searchTypes, setSearchTypes] = useState<Option[]>([]);
  const [recordType, setRecordType] = useState("");
  const [searchResults, setSearchResults] = useState<NetSuiteSearchResult[]>(
    []
  );
  const [searchLoading, setSearchLoading] = useState<boolean>(false);
  const [showModal, setShowModal] = useState(false);
  const [modalRecordType, setModalRecordType] = useState("");
  const [selectedSearchType, setSelectedSearchType] = useState<Option[]>([]);
  const [selectedSearchFieldType, setSelectedSearchFieldType] = useState<
    Option[]
  >([]);
  const [selectedConfig, setSelectedConfig] = useState<number>(items[0]?.id);
  const [readyToSearch, setReadyToSearch] = useState<boolean>(true);

  const api = useApi();
  const toastAlert = useToastAlert();
  const translation = useTranslations();
  const { conversationAttributes } = useConversationAttributes(
    props.conversation.id
  );
  const [hasCustomerResults, setHasCustomerResults] = useState<boolean | null>(
    null
  );
  const [showAddRecordPanel, setShowAddRecordPanel] = useState(false);
  const { width, onMouseDown } = useResizeFrame("left", 400);
  const [filteredRecords, setFilteredRecords] = useState<any[]>([]);
  const [selectedRecordID, setSelectedRecordID] = useState<string>("");
  const [customerData, setCustomerData] = useState<any[]>([]);
  const [createFields, setCreateFields] = useState<
    { name: string; value: string }[]
  >([]);

  const fetchCreateFields = useCallback(async () => {
    if (!recordType || !selectedConfig) return;

    const resp = await api.messaging.get(
      `NetSuite/Search/GetCreateFields/${recordType}/${selectedConfig}`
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
  }, [api.messaging, selectedConfig, recordType, contact]);

  useEffect(() => {
    fetchCreateFields();
  }, [fetchCreateFields]);

  useEffect(() => {
    if (recordType && customerData) {
      const filtered = Object.values(customerData).filter(
        (item: any) => item.searchstage === recordType
      );
      setFilteredRecords(filtered);
    }
  }, [recordType, customerData]);

  useEffect(() => {
    if (!loading) {
      setSelectedConfig(items[0]?.id);
    }
  }, [items, loading]);

  useEffect(() => {
    if (searchResults.length === 0) {
      setReadyToSearch(true);
      return;
    }
    setReadyToSearch(false);
  }, [searchResults.length]);

  useEffect(() => {
    if (searchResults.length === 0) {
      setReadyToSearch(true);
      return;
    }
    setReadyToSearch(false);
  }, [searchResults.length]);

  async function search(
    searchText: string,
    searchRecordType: Option[],
    selectedSearchFieldType: Option[]
  ) {
    if (!searchText || !searchRecordType || !selectedSearchFieldType) {
      console.log("One or more fields empty in search");
      toastAlert.displayToast(Severity.Error, "One or more fields empty.");
      return;
    }
    setSearchResults([]);
    setSearchLoading(true);
    const standardizedSearchRecordType = searchRecordType.map(
      (map) => map.value
    );
    const standardizedSearchFieldType = selectedSearchFieldType.map(
      (map) => map.value
    );

    const searchResp = await api.messaging.post("NetSuite/Search", {
      selectedConfig: selectedConfig,
      searchRecordType: standardizedSearchRecordType,
      searchText: searchText,
      searchFieldType: standardizedSearchFieldType
    });

    const showInSearchResp = await api.messaging.post(
      "NetSuite/Search/ShowInSearch",
      {
        selectedConfig: selectedConfig,
        searchRecordType: standardizedSearchRecordType
      }
    );

    const showOnSelectResp = await api.messaging.post(
      "NetSuite/Search/ShowOnSelect",
      {
        selectedConfig: selectedConfig,
        searchRecordType: standardizedSearchRecordType
      }
    );

    const showInSearchJson = await showInSearchResp.json();
    const showOnSelectJson = await showOnSelectResp.json();

    if (searchResp.ok) {
      const json = await searchResp.json();
      let clone: NetSuiteSearchResult[] = [];
      searchRecordType.forEach((element) => {
        const jsonFields = json[element.value];
        const newResults = Object.values(jsonFields).map((key, i) => ({
          recordType: element.value,
          id: element.value + i,
          fields: key,
          showInSearchFields: showInSearchJson[element.value],
          showOnSelectFields: showOnSelectJson[element.value]
        })) as NetSuiteSearchResult[];
        clone = [...clone, ...newResults];
      });
      setSearchResults(clone);
    } else {
      toastAlert.displayToast(Severity.Error, "An unexpected error occurred.");
    }
    setSearchLoading(false);
  }

  const fetchSearchFields = useCallback(async () => {
    if (selectedSearchType.length === 0) {
      setSearchFieldType([]);
      return;
    }
    const recordTypes = selectedSearchType.map((type) => type.value);
    const resp = await api.messaging.post(
      `NetSuite/Search/Fields/${selectedConfig}`,
      {
        selectedConfig: selectedConfig,
        searchRecordType: recordTypes
      }
    );

    const json = await resp.json();
    const options: Option[] = [];
    json.forEach((element: any) => {
      const value = {
        value: element,
        label: element
      };
      options.push(value);
    });
    setSearchFieldType(options);
  }, [api.messaging, selectedConfig, selectedSearchType]);

  useEffect(() => {
    if (selectedSearchType.length === 0) return;
    fetchSearchFields();
  }, [fetchSearchFields, selectedSearchType]);

  // This is the REST method of saving records, this is currently not supported for all record types in NetSuite so we are leaving commented for now
  // async function add() {
  //   const resp = await api.messaging.post("NetSuite/Integrations/SaveRecord", {
  //     id: props.conversation.contact.id,
  //     email: props.conversation.contact.email,
  //     phone: props.conversation.contact.phone,
  //     name: props.conversation.contact.name
  //   });

  //   if (resp.ok) {
  //     const data = await resp.json();
  //   } else {
  //     toastAlert.displayToast(Severity.Error, "An unexpected error occurred.");
  //   }
  // }

  const onClickSearch = () => {
    search(searchText, selectedSearchType, selectedSearchFieldType);
  };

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

  if (!items) {
    return null;
  }

  const contactEditFields: {
    field: keyof Contact;
    label: string;
    icon: string;
    onclick?: () => void;
  }[] = [
    { field: "name", label: translation.key("name"), icon: "fa fa-user" },
    {
      field: "email",
      label: translation.key("email"),
      icon: "fa-regular fa-envelope"
    },
    { field: "phone", label: translation.key("phone"), icon: "fa fa-phone" }
  ];

  const location = useMemo(() => {
    if (
      !contact.address &&
      !contact.city &&
      !contact.state &&
      !contact.country
    ) {
      return "";
    }
    return `${contact.address || ""} ${contact.city || ""} ${
      contact.state || ""
    } ${contact.country || ""}`;
  }, [contact]);

  const saveNetSuiteRecord = useCallback(async () => {
    if (!selectedConfig || createFields.length === 0) return;

    const payload = createFields.reduce((acc, field) => {
      acc[field.name] = field.value;
      return acc;
    }, {} as Record<string, any>);

    payload.id = selectedRecordID;
    payload.payloadType = "Patch";

    try {
      const response = await api.messaging.post(
        `Netsuite/Integrations/AddUpdateRecord?configId=${selectedConfig}&recordType=${recordType}`,
        payload
      );

      if (!response.ok) {
        throw new Error("Failed to save NetSuite record");
      }

      const fname = contact.firstName ?? "";
      const lname = contact.lastName ?? "";
      toastAlert.displayToast(
        Severity.Info,
        `${capitalizeFirstLetter(fname)} ${capitalizeFirstLetter(
          lname
        )}  has been successfully synced with NetSuite.`
      );
    } catch (error) {
      console.error("Error saving record:", error);
    }
  }, [api.messaging, selectedConfig, createFields, selectedRecordID, contact]);

  useEffect(() => {
    if (!selectedConfig || conversationAttributes.length === 0) return;

    const fetchNetSuiteSearch = async () => {
      try {
        const autoSearchResp = await api.messaging.post("NetSuite/AutoSearch", {
          contact: contact,
          selectedConfig: selectedConfig,
          searchRecordType: "Customer, Contact, Account"
        });

        if (autoSearchResp.ok) {
          const json = await autoSearchResp.json();
          const customerData = json?.Customer;
          const contactData = json?.Contact;
          const accountData = json?.Account;

          if (
            (customerData && Object.keys(customerData).length > 0) ||
            (contactData && Object.keys(contactData).length > 0) ||
            (accountData && Object.keys(accountData).length > 0)
          ) {
            setHasCustomerResults(true);
            setCustomerData(customerData);
          } else {
            setHasCustomerResults(false);
          }
        } else {
          toastAlert.displayToast(
            Severity.Error,
            "An unexpected error occurred."
          );
        }
        setSearchLoading(false);
      } catch (error) {
        console.error("Error fetching NetSuite search:", error);
      }
    };

    fetchNetSuiteSearch();
  }, [conversationAttributes, selectedConfig]);

  const capitalizeFirstLetter = (string: string) => {
    if (!string) return "";
    return string.charAt(0).toUpperCase() + string.slice(1).toLowerCase();
  };

  return (
    <div>
      <div className="">
        <div className="">
          <div className="border-b-2 border-gray-200 p-6">
            <div className="justify-start mb-4 text-slate-gray-800 text-sm font-medium font-['Rubik'] leading-none">
              Contact Info
            </div>
            {contactEditFields.map((f, i) => (
              <div key={i}>
                <div className="flex items-center my-2">
                  <div className="text-slate-gray-400 w-6">
                    <i className={f.icon}></i>
                  </div>
                  <div className="text-slate-gray-800 text-sm font-normal">
                    {contact[f.field as keyof Contact]?.toString() || ""}
                  </div>
                </div>
              </div>
            ))}
            <div className="flex items-center my-2">
              <div className="text-slate-gray-400 w-6">
                <i className="fa fa-location-dot"></i>
              </div>
              <div className="text-slate-gray-800 text-sm font-normal">
                {location}
              </div>
            </div>
          </div>
          <div className="border-b-2 border-gray-200 p-6">
            <div className="font-bold dark:text-white">
              {" "}
              Search Record
              {/* {translation.key("search_record_type")} */}
            </div>
            <MultiSelect
              className="w-full mb-3"
              options={searchTypes}
              value={selectedSearchType}
              onChange={setSelectedSearchType}
              labelledBy="Select"
            ></MultiSelect>
            <div className="flex items-center w-full border border-gray-300 rounded">
              <input
                type="text"
                className="flex-grow px-3 py-2 rounded-2xl focus:outline-none"
                placeholder={translation.key("search") + "..."}
                value={searchText}
                onChange={(e) => setSearchText(e.target.value)}
                onKeyDown={(e) => {
                  if (e.key === "Enter") {
                    onClickSearch();
                  }
                }}
              />
              <div
                className="p-2 cursor-pointer hover:bg-gray-200 rounded-r  text-slate-gray-400"
                onClick={onClickSearch}
              >
                <IconSearch />
              </div>
            </div>
          </div>
          {hasCustomerResults !== null && (
            <div className="border-b-2 border-gray-200 p-6">
              <div className="font-bold dark:text-white mb-4">
                Review Record
              </div>

              <div className="mb-4 rounded-lg outline outline-1 outline-BR-Border-Default bg-slate-50 border-l-[6px] border-slate-200 p-6">
                {recordType?.trim() &&
                hasCustomerResults &&
                filteredRecords.length > 0 ? (
                  <div>
                    <div className="text-slate-600 text-sm font-medium mb-2">
                      Existing Record Found
                    </div>
                    <div className="text-slate-600 text-sm">
                      Existing NetSuite record is linked to this contact. Choose
                      which record to sync below.
                    </div>
                  </div>
                ) : recordType?.trim() &&
                  hasCustomerResults &&
                  filteredRecords.length === 0 ? (
                  <div>
                    <div className="text-slate-600 text-sm font-medium mb-2">
                      No Record Found
                    </div>
                    <div className="text-slate-600 text-sm">
                      No associated NetSuite record found for this contact.
                      Click below to add a new record.
                    </div>
                  </div>
                ) : (
                  <div>
                    <div className="text-slate-600 text-sm font-medium mb-2">
                      {hasCustomerResults
                        ? "Existing Record Found"
                        : "No Record Found"}
                    </div>
                    <div className="text-slate-600 text-sm">
                      {hasCustomerResults
                        ? "Existing NetSuite record is linked to this contact. Choose which record to sync below."
                        : "No associated NetSuite record found for this contact. Click below to add a new record."}
                    </div>
                  </div>
                )}
              </div>

              <div className="relative mb-3">
                <select
                  className="w-full bg-white border border-slate-300 rounded-lg px-4 py-2 pr-9 text-sm text-slate-800 appearance-none focus:outline-none"
                  value={recordType}
                  onChange={(e) => setRecordType(e.target.value)}
                >
                  <option value="" disabled hidden>
                    {hasCustomerResults
                      ? "Select record to sync"
                      : "Select record type"}
                  </option>
                  {searchTypes.map((option, index) => (
                    <option key={index} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
                <div className="absolute right-3 top-1/2 transform -translate-y-1/2 pointer-events-none">
                  <i className="fa-solid fa-angle-down text-slate-400" />
                </div>
              </div>

              {filteredRecords.length > 0 && (
                <div className="mt-4 mb-4">
                  <div className="space-y-2">
                    <div className="flex items-center justify-between px-4 py-2">
                      <label className="flex items-center space-x-2 cursor-pointer text-slate-gray-800 text-sm font-normal">
                        <input
                          type="checkbox"
                          checked={selectedRecordID === "ALL"}
                          onChange={(e) => {
                            const newID = e.target.checked ? "ALL" : "";
                            setSelectedRecordID(newID);
                          }}
                          className="form-checkbox"
                        />
                        <span className="text-slate-gray-800 text-sm font-normal">
                          All {recordType}
                        </span>
                      </label>
                    </div>

                    {filteredRecords.map((record) => {
                      const isSelected =
                        selectedRecordID === "ALL" ||
                        selectedRecordID === record.id;

                      return (
                        <div
                          key={record.id}
                          className={`flex items-center justify-between px-4 py-2  text-slate-gray-800 text-sm font-normal`}
                        >
                          <label className="flex items-center space-x-2 cursor-pointer">
                            <input
                              type="checkbox"
                              checked={isSelected}
                              onChange={(e) => {
                                const newID = e.target.checked ? record.id : "";
                                setSelectedRecordID(newID);
                              }}
                              className="form-checkbox accent-blue-500"
                            />
                            <span className="text-slate-gray-800 text-sm font-normal">
                              {capitalizeFirstLetter(record.firstname)}{" "}
                              {capitalizeFirstLetter(record.lastName)}
                            </span>
                          </label>
                          <span className="text-lg text-gray-400">{">"}</span>
                        </div>
                      );
                    })}
                  </div>
                </div>
              )}

              {recordType?.trim() &&
              hasCustomerResults &&
              filteredRecords.length > 0 ? (
                <button
                  className="w-full py-2 border-2 border-cornflower-blue-400 text-cornflower-blue-400 rounded-lg"
                  onClick={saveNetSuiteRecord}
                >
                  Sync
                </button>
              ) : recordType?.trim() &&
                hasCustomerResults &&
                filteredRecords.length === 0 ? (
                <button
                  className="w-full py-2 bg-blue-500 text-white rounded hover:bg-blue-600"
                  onClick={() => setShowAddRecordPanel(true)}
                >
                  Add
                </button>
              ) : null}
            </div>
          )}

          {searchLoading && <LoadingSpinner />}
          {searchResults.length > 0 && (
            <div className="mb-4 font-bold dark:text-white px-6 pt-4">
              Search Results
            </div>
          )}
          {searchResults.map((result) => (
            <CrmSearchResult
              searchResult={result}
              key={result.id}
              conversation={props.conversation}
              showModal={() => {
                setShowModal(!showModal);
                setModalRecordType(result.recordType);
              }}
            />
          ))}
          {selectedSearchType.length > 0 &&
            selectedSearchType.map((type, i) => (
              <div className="mb-4" key={i}>
                {type.value !== "Order" && (
                  <button
                    type="button"
                    className="h-7 flex items-center border rounded px-2 mr-1 mb-1 text-sm"
                    onClick={() => {
                      setShowModal(true);
                      setModalRecordType(type.value);
                    }}
                  >
                    <i className="fa fa-plus"></i>
                    <span className="ml-1">Add {type.value} to NetSuite</span>
                  </button>
                )}
              </div>
            ))}
          {showModal && (
            <NetSuiteModal
              contact={contact}
              onClose={() => setShowModal(false)}
              recordType={modalRecordType}
              selectedConfig={selectedConfig}
            />
          )}
        </div>
        <div className="p-6 mb-4">
          <NetsuiteFileUploader selectedConfigId={selectedConfig} />
        </div>
      </div>

      <div
        style={{ width: width + "px" }}
        className={`fixed top-0 right-0 h-full w-96  bg-white shadow-lg transition-transform duration-300 ${
          showAddRecordPanel ? "translate-x-0" : "translate-x-full"
        }`}
      >
        <NetsuiteCreateRecord
          onClose={() => setShowAddRecordPanel(false)}
          selectedRecordType={recordType}
          selectedConfig={selectedConfig}
          contact={contact}
        />
      </div>
    </div>
  );
}
