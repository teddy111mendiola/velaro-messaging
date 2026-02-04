import React from "react";
import { ConversationBase } from "@/types";
import RightAsideInfoItem from "./RightAsideInfoItem";

interface Props {
  conversation: ConversationBase;
}

export default function LocationSection({ conversation }: Props) {
  // Don't render if no geolocation data
  if (!conversation.geoCountryCode) {
    return null;
  }

  return (
    <div className="mb-4">
      <div className="flex flex-col p-4 bg-slate-100 rounded-lg justify-start items-start gap-4">
        <RightAsideInfoItem
          label="Country"
          value={
            new Intl.DisplayNames(["en"], { type: "region" }).of(
              conversation.geoCountryCode || ""
            ) ||
            conversation.geoCountryCode ||
            ""
          }
        />
        <RightAsideInfoItem
          label="City"
          value={conversation.cityName || "N/A"}
        />
        {conversation.ipAddress && (
          <RightAsideInfoItem label="IP Address" value={conversation.ipAddress} />
        )}
        {conversation.latitude !== undefined &&
          conversation.latitude !== null &&
          conversation.longitude !== undefined &&
          conversation.longitude !== null && (
            <RightAsideInfoItem
              label="Coordinates"
              value={`${conversation.latitude}, ${conversation.longitude}`}
            />
          )}
      </div>
    </div>
  );
}
