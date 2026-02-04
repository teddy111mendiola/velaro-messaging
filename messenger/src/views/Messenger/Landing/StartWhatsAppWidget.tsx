import React, { useState } from "react";
import { getContrastedColor } from "@/util";
import useApi from "@/hooks/useApi";
import useSiteId from "@/hooks/useSiteId";
import PhoneInput from "react-phone-number-input";
import "react-phone-number-input/style.css";
import flags from "react-phone-number-input/flags";
import useChatWindow from "@/hooks/useChatWindow";

export default function StartWhatsAppWidget() {
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  const api = useApi();
  const { siteId } = useSiteId();
  const languageConfig = chatWindow.languageConfig;

  const [name, setName] = useState("");
  const [phone, setPhone] = useState("");
  const [message, setMessage] = useState("");
  const [sending, setSending] = useState(false);
  const [submitted, setSubmitted] = useState(false);

  async function submit() {
    setSending(true);

    const resp = await api.messaging.post(
      `WhatsApp/StartConversation/${siteId}`,
      {
        name,
        phone,
        message
      }
    );

    setSending(false);

    if (resp.ok) {
      setSubmitted(true);
    } else {
      if (resp.status === 400) {
        alert("validation error");
      } else {
        alert("unexpected error.");
      }
    }
  }

  if (submitted) {
    return (
      <div className="start-sms-widget border border-slate-gray-300 m-5 p-5 rounded bg-white">
        Thanks. We will message you as soon as possible.
      </div>
    );
  }

  return (
    <div className="start-sms-widget border border-slate-gray-300 m-5 p-5 bg-white text-slate-gray-500 rounded-xl text-sm">
      <div className="mb-4 ">{languageConfig.whatsAppFormHeader}</div>
      <form
        onSubmit={(e) => {
          e.preventDefault();
          submit();
        }}
      >
        <div className="mb-2 border border-slate-gray-300 rounded-md">
          <input
            type="text"
            className="input block w-full placeholder-slate-gray-400"
            placeholder="Name"
            value={name}
            onChange={(e) => setName(e.currentTarget.value)}
            required
          />
        </div>
        <div className="mb-2 border border-slate-gray-300 rounded-md">
          <PhoneInput
            placeholder="+1 (555) 000-0000"
            flags={flags}
            country={"us"}
            className="input block w-full phone-input placeholder-slate-400 focus-visible:outline-none focus-visible:border-cornflower-blue-600"
            value={phone}
            onChange={(phone) => setPhone(phone?.toString() || "")}
            defaultCountry={"US"}
          />
        </div>
        <div className="mb-2 border border-slate-gray-300 rounded-md">
          <textarea
            placeholder="enter message here..."
            className="input block resize-none w-full placeholder-slate-gray-300"
            value={message}
            onChange={(e) => setMessage(e.currentTarget.value)}
            required
          />
        </div>
        <div className="mb-3 text-xs text-center text-slate-gray-500">
          {languageConfig.whatsAppFormFooter}{" "}
          <a
            href={languageConfig.privacyUrl}
            target="_blank"
            rel="noreferrer"
            className="underline"
          >
            {languageConfig.privacyTitle}
          </a>
        </div>
        <div className="justify-center text-center">
          <button
            className="inline-block rounded-[8px] px-4 py-2 font-medium"
            style={{
              color: styleConfig.useContrastedColorBody
                ? getContrastedColor(styleConfig.backgroundColor)
                : styleConfig.bodyTextColor,
              background: styleConfig.backgroundColor
            }}
            disabled={sending}
          >
            {sending ? "Sending..." : languageConfig.whatsAppButton}
          </button>
        </div>
      </form>
    </div>
  );
}
