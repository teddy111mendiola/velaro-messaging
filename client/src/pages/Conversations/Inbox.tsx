import React, { useEffect, useMemo, useRef, useState } from "react";
import InboxTabContent from "./InboxTabContent";
import useScreenWidth from "@/hooks/useScreenWidth";
import ConversationFilter from "./ConversationFilter";
import useInbox from "@/hooks/useInbox";
import useTranslations from "@/hooks/useTranslations";
import { useResizeFrame } from "@/hooks/useResizeFrame";
import useApi from "@/hooks/useApi";
import { useNavigate } from "react-router-dom";
import IconSearch from "@/icons/IconSearch";
import useIsMobile from "@/hooks/useIsMobile";
import useNotification from "@/hooks/useNotification";
import {
  DefaultTabs,
  SearchBar,
  TertiaryBlueButton
} from "@velaro/velaro-component-lib";
import ConversationSortGroup from "./ConversationSortGroup";

export default function Inbox() {
  const { state, settings, setSettings, searchQuery, setSearchQuery } =
    useInbox();
  const screenWidth = useScreenWidth();
  const translation = useTranslations();
  const api = useApi();
  const navigate = useNavigate();
  const { width, onMouseDown } = useResizeFrame("right", 300);
  const isMobile = useIsMobile();
  const notification = useNotification();
  const scrollRef = useRef(null);
  const [showLoadMore, setShowLoadMore] = useState(false);
  const [showFilterPanel, setShowFilterPanel] = useState(false);
  const [showSortGroupPanel, setShowSortGroupPanel] = useState(false);

  async function resolveAllConversations() {
    await api.messaging.post(`Conversations/ResolveAll`);
    navigate("/conversations");
  }

  const myStyles = {
    width: isMobile ? "100%" : width + "px",
    maxWidth: isMobile ? undefined : "500px"
  };

  //if the tab changes set showloadmore to false
  useEffect(() => {
    setShowLoadMore(false);
  }, [settings.selectedTab]);

  const allConvosLoaded = useMemo(() => {
    const tab = state.tabs[settings.selectedTab];
    //this is bad and needs fixed if page size changes from 50 ever, I'll see you in the nook - Trout
    if (tab.count < tab.page * 50) {
      return true;
    }
    return false;
  }, [state, settings]);

  const handleScroll = () => {
    if (scrollRef.current) {
      const { scrollTop, scrollHeight, clientHeight } = scrollRef.current;
      // Check if scrolled to bottom
      if (scrollTop + clientHeight >= scrollHeight - 5 && !allConvosLoaded) {
        setShowLoadMore(true);
      }
    }
  };

  function onSearch(search: string) {
    setSearchQuery(search);
  }

  function onClickMineTab() {
    const newFilters = { ...settings.filters };
    newFilters.assignment = [];
    setSettings({
      ...settings,
      selectedTab: "mine",
      filters: newFilters
    });
  }

  return (
    <>
      <div style={myStyles} className={`h-full bg-white flex flex-col`}>
        <>
          <div className="h-20 flex items-center p-5 justify-between border-b">
            <div className="text-slate-gray-800 dark:text-white text-lg font-medium">
              {translation.key("inbox")}
            </div>
            {import.meta.env.DEV && (
              <span className="w-full">
                <TertiaryBlueButton
                  label="Resolve All"
                  onClick={resolveAllConversations}
                />
              </span>
            )}
            <SearchBar
              onSearch={onSearch}
              placeholderText="Search"
              searchText={searchQuery}
            />
          </div>
          <div className="pt-4 px-5 w-full flex items-center justify-between">
            <ConversationFilter
              showFilterPanel={showFilterPanel}
              setShowFilterPanel={setShowFilterPanel}
              setShowSortGroupPanel={setShowSortGroupPanel}
            />
            <ConversationSortGroup
              showGroupPanel={showSortGroupPanel}
              setShowGroupPanel={setShowSortGroupPanel}
              setShowFilterPanel={setShowFilterPanel}
            />
          </div>
          <div className="flex items-center justify-center">
            <DefaultTabs
              label={translation.key("mine")}
              active={settings.selectedTab === "mine"}
              onClick={() => onClickMineTab()}
            />
            <DefaultTabs
              label={translation.key("all")}
              active={settings.selectedTab === "all"}
              onClick={() => {
                setSettings({
                  ...settings,
                  selectedTab: "all"
                });
              }}
            />
          </div>
        </>
        <div
          className="overflow-y-auto h-full"
          ref={scrollRef}
          onScroll={handleScroll}
        >
          <InboxTabContent
            showLoadMore={showLoadMore}
            setShowLoadMore={setShowLoadMore}
          />
        </div>
      </div>
      <div
        onMouseDown={onMouseDown}
        className="h-full w-[1px] border-r cursor-col-resize"
      ></div>
    </>
  );
}
