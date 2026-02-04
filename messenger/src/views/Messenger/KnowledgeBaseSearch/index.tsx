import DefaultHeaderContent from "@/components/DefaultHeaderContent";
import Header from "@/components/Header";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import React from "react";
import { useParams } from "react-router";

export default function KnowledgeBaseSearch() {
  const { text } = useParams<{ text: string }>();

  return (
    <div className="conversation-start h-screen w-full flex flex-col">
      <div className="flex-none">
        <Header>
          <div className="flex">
            <HeaderLandingLink />

            <div>
              <DefaultHeaderContent />
              <div>kb search results</div>
            </div>
          </div>
        </Header>
      </div>
      <div className="flex-1 animated fade-in">{text}</div>
    </div>
  );
}
