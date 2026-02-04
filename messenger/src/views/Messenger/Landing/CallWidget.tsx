import React, { useState } from "react";
import PhoneInput, { Value } from "react-phone-number-input";
import "react-phone-number-input/style.css";
import flags from "react-phone-number-input/flags";
import { useNavigate } from "react-router-dom";
import useCallNumber from "@/hooks/useCallNumber";
import { getContrastedColor } from "@/util";
import useChatWindow from "@/hooks/useChatWindow";

export default function CallWidget() {
  const navigate = useNavigate();
  const { phoneNumber, setPhoneNumber } = useCallNumber();
  //this is needed in case the user enters a phone number in the call widget, but starts a normal conversation.
  const [placeholderPhoneNumber, setPlaceholderPhoneNumber] = useState("");
  const [error, setError] = useState("");
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  const languageConfig = chatWindow.languageConfig;

  const handleClick = () => {
    console.log(placeholderPhoneNumber);
    if (!validatePhoneNumber(placeholderPhoneNumber)) {
      setError("Invalid phone number");
      return;
    }
    setError("");
    setPhoneNumber(placeholderPhoneNumber);
    navigate("/conversation/start");
  };

  const validatePhoneNumber = (phoneNumber: string) => {
    // allows for country code and 10-15 digits
    const phoneRegex = /^\+?[0-9]{10,15}$/;
    return phoneRegex.test(phoneNumber);
  };

  return (
    <div>
      <div className="border border-slate-gray-300 m-5 px-4 py-3 rounded-xl bg-white">
        <div className="flex flex-col">
          <div className="font-semibold text-sm">
            {languageConfig.clickToCallTitle}
          </div>
          <div className="text-sm text-slate-500 mb-2">
            {languageConfig.clickToCallMessage}
          </div>
          <PhoneInput
            placeholder="Enter a phone number"
            flags={flags}
            country={"us"}
            className="input mt-2 mb-6 block w-full phone-input focus-visible:outline-none focus-visible:border-cornflower-blue-600 hover:outline-none"
            value={placeholderPhoneNumber}
            onChange={(phone) =>
              setPlaceholderPhoneNumber(phone?.toString() || "")
            }
            defaultCountry={"US"}
          />
          <div
            className="inline-block rounded-[8px] px-6 py-[9px] no-underline"
            style={{
              color: getContrastedColor(styleConfig.backgroundColor),
              background: styleConfig.backgroundColor
            }}
            onClick={handleClick}
          >
            <div
              className="font-rubik text-xs font-semibold text-center"
              style={{
                color: styleConfig.useContrastedColorBody
                  ? getContrastedColor(styleConfig.backgroundColor)
                  : styleConfig.bodyTextColor
              }}
            >
              {languageConfig.clickToCallButton}
            </div>
          </div>
          {error && <div className="text-red-500 mt-2">{error}</div>}
        </div>
      </div>
    </div>
  );
}
