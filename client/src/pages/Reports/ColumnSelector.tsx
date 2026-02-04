import { Reorder } from "motion/react";
import {
  Checkbox,
  Column,
  Drag,
  IconPlusCircle,
  PlusSquare,
  TertiaryGrayButton
} from "@velaro/velaro-component-lib";
import React, { useEffect, useRef, useState } from "react";
import { ColumnSetting } from "./types";
interface Props {
  columnSettings: ColumnSetting[];
  onChange: (columnSettings: ColumnSetting[]) => void;
}

export default function ColumnSelector({ columnSettings, onChange }: Props) {
  const [active, setActive] = useState(false);
  const modalRef = useRef<HTMLDivElement>(null);

  function renderItem(setting: ColumnSetting) {
    function onClickItem() {
      if (setting.enabled) {
        const newSettings = columnSettings.map((x) => {
          if (x.column.accessor === setting.column.accessor) {
            return { ...x, enabled: false };
          } else {
            return x;
          }
        });
        onChange(newSettings);
      } else {
        const newSettings = columnSettings.map((x) => {
          if (x.column.accessor === setting.column.accessor) {
            return { ...x, enabled: true };
          } else {
            return x;
          }
        });
        onChange(newSettings);
      }
    }

    return (
      <Reorder.Item key={setting.column.label} value={setting}>
        <ColumnItem
          column={setting.column}
          selected={setting.enabled}
          onClick={onClickItem}
        />
      </Reorder.Item>
    );
  }

  const allSelected = columnSettings.every((x) => x.enabled);
  const someSelected = columnSettings.some((x) => x.enabled) && !allSelected;

  function onSelectAll(e: React.MouseEvent<HTMLDivElement, MouseEvent>) {
    e.stopPropagation();
    const newSettings = columnSettings.map((x) => {
      return { ...x, enabled: !allSelected };
    });
    onChange(newSettings);
  }

  useEffect(() => {
    function onClickOutside(e: MouseEvent) {
      if (modalRef.current && !modalRef.current.contains(e.target as Node)) {
        setActive(false);
      }
    }

    document.addEventListener("click", onClickOutside);
    return () => {
      document.removeEventListener("click", onClickOutside);
    };
  }, []);

  return (
    <div className="relative">
      <TertiaryGrayButton
        active={active}
        prefixIcon={<IconPlusCircle width="18" height="18" />}
        label="Add Column"
        onClick={(e) => {
          e.stopPropagation();
          setActive((x) => !x);
        }}
      />
      {active && (
        <div
          ref={modalRef}
          className="p-2 z-40 absolute top-14 -left-8 bg-white max-h-[400px] w-[200px] overflow-y-auto border rounded-md shadow-md flex flex-col"
        >
          <div className="flex items-center gap-2">
            {/* this has to be some other icon due to a weird 
            issue with invisible svg https://dev.to/bryce/a-gnarly-svg-visibility-bug-2j68 */}
            <PlusSquare className="invisible" />
            <Checkbox
              onClick={onSelectAll}
              checked={allSelected}
              indeterminate={someSelected}
              label="Select All"
            />
          </div>
          <div>
            <Reorder.Group
              layoutScroll
              style={{ overflowY: "scroll" }}
              axis="y"
              values={columnSettings}
              onReorder={onChange}
            >
              {columnSettings.map(renderItem)}
            </Reorder.Group>
          </div>
        </div>
      )}
    </div>
  );
}

interface ColumnItemProps {
  column: Column;
  selected: boolean;
  onClick: () => void;
}

function ColumnItem({ column, selected, onClick }: ColumnItemProps) {
  return (
    <div className="flex items-center gap-2">
      <Drag className="scale-75 cursor-move" />
      <Checkbox
        onClick={(e: React.MouseEvent<HTMLDivElement, MouseEvent>) => {
          e.stopPropagation();
          onClick();
        }}
        checked={selected}
        label={column.label}
      />
    </div>
  );
}
