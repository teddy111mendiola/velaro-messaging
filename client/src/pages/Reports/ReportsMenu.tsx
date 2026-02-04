import { ChevronDown, ChevronRight } from "@velaro/velaro-component-lib";
import React, { useState } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { MenuItemDetails, SubMenuItemDetails } from "./types";
import reportMenuItems from "./reportMenuItems";

export default function ReportsMenu() {
  return (
    <div className="h-full min-w-[250px] bg-white text-slate-800 border-r">
      <div className="text-lg pt-5 pb-10 px-4">Reports</div>
      <div className="flex flex-col gap-6 text-sm px-2">
        {reportMenuItems.map((item, index) => (
          <MenuItem key={index} item={item} />
        ))}
      </div>
    </div>
  );
}

function MenuItem({ item }: { item: MenuItemDetails }) {
  const location = useLocation();
  const active = location.pathname.includes(`/reports/${item.route}`);
  const activeCss = active ? "bg-sky-50 text-blue-600" : "text-slate-800";
  const [expanded, setExpanded] = useState(active);
  const hasChildren = item.children && item.children.length > 0;
  const navigate = useNavigate();
  3;

  function onClick() {
    if (!hasChildren) {
      navigate(item.route);
    } else {
      setExpanded(!expanded);
    }
  }

  return (
    <div className="flex flex-col gap-2">
      <span
        onClick={onClick}
        className={`text-sm flex justify-between items-center cursor-pointer hover:bg-sky-50 hover:text-blue-600 px-2 py-1 rounded-lg ${activeCss}`}
      >
        {item.label}
        {hasChildren && (
          <span className="flex items-center">
            {expanded ? (
              <ChevronDown className="text-slate-400" />
            ) : (
              <ChevronRight className="text-slate-400" />
            )}
          </span>
        )}
      </span>
      {expanded && (
        <div className="flex flex-col gap-2 ml-4 border-l p-1">
          {item.children.map((subItem, index) => (
            <SubMenuItem
              key={index}
              parentRoute={item.route}
              subItem={subItem}
            />
          ))}
        </div>
      )}
    </div>
  );
}

function SubMenuItem({
  parentRoute,
  subItem
}: {
  parentRoute: string;
  subItem: SubMenuItemDetails;
}) {
  const navigate = useNavigate();
  const location = useLocation();
  const fullRoute = `/reports/${parentRoute}/${subItem.route}`;
  const active = location.pathname === fullRoute;
  const activeCss = active ? "bg-sky-50 text-blue-600" : "text-slate-800";
  return (
    <span
      onClick={() => navigate(`/reports/${parentRoute}/${subItem.route}`)}
      className={`text-sm flex justify-between items-center cursor-pointer hover:bg-sky-50 hover:text-blue-600 px-2 py-1 rounded-lg ${activeCss}`}
    >
      {subItem.label}
    </span>
  );
}
