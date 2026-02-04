import React, { useState } from "react";
import { getContrastedColor } from "@/util";
import useApi from "@/hooks/useApi";
import PhoneInput from "react-phone-number-input";
import "react-phone-number-input/style.css";
import flags from "react-phone-number-input/flags";
import useChatWindow from "@/hooks/useChatWindow";

export default function StartSmsWidget() {
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  const api = useApi();
  const languageConfig = chatWindow.languageConfig;

  const [name, setName] = useState("");
  const [phone, setPhone] = useState("");
  const [message, setMessage] = useState("");
  const [sending, setSending] = useState(false);
  const [submitted, setSubmitted] = useState(false);
  const [error, setError] = useState("");

  const urlParams = new URLSearchParams(window.location.search);
  const deploymentId = urlParams.get("deploymentId") || "";

  async function submit() {
    setSending(true);

    try {
      const resp = await api.messaging.post(`Messenger/Sms/`, {
        name,
        phone,
        message,
        deploymentId
      });

      if (resp.ok) {
        setSubmitted(true);
      } else {
        if (resp.status === 400) {
          setError(await resp.text());
        }
      }
    } catch (e: any) {
      setError("There was an error starting the conversation.");
    } finally {
      setSending(false);
    }
  }

  if (submitted) {
    return (
      <div className="start-sms-widget border border-slate-gray-300 m-5 p-5 rounded">
        Thanks. We will message you as soon as possible.
      </div>
    );
  }

  return (
    <div className="start-sms-widget border border-slate-gray-300 m-5 p-6 bg-white text-slate-gray-500 rounded-xl">
      <div className="mb-4 text-sm">{languageConfig.smsFormHeader}</div>
      <form
        onSubmit={(e) => {
          e.preventDefault();
          submit();
        }}
      >
        <div className="mb-3">
          <input
            type="text"
            className="input block w-full"
            placeholder="Name"
            value={name}
            onChange={(e) => setName(e.currentTarget.value)}
            required
          />
        </div>
        <div className="mb-3">
          <PhoneInput
            placeholder="+1 (555) 000-0000"
            flags={flags}
            country={"us"}
            className="input block w-full phone-input focus-visible:outline-none focus-visible:border-cornflower-blue-600"
            value={phone}
            onChange={(phone) => setPhone(phone?.toString() || "")}
            defaultCountry={"US"}
          />
        </div>
        <div className="mb-3">
          <textarea
            placeholder="Enter message here..."
            className="input block w-full resize-none placeholder-slate-gray-400"
            value={message}
            onChange={(e) => setMessage(e.currentTarget.value)}
            required
          />
        </div>
        <div className="my-4 text-xs text-center">
          {languageConfig.smsFormFooter}
        </div>
        <div className="justify-center text-center">
          <button
            className="inline-block rounded-lg px-4 py-2 font-semibold"
            style={{
              color: styleConfig.useContrastedColorBody
                ? getContrastedColor(styleConfig.backgroundColor)
                : styleConfig.bodyTextColor,
              background: styleConfig.backgroundColor
            }}
            disabled={sending}
          >
            {sending ? "Sending..." : languageConfig.smsButton}
          </button>
        </div>
      </form>
    </div>
  );
}
