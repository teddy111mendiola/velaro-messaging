import React from "react";
import RecentConversationsWidget from "./RecentConversationsWidget";
import StartWebConversationWidget from "./StartWebConversationWidget";
import useConversations from "@/hooks/useConversations";
import ChannelsWidget from "./ChannelsWidget";
import LoadingSpinner from "@velaro/velaro-shared/src/components/LoadingSpinner";
import CalendlyWidget from "./CalendlyWidget";
import CallWidget from "./CallWidget";
import useSubscriptions from "@/hooks/useSubscriptions";
import useChatWindow from "@/hooks/useChatWindow";

export default function Widgets() {
  const {
    loadingConversations,
    joinedConversations,
    recentConversations,
    channels
  } = useConversations();
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;
  const styleConfig = chatWindow.styleConfig;
  const { subscription, loading } = useSubscriptions();

  if (loadingConversations || loading) {
    return (
      <div className="h-full flex justify-center items-center">
        <LoadingSpinner />
      </div>
    );
  }

  const anyRecent = recentConversations.length > 0;
  const anyJoined = joinedConversations.length > 0;

  const widgets = [
    {
      component: <StartWebConversationWidget />,
      show: !anyRecent
    },
    // {
    //   component: <ContinueConversationWidget />, //this widget seems pointless right now.
    //   show: anyJoined
    // },
    {
      component: <RecentConversationsWidget />,
      show: anyRecent
    },
    {
      component: <CallWidget />,
      show: subscription?.enableClickToCall && styleConfig?.enableClickToCall
    },
    {
      component: <CalendlyWidget />,
      show: languageConfig.calendlyEnabled
    },
    {
      component: (
        <div className="absolute bottom-0 w-full">
          <ChannelsWidget />
        </div>
      ),
      show: channels.length > 0
    }
  ];

  return (
    <div className="landing-widgets max-w-lg m-auto animated fade-in relative h-full overflow-auto overflow-x-hidden">
      {widgets.map(
        (widget, index) =>
          widget.show && (
            <React.Fragment key={index}>{widget.component}</React.Fragment>
          )
      )}
    </div>
  );
}
