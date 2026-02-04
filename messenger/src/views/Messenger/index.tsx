import React from "react";
import { MemoryRouter } from "react-router-dom";
import Routes from "./Routes";

export default function Messenger() {
  return (
    <MemoryRouter>
      <base target="_blank" />
      <Routes />
    </MemoryRouter>
  );
}
