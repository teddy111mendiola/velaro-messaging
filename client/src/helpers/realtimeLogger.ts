import eventMap from "@/hub/eventMap";
import { RealtimeLog } from "@/types";

function getEvents(): RealtimeLog[] {
  const eventsBlob = localStorage.getItem("realtimeLogs");
  if (!eventsBlob) {
    return [];
  }
  return JSON.parse(eventsBlob);
}

const connectionEvents = [
  "connected to signalR",
  "disconnected from signalR",
  "reconnecting to signalR",
  "reconnected to signalR"
] as const;
type ConnectionEvent = (typeof connectionEvents)[number];

type HubEvent = keyof typeof eventMap;
type RealtimeLogEvent = HubEvent | ConnectionEvent;

function logEvent(event: RealtimeLogEvent, data?: any) {
  // Only log whitelisted events
  const isConnectionEvent = connectionEvents.includes(event as ConnectionEvent);
  const isWhitelistedEvent = whitelistedEvents.includes(event as HubEvent);
  if (!isConnectionEvent && !isWhitelistedEvent) {
    return;
  }

  let events = getEvents();

  //filter events older than 1 week
  events = events.filter((e) => {
    const eventDate = new Date(e.date);
    const oneWeekAgo = new Date();
    oneWeekAgo.setDate(oneWeekAgo.getDate() - 7);
    return eventDate >= oneWeekAgo;
  });

  events.push({
    date: new Date().toString(),
    event: event,
    data: data || null
  });
  localStorage.setItem("realtimeLogs", JSON.stringify(events));
}

export { getEvents, logEvent };

const whitelistedEvents: HubEvent[] = [
  "conversation-created",
  "conversation-assigned",
  "conversation-reopened",
  "assign-group",
  "receive-invitation",
  "unassign-warning",
  "skill-assigned",
  "team-assigned"
];
