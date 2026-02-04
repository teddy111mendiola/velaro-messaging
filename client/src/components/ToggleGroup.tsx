import React from "react";

export interface ItemDetails<T> {
  value: T;
  content: React.ReactNode;
}

interface Props<T> {
  items: ItemDetails<T>[];
  value?: T;
  onChange: (value: T) => void;
}

export default function ToggleGroup<T>({ items, value, onChange }: Props<T>) {
  function renderButton(item: ItemDetails<T>, index: number) {
    let className = "flex-1 py-2 px-4 text-center border";
    if (index === 0) {
      className += " rounded-l-lg"; //first button
    }

    if (index === items.length - 1) {
      className += " rounded-r-lg"; //last button
    }

    if (value === item.value) {
      className += " bg-slate-100"; //selected button
    }

    return (
      <button
        onClick={() => onChange(item.value)}
        key={index}
        type="button"
        className={className}
      >
        {item.content}
      </button>
    );
  }

  return <div className="flex">{items.map(renderButton)}</div>;
}
