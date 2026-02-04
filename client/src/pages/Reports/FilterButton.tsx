import React, { useState } from "react";
import { FilterSetting } from "./types";
import {
  Column,
  FilterLines,
  Modal,
  ModalBody,
  ModalFooter,
  ModalHeader,
  Plus,
  PrimaryBlueButton,
  SecondaryGrayButton,
  Select,
  TertiaryBlueButton,
  TertiaryGrayButton,
  X
} from "@velaro/velaro-component-lib";

interface Props {
  columns: Column[];
  filterSettings: FilterSetting[];
  onChangeFilterSettings: (filterSettings: FilterSetting[]) => void;
}
export default function FilterButton({
  columns,
  filterSettings,
  onChangeFilterSettings
}: Props) {
  const [showing, setShowing] = useState(false);
  const [filters, setFilters] = useState<FilterSetting[]>([]);

  function renderFilterRow(item: FilterSetting, i: number) {
    return (
      <div
        key={i}
        className="flex gap-2 items-center mb-2 bg-slate-gray-100 p-4 rounded-lg"
      >
        <Select
          options={columns.map((column) => ({
            label: column.label,
            value: column.accessor
          }))}
          value={item.column}
          onChange={(value) => {
            const newFilters = [...filters];
            newFilters[i] = { ...newFilters[i], column: value };
            setFilters(newFilters);
          }}
        />
        <Select
          options={[
            { label: "Contains", value: "contains" },
            { label: "Does Not Contain", value: "not_contains" }
          ]}
          value={item.operator}
          onChange={(value) => {
            const newFilters = [...filters];
            newFilters[i] = { ...newFilters[i], operator: value };
            setFilters(newFilters);
          }}
        />
        <input
          type="text"
          value={item.value}
          onChange={(e) => {
            const newFilters = [...filters];
            newFilters[i] = { ...newFilters[i], value: e.target.value };
            setFilters(newFilters);
          }}
          className="border rounded px-2 py-1 h-10"
          placeholder="Enter value"
        />
        <div>
          <X
            className="text-slate-gray-400 cursor-pointer"
            width={24}
            height={24}
            onClick={() => {
              const newFilters = [...filters];
              newFilters.splice(i, 1);
              setFilters(newFilters);
            }}
          />
        </div>
      </div>
    );
  }

  return (
    <>
      <TertiaryGrayButton
        prefixIcon={<FilterLines width="18" height="18" />}
        label="Filter"
        onClick={() =>
          setShowing(() => {
            setFilters(filterSettings);
            return true;
          })
        }
      />
      <Modal show={showing} maxWidth="max-w-4xl">
        <ModalHeader title={"Filter By"} onClose={() => setShowing(false)} />
        <ModalBody>
          <>
            {filters.map(renderFilterRow)}
            <TertiaryBlueButton
              label="Add Filter"
              prefixIcon={<Plus />}
              onClick={() => {
                setFilters((x) => [
                  ...x,
                  {
                    column: "",
                    operator: "",
                    value: ""
                  }
                ]);
              }}
            />
          </>
        </ModalBody>
        <ModalFooter>
          <div className="flex gap-2 justify-end">
            <SecondaryGrayButton
              label="Cancel"
              onClick={() => {
                setShowing(false);
              }}
            />
            <PrimaryBlueButton
              label="Apply"
              onClick={() => {
                setShowing(false);
                onChangeFilterSettings(filters);
              }}
            />
          </div>
        </ModalFooter>
      </Modal>
    </>
  );
}
