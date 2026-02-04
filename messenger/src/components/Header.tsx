import useFrameVisibility from "@/hooks/useFrameVisibility";
import IconMinimize from "@/icons/IconMinimize";
import IconEllipses from "@velaro/velaro-shared/src/icons/IconEllipses";
import { buildQueryString, getContrastedColor } from "@/util";
import React from "react";
import useSounds from "@/hooks/useSounds";
import { messengerOrigin } from "@/providers/ParentMessengerProvider";
import useSiteId from "@/hooks/useSiteId";
import useDeploymentId from "@/hooks/useDeploymentId";
import {
  FileCheck02,
  LinkExternal02,
  LoadingSpinner,
  Send03
} from "@velaro/velaro-component-lib";
import useApi from "@/hooks/useApi";
import useChatWindow from "@/hooks/useChatWindow";
import IconVelaroLogo from "@/icons/IconVelaroLogo";
import IconTranslate from "@/icons/IconTranslate";
import { useDisplayLanguage } from "@/providers/DisplayLanguageProvider";
import LanguageSelector from "./LanguageSelector";

interface Props {
  children: React.ReactNode;
  logo?: string;
  conversationId?: number;
}

export default function Header(props: Props) {
  const chatWindow = useChatWindow();
  const [expanded, setExpanded] = React.useState(false);
  const [email, setEmail] = React.useState("");
  const [showEmailInput, setShowEmailInput] = React.useState(false);
  const [sendingTranscript, setSendingTranscript] = React.useState(false);
  const [showLanguageSelector, setShowLanguageSelector] = React.useState(false);
  const [showTranslateMenu, setShowTranslateMenu] = React.useState(false);
  const menuButtonRef = React.useRef<HTMLDivElement>(null);
  const { toggleSoundsEnabled, soundsEnabled } = useSounds();
  const {
    showBothLanguages,
    setShowBothLanguages,
    displayLanguage,
    setDisplayLanguage
  } = useDisplayLanguage();
  const { setFrameVisibility } = useFrameVisibility();
  const { siteId } = useSiteId();
  const { deploymentId } = useDeploymentId();
  const qs = buildQueryString({
    siteId: siteId,
    deploymentId: deploymentId,
    href: window.location.href
  });
  const url = `${messengerOrigin}/chat.html?${qs}`;
  const api = useApi();
  const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;
  const styleConfig = chatWindow.styleConfig;

  // Close menu when clicking outside
  React.useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      const target = event.target as HTMLElement;
      if (
        expanded &&
        !target.closest(".header-menu-container") &&
        menuButtonRef.current &&
        !menuButtonRef.current.contains(target)
      ) {
        setExpanded(false);
      }
    };

    if (expanded) {
      document.addEventListener("mousedown", handleClickOutside);
      return () =>
        document.removeEventListener("mousedown", handleClickOutside);
    }
  }, [expanded]);

  // Close translate menu when clicking outside
  React.useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      const target = event.target as HTMLElement;
      if (
        showTranslateMenu &&
        !target.closest(".translate-menu-container")
      ) {
        setShowTranslateMenu(false);
      }
    };

    if (showTranslateMenu) {
      document.addEventListener("mousedown", handleClickOutside);
      return () =>
        document.removeEventListener("mousedown", handleClickOutside);
    }
  }, [showTranslateMenu]);

  function validateEmail(email: string): boolean {
    const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return regex.test(email);
  }

  async function sendTranscript() {
    setSendingTranscript(true);
    if (!props.conversationId) return;

    if (!email || !validateEmail(email) || email.trim() === "") {
      alert("Please enter a valid email address.");
      setSendingTranscript(false);
      return;
    }

    const resp = await api.messaging.post(
      `MessengerTranscript/EmailTranscript`,
      { conversationId: props.conversationId, email, timezone }
    );

    alert(resp.ok ? "Transcript sent successfully." : "Failed to send transcript.");
    setSendingTranscript(false);
    setShowEmailInput(false);
    setEmail("");
  }

  return (
    <>
      <div
        className="landing-hero px-5 py-[15px] rounded-br-[32px] rounded-t-[32px]"
        style={{
          color: styleConfig.useContrastedColorHeader
            ? getContrastedColor(styleConfig.backgroundColor)
            : styleConfig.headerTextColor,
          background: styleConfig.backgroundColor
        }}
      >
        <div className="flex flex-row w-full items-start">
          {props.logo == "none" && (
            <div className="max-w-lg flex-1 overflow-hidden">
              {props.children}
            </div>
          )}

          {!props.logo && styleConfig.showLogo && (
            <IconVelaroLogo
              className="items-center mb-2 flex-shrink-0"
              color={
                styleConfig.useContrastedColorHeader
                  ? getContrastedColor(styleConfig.backgroundColor)
                  : styleConfig.headerTextColor
              }
            />
          )}

          {props.logo && props.logo != "none" && styleConfig.showLogo && (
            <img
              src={styleConfig.logoUrl}
              alt="logo"
              className="max-h-[42px] max-w-[200px] h-auto w-auto object-contain mb-2 flex-shrink-0"
            />
          )}

          <div className="ml-auto flex items-center gap-3 h-10 mt-2 flex-shrink-0">
            <div
              ref={menuButtonRef}
              className="hover:cursor-pointer"
              onClick={() => setExpanded(!expanded)}
            >
              <IconEllipses
                color={
                  styleConfig.useContrastedColorHeader
                    ? getContrastedColor(styleConfig.backgroundColor)
                    : styleConfig.headerTextColor
                }
              />
            </div>

            {expanded && (
              <div className="header-menu-container absolute shadow rounded-xl bg-white dark:bg-slate-800 text-slate-gray-700 dark:text-slate-200 right-12 top-16 z-50 p-4 max-w-sm">
                {props.conversationId && (
                  <div
                    className="flex py-2 items-center cursor-pointer hover:bg-slate-gray-100 dark:hover:bg-slate-700 rounded px-2"
                    onClick={() => setShowEmailInput(!showEmailInput)}
                  >
                    <div className="pr-2">
                      <FileCheck02 />
                    </div>
                    <div>Send transcript</div>
                  </div>
                )}

                {showEmailInput && (
                  <>
                    <div>Email</div>
                    <div className="flex items-center pb-2">
                      <input
                        type="text"
                        className="input w-64"
                        autoFocus
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                      />
                      {sendingTranscript ? (
                        <LoadingSpinner />
                      ) : (
                        <div
                          className="ml-2 hover:cursor-pointer hover:text-cornflower-blue-500"
                          onClick={sendTranscript}
                        >
                          <Send03 />
                        </div>
                      )}
                    </div>
                  </>
                )}

                <div
                  className="flex py-2 items-center cursor-pointer hover:bg-slate-gray-100 dark:hover:bg-slate-700 rounded px-2"
                  onClick={() =>
                    window.open(
                      url,
                      "_blank",
                      "width=400,height=800,noopener,noreferrer"
                    )
                  }
                >
                  <div className="pr-2">
                    <LinkExternal02 />
                  </div>
                  <div>Popup window</div>
                </div>

                <div className="flex py-2 items-center border-t border-slate-gray-200 dark:border-slate-600 pt-3 mt-2 px-2">
                  <label className="inline-flex relative items-center cursor-pointer">
                    <input
                      type="checkbox"
                      className="sr-only peer"
                      checked={soundsEnabled}
                      readOnly
                    />
                    <div
                      onClick={toggleSoundsEnabled}
                      className="flex w-[34px] h-[20px] bg-slate-gray-500 rounded-full peer peer-checked:after:translate-x-[14px] peer-checked:after:border-cornflower-blue-500 after:content-[''] peer-checked:bg-cornflower-blue-500 after:absolute after:top-.5 after:left-0 after:bg-white after:border-slate-gray-500 after:border after:rounded-full after:h-[20px] after:w-[20px] after:transition-all mr-[18px]"
                    />
                    <div>Sounds</div>
                  </label>
                </div>

                {/* Translation Section */}
                <div className="mt-2 translate-menu-container">
                  <div className="flex py-2 items-center rounded px-2">
                    <div
                      className="flex items-center cursor-pointer w-full"
                      onClick={() =>
                        setShowTranslateMenu((v) => !v)
                      }
                    >
                      <div className="pr-2">
                        <IconTranslate color="currentColor" />
                      </div>
                      <div className="flex-1">Translation</div>
                      <span className="text-xs ml-auto">
                        {showTranslateMenu ? "▼" : "▶"}
                      </span>
                    </div>
                  </div>

                  {showTranslateMenu && (
                    <div
                      className="mt-2 ml-8 space-y-3"
                      onClick={(e) => e.stopPropagation()}
                      onMouseDown={(e) => e.stopPropagation()}
                    >
                      <label className="flex items-center justify-between cursor-pointer py-1">
                        <div className="flex-1 pr-3">
                          <div className="font-medium text-sm">
                            Show Both Languages
                          </div>
                          <div className="text-xs text-slate-500 dark:text-slate-400">
                            Display original + translation
                          </div>
                        </div>
                        <input
                          type="checkbox"
                          checked={showBothLanguages}
                          onClick={(e) => e.stopPropagation()}
                          onChange={(e) =>
                            setShowBothLanguages(e.target.checked)
                          }
                          className="w-4 h-4 cursor-pointer"
                        />
                      </label>

                      <div>
                        <div
                          onClick={(e) => {
                            e.stopPropagation();
                            setShowLanguageSelector(!showLanguageSelector);
                          }}
                          className="flex items-center justify-between cursor-pointer py-1"
                        >
                          <span className="font-medium text-sm">
                            Language: {displayLanguage.toUpperCase()}
                          </span>
                          <span className="text-xs ml-2">
                            {showLanguageSelector ? "▼" : "▶"}
                          </span>
                        </div>

                        {showLanguageSelector && (
                          <div
                            className="mt-2"
                            onClick={(e) => e.stopPropagation()}
                          >
                            <LanguageSelector
                              selectedLanguage={displayLanguage}
                              onChange={(lang) => {
                                setDisplayLanguage(lang);
                                setShowLanguageSelector(false);
                              }}
                            />
                          </div>
                        )}
                      </div>
                    </div>
                  )}
                </div>
              </div>
            )}

            <div
              className="pl-1 hover:cursor-pointer"
              onClick={() => setFrameVisibility("minimized")}
            >
              <IconMinimize
                width={36}
                height={24}
                fill={
                  styleConfig.useContrastedColorHeader
                    ? getContrastedColor(styleConfig.backgroundColor)
                    : styleConfig.headerTextColor
                }
              />
            </div>
          </div>
        </div>

        {props.logo != "none" && (
          <div className="max-w-lg overflow-hidden">{props.children}</div>
        )}
      </div>
    </>
  );
}
