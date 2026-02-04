import CallNumberContext from "@/context/CallNumberContext";
import React, { useState } from "react";

export default function CallNumberProvider({
  children
}: {
  children: React.ReactNode;
}) {
  const [phoneNumber, setPhoneNumber] = useState("");
  return (
    <CallNumberContext.Provider value={{ phoneNumber, setPhoneNumber }}>
      {children}
    </CallNumberContext.Provider>
  );
}
