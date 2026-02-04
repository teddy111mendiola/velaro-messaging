import * as React from "react";
import { Navigate, Route, Routes, useLocation } from "react-router-dom";
import ConversationStart from "./ConversationStart";
import Entry from "./Entry";
import Landing from "./Landing/Landing";
import KnowledgeBaseSearch from "./KnowledgeBaseSearch";
import ConversationController from "./Conversation";
import useStorage from "@/hooks/useStorage";
import WhatsAppStart from "./ConversationStart/WhatsAppStart";
import SMSStart from "./ConversationStart/SMSStart";
import FacebookStart from "./ConversationStart/FacebookStart";
import Calendly from "./Landing/Calendly";
import PastConversation from "./Conversation/PastConversation";
import ConversationList from "./Landing/ConversationList";

export default function AppRoutes() {
  const location = useLocation();
  const storage = useStorage();

  React.useEffect(() => {
    if (location.pathname !== "/") {
      storage.set("last_path", location.pathname);
    }
    console.log("location", storage.get("last_path"));
  }, [storage, location]);

  return (
    <Routes>
      <Route path="/" element={<Entry />} />
      <Route index path="/landing" element={<Landing />} />
      <Route path="/kb/search/:text" element={<KnowledgeBaseSearch />} />
      <Route path="/conversations" element={<ConversationList />} />
      <Route path="/conversation/start" element={<ConversationStart />} />
      <Route path="/conversation/:id" element={<ConversationController />} />
      <Route path="/conversation/past/:id" element={<PastConversation />} />
      <Route path="/whatsapp" element={<WhatsAppStart />} />
      <Route path="/sms" element={<SMSStart />} />
      <Route path="/facebook" element={<FacebookStart />} />
      <Route path="/calendly" element={<Calendly />} />
    </Routes>
  );
}
