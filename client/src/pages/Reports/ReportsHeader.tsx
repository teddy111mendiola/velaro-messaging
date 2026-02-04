import { ChevronRight, Sidebar } from "@velaro/velaro-component-lib";
import React from "react";
import { useLocation } from "react-router-dom";
import reportMenuItems from "./reportMenuItems";

interface Props {
  toggleSidebar: () => void;
}

export default function ReportsHeader({ toggleSidebar }: Props) {
  const location = useLocation();
  const routes = location.pathname.split("/").slice(2);
  const parentRoute = routes[0];
  const parentMenuItem = reportMenuItems.find(
    (item) => item.route === parentRoute
  );

  if (!parentMenuItem) {
    throw new Error(`Menu item not found for route: ${parentRoute}`);
  }

  const subRoute = routes[1];
  const subMenuItem = parentMenuItem.children?.find(
    (item) => item.route === subRoute
  );

  return (
    <div className="w-full flex items-center bg-white border-b border-slate-200 px-4 py-3 text-slate-gray-800 text-lg justify-between">
      <div className="flex items-center gap-2">
        <Sidebar
          onClick={toggleSidebar}
          className="text-slate-gray-400 cursor-pointer"
        />
        <div className="px-2 flex items-center">
          {parentMenuItem.label}
          {subMenuItem && (
            <>
              <ChevronRight className="text-slate-gray-400" />
              {subMenuItem.label}
            </>
          )}
        </div>
      </div>
      <div>
        <div className="flex flex-col items-end text-sm">
          <span className="text-slate-gray-500 ">Updated 5 minutes ago</span>
          <span className="flex items-center gap-1">
            <span className="text-black">
              Time Zone - (UTC-5:00) Eastern Time (US & Canada)
            </span>
            <span className="text-cornflower-blue-500">Change</span>
          </span>
        </div>
      </div>
    </div>
  );
}
