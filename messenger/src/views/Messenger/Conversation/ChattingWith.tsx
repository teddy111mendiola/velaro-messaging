import React from "react";
import { Profile } from "@/types";
import { Avatar } from "@velaro/velaro-component-lib/";

interface Props {
  profile: Profile | undefined;
}

export default function ChattingWith({ profile }: Props) {
  if (!profile) {
    return null;
  }

  return (
    <div className="flex flex-row place-self-center justify-center align-middle items-center">
      <Avatar url={profile.picture} name={profile.name} size="42px" />
      <div className="flex flex-col align-middle">
        <div className="align-middle pl-2 font-rubik">{profile.name}</div>
        {/* <div className="pl-2 text-sm">Online</div> */}
      </div>
    </div>
  );
}
