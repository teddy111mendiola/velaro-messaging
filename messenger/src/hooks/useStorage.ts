import React from "react";
import StorageService from "@/services/StorageService";

export default function useStorage() {
  return React.useMemo(() => new StorageService(), []);
}
