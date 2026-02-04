import React from "react";
import EmbeddedMessenger from "./views/Embedded/EmbeddedMessenger";
import FullScreenMessenger from "./FullScreenMessenger";
import PreviewMessenger from "./PreviewMessenger";
import ActivityProvider from "./providers/ActivityProvider";
import { ConnectionProvider } from "./providers/ConnectionProvider";
import ConversationsProvider from "./providers/ConversationsProvider";
import TeamProvider from "./providers/TeamProvider";
import ContactProvider from "./providers/ContactProvider";
import { SoundsProvider } from "./providers/SoundsProvider";
import { RootProvider } from "./providers/RootProvider";
import { MessengerMode } from "./types";
import CallNumberProvider from "./providers/CallNumberProvider";
import { SubscriptionsProvider } from "./providers/SubscriptionsProvider";
import { SiteSettingsProvider } from "./providers/SiteSettingsProvider";
import ChatWindowProvider from "./providers/ChatWindowProvider";
import { CobrowseProvider } from "./hooks/useCobrowse";
import { DisplayLanguageProvider } from "./providers/DisplayLanguageProvider";

interface Props {
  mode: MessengerMode;
}

export default function Messenger({ mode }: Props) {
  if (mode === "preview") {
    return (
      <div className="h-[730px] w-[410px] flex flex-col p-5 overflow-hidden justify-end">
        <div className="flex-1 overflow-hidden rounded-[32px] shadow-xl animated fade-in bg-white mb-5">
          <PreviewMessenger />
        </div>
      </div>
    );
  }

  //order matters. ContactProvider must be just under RootProvider
  //if your api call uses Messenger cors
  return (
    <RootProvider>
      <ContactProvider>
        <DisplayLanguageProvider>
          <ChatWindowProvider>
            <ActivityProvider>
            <ConnectionProvider>
              <CobrowseProvider>
                <CallNumberProvider>
                  <ConversationsProvider>
                    <TeamProvider>
                      <SoundsProvider>
                        <SiteSettingsProvider>
                          <SubscriptionsProvider>
                            {mode === "embedded" && <EmbeddedMessenger />}
                            {mode === "fullscreen" && <FullScreenMessenger />}
                          </SubscriptionsProvider>
                        </SiteSettingsProvider>
                      </SoundsProvider>
                    </TeamProvider>
                  </ConversationsProvider>
                </CallNumberProvider>
              </CobrowseProvider>
            </ConnectionProvider>
          </ActivityProvider>
        </ChatWindowProvider>
      </DisplayLanguageProvider>
      </ContactProvider>
    </RootProvider>
  );
}
