import useStatus from "@/hooks/useStatus";
import React, { useEffect } from "react";

function AvailableOption() {
  return (
    <div className="flex items-center">
      <div className="h-3 w-3 rounded-full bg-success-green-500 flex-none"></div>
      <div className="text-sm mx-3">Available</div>
    </div>
  );
}

function UnavailableOption() {
  return (
    <div className="flex items-center">
      <div className="h-3 w-3 rounded-full bg-crimson-red-500 flex-none"></div>
      <div className="text-sm mx-3">Unavailable</div>
    </div>
  );
}

export default function AvailabilityControl() {
  const { status, setStatus } = useStatus();

  const [showDropdown, setShowDropdown] = React.useState(false);

  let selectedOption = <AvailableOption />;

  if (status !== "Available") {
    selectedOption = <UnavailableOption />;
  }

  useEffect(() => {
    function handleClick() {
      setShowDropdown(false);
    }

    window.addEventListener("click", handleClick);

    return () => {
      window.removeEventListener("click", handleClick);
    };
  }, []);

  return (
    <div className="relative w-40">
      <button
        className="w-full border dark:border-stone-200 dark:bg-stone-600 dark:text-white rounded h-10 flex items-center px-3 cursor-pointer"
        onClick={(e) => {
          e.stopPropagation();
          setShowDropdown((s) => !s);
        }}
      >
        <div className="flex-1">{selectedOption}</div>
        <div className="flex-none">
          <i className="fa fa-angle-down"></i>
        </div>
      </button>
      {showDropdown && (
        <div className="absolute w-full">
          <div
            className="absolute flex flex-col bg-white dark:bg-stone-600 dark:text-white w-full border dark:border-stone-200 rounded py-1"
            style={{ top: -1 }}
          >
            <button
              className="py-1 px-3 hover:bg-stone-100 dark:hover:bg-stone-300"
              onClick={() => setStatus("Available")}
            >
              <AvailableOption />
            </button>
            <button
              className="py-1 px-3 hover:bg-stone-100 dark:hover:bg-stone-300"
              onClick={() => setStatus("Away")}
            >
              <UnavailableOption />
            </button>
          </div>
        </div>
      )}
    </div>
  );
}
