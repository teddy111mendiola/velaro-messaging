import { NavLink } from "react-router-dom";
import React from "react";
import useUnreadMessages from "@/hooks/useUnreadMessages";
import useSounds from "@/hooks/useSounds";
import { set } from "lodash";
import useProfile from "@/hooks/useProfile";

const navLinkClassName =
  "transition duration-200 delay-100 hover:bg-cornflower-blue-400 hover:delay-100";
const navLinkActiveClassName = "bg-cornflower-blue-700";

export function LeftNavLink(props: {
  to: string;
  label?: string;
  icon?: React.ReactNode;
  selected?: boolean;
  enabled?: boolean;
  count?: number;
  alerts?: boolean;
}) {
  const classes = props.selected ? navLinkActiveClassName : navLinkClassName;
  const { totalCount } = useUnreadMessages();
  const { playSound } = useSounds();
  const { profile } = useProfile();
  const unreadMessagesInterval = React.useRef<
    NodeJS.Timeout | number | undefined
  >();
  const [ping, setPing] = React.useState("");

  React.useEffect(() => {
    const countCheck = () => {
      if (
        totalCount > 0 &&
        profile.repeatAlertsEnabled &&
        props.alerts == true
      ) {
        playSound("newConversation");
        triggerPing();
      } else {
        clearInterval(unreadMessagesInterval.current);
      }
    };
    function triggerPing() {
      setPing("animate-ping");
      setTimeout(() => {
        setPing("");
      }, 1000);
    }
    unreadMessagesInterval.current = setInterval(countCheck, 5000);
    return () => {
      if (unreadMessagesInterval.current) {
        clearInterval(unreadMessagesInterval.current);
      }
    };
  }, [playSound, profile.repeatAlertsEnabled, props.alerts, totalCount]);

  if (!props.enabled) return null;

  return (
    <NavLink to={props.to}>
      <div
        className={`flex flex-col items-center justify-center relative rounded-lg py-[8.5px] px-[5px] w-[72px] h-[72px] ${classes}`}
      >
        <div className="z-99 mt-2 flex-col items-center justify-center gap-1 mb-1 flex text-white">
          {props.icon}
        </div>
        {props.count != null && props.count > 0 && (
          <>
            <div
              className={
                `absolute top-[8px] text-center flex items-center justify-center ${
                  props.count < 100 ? "right-[20px] h-4 w-4" : "right-[4px]"
                } bg-red-500 text-white rounded-full px-1 text-xs ` + ping
              }
            ></div>
            <div
              className={`absolute top-[8px] text-center flex items-center justify-center ${
                props.count < 100 ? "right-[20px] h-4 w-4" : "right-[4px]"
              } bg-red-500 text-white rounded-full px-1 text-xs`}
            >
              {props.count > 99 ? "99+" : props.count}
            </div>
          </>
        )}
        <div style={{ fontSize: 12 }} className="mb-2 text-center">
          {props.label}
        </div>
      </div>
    </NavLink>
  );
}

export function LeftNavButton(props: {
  children: React.ReactNode;
  icon: React.ReactNode;
}) {
  const classes = navLinkClassName;
  return (
    <div className="cursor-pointer flex flex-col items-center justify-center py-[8.5px] px-[5px]">
      <div
        className={`z-99 mt-2 flex-col items-center justify-center gap-1 mb-1 flex text-white`}
      >
        {props.icon}
      </div>
      <div style={{ fontSize: 12 }} className="mb-2">
        {props.children}
      </div>
    </div>
  );
}
