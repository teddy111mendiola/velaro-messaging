import React from "react";

interface Props {
  phoneNumber: string;
  setPhoneNumber: (phoneNumber: string) => void;
}

const CallNumberContext = React.createContext<Props>({
  phoneNumber: "",
  setPhoneNumber: () => {}
});

export default CallNumberContext;
