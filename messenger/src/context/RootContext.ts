import React, { Dispatch, SetStateAction } from "react";

interface Props {
  siteId: string;
  contactId: number | undefined;
  deploymentId: string;
  href: string;
  setContactId: Dispatch<SetStateAction<number | undefined>>;
}

export const RootContext = React.createContext<Props>({
  siteId: "",
  contactId: undefined,
  deploymentId: "",
  href: "",
  setContactId: () => {}
});
