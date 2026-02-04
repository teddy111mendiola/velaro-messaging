import React, { useEffect, useMemo, useRef, useState } from "react";
import useApi from "@/hooks/useApi";
import useProfile from "@/hooks/useProfile";
import useRoleListItems from "@/hooks/useRolesListItems";
import useStatus from "@/hooks/useStatus";
import useTranslations from "@/hooks/useTranslations";
// import useTheme from "@/hooks/useTheme";

import IconArrowForward1 from "@/icons/IconArrowForward1";
import LogoutIcon from "@velaro/velaro-shared/src/svg/stroke-icons/log-out-01.svg?react";

import MenuLink from "./MenuLink";
import useVersion from "@/hooks/useVersion";
import {
  AgentStatusLabel,
  Avatar,
  Bell01,
  OutlineBadge,
  User01
} from "@velaro/velaro-component-lib";

interface Props {
  onClose(): void;
}

export default function DesktopProfileMenu({ onClose }: Props) {
  const { profile, setProfile } = useProfile();
  // const [profilePicture, setProfilePicture] = useState<Blob>();
  const [pictureUrl, setPictureUrl] = useState("");
  const profilePictureInput = useRef<HTMLInputElement>(null);
  const [showStatusPanel, setShowStatusPanel] = useState(false);

  const api = useApi();
  const { status, setStatus } = useStatus();
  const { getRoleNameById } = useRoleListItems();
  const translation = useTranslations();
  const { version } = useVersion();
  // const { theme, setTheme } = useTheme();

  const menuRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    setPictureUrl(profile.picture);
  }, [profile.picture]);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        onClose();
      }
    };

    document.body.addEventListener("click", handleClickOutside);

    return () => {
      document.body.removeEventListener("click", handleClickOutside);
    };
  }, [onClose]);

  async function handleSubmit(picture: File) {
    const formData = new FormData();
    formData.append("name", profile.displayName);
    formData.append("phone", profile.phone);
    if (picture) formData.append("picture", picture);

    const resp = await api.messaging.postFormData("Profile/Update", formData);
    const data = await resp.json();

    setProfile(data);

    if (profilePictureInput.current) {
      profilePictureInput.current.value = "";
    }
  }

  const renderRoleBadge = (role: string, index: number) => {
    let roleName = role;
    const parsedNumber = parseInt(role);
    if (!isNaN(parsedNumber)) {
      roleName = getRoleNameById(parsedNumber);
    }

    return <OutlineBadge key={index} label={roleName} size="sm" />;
  };

  const date = new Date();

  return (
    <div
      ref={menuRef}
      className="absolute bottom-0 left-16 z-20 text-slate-gray-600 shadow border rounded bg-white w-64 p-4"
    >
      <div className="flex items-center mb-4">
        <Avatar
          name={
            profile.firstName && profile.lastName
              ? `${profile.firstName} ${profile.lastName}`
              : profile.displayName
          }
          url={profile.picture}
          size={48}
        />
        <div className="pl-3 flex-grow min-w-0">
          <div className="font-semibold pl-1 break-words">
            {profile.firstName && profile.lastName
              ? `${profile.firstName} ${profile.lastName}`
              : profile.displayName}
          </div>
          <div className="flex flex-wrap items-center">
            {profile.roles?.map(renderRoleBadge)}
          </div>
        </div>
      </div>

      <div className="relative w-full mb-4">
        {showStatusPanel && (
          <div className="absolute w-40 p-2 bg-white rounded-lg shadow top-0 left-[calc(100%+10px)] text-sm">
            <AgentStatusLabel
              status="Available"
              onClick={() => {
                setStatus("Available");
                setShowStatusPanel(false);
              }}
              translate={translation.key}
            />
            <AgentStatusLabel
              status="Away"
              onClick={() => {
                setStatus("Away");
                setShowStatusPanel(false);
              }}
              translate={translation.key}
            />
            <AgentStatusLabel
              status="Offline"
              onClick={() => {
                setStatus("Offline");
                setShowStatusPanel(false);
              }}
              translate={translation.key}
            />
          </div>
        )}

        <div
          className="flex justify-between items-center py-2 cursor-pointer hover:bg-slate-gray-200 rounded-lg"
          onClick={() => setShowStatusPanel(!showStatusPanel)}
        >
          <AgentStatusLabel status={status} translate={translation.key} />
          <IconArrowForward1 className="w-5 h-5" />
        </div>
      </div>

      <hr className="border-gray-200" />

      <div className="whitespace-nowrap">
        <MenuLink
          to="/profile"
          onClose={onClose}
          icon={User01}
          label="profile_details"
          className="flex items-center text-sm rounded-lg h-12 hover:bg-slate-gray-200 pr-4 py-2 mt-4"
        />

        <MenuLink
          to="/profile?tab=notification"
          onClose={onClose}
          icon={Bell01}
          label="notification_settings"
          className="flex items-center text-sm rounded-lg h-12 hover:bg-slate-gray-200 pr-4 py-2 mt-4"
        />

        {/* Im turning off the dark mode toggle for now, it doesnt exist why confuse our users */}
        {/* <div className="flex items-center h-12 my-4">
          <MoonStar className="h-6 w-6" />
          <span className="ml-2 flex-1 text-sm">Dark Mode</span>
          <ToggleSwitch onClick={() => {}} label="" disabled={false} />
        </div> */}

        <hr className="border-gray-200" />
        <MenuLink
          to="/logout"
          onClose={onClose}
          icon={LogoutIcon}
          label="log_out"
          className="flex items-center text-sm rounded-lg h-12 hover:bg-slate-gray-200 pr-4 py-2 mt-4"
        />
      </div>
      <hr className="border-gray-200 mb-4" />
      <div className="flex items-center">
        &#0169; {date.getFullYear()} Velaro v{version}
      </div>
    </div>
  );
}
