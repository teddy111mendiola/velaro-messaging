import { SkillListItemsContext } from "@/context/SkillListItemContext";
import React from "react";

export default function useSkillListItems() {
  return React.useContext(SkillListItemsContext);
}
