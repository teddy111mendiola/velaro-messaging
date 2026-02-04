import ChannelLink from "@/components/ChannelLink";
import useConversations from "@/hooks/useConversations";
import IconFacebookMessenger from "@/icons/IconFacebookMessenger";
import IconSMS from "@/icons/IconSMS";
import IconWhatsApp from "@/icons/IconWhatsApp";
import React from "react";
import { useLocation } from "react-router-dom";

export default function ChannelsWidget() {
  const { channels } = useConversations();
  const location = useLocation();

  if (channels.length === 0) {
    return null;
  }

  return (
    <div>
      <div className="channels-widget border border-slate-gray-300 m-6 px-5 py-4 flex rounded-xl bg-white relative h-full">
        <div className="flex flex-col h-full">
          <div className="text-sm">{"More channels"}</div>
        </div>
        <div className="absolute right-6 bottom-0 flex h-full">
          {channels.includes("WhatsApp") && (
            <ChannelLink
              active={location.pathname.includes("whatsapp")}
              link="/whatsapp"
              icon={<IconWhatsApp className="h-[42px] w-[42px]" />}
              name="WhatsApp"
            />
          )}
          {channels.includes("Facebook") && (
            <ChannelLink
              active={location.pathname.includes("facebook")}
              link="/facebook"
              icon={<IconFacebookMessenger className="h-[42px] w-[42px]" />}
              name="Messenger"
            />
          )}
          {channels.includes("SMS") && (
            <ChannelLink
              active={location.pathname.includes("sms")}
              link="/sms"
              icon={<IconSMS className="h-[42px] w-[42px]" />}
              name="SMS"
            />
          )}
        </div>
      </div>
    </div>
  );
}
