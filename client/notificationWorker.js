self.addEventListener("install", function (event) {
  event.waitUntil(self.skipWaiting());
});

self.addEventListener("activate", function (event) {
  event.waitUntil(self.clients.claim());
});

addEventListener("message", (event) => {
  if (event.data.type === "clientId") {
    event.data.clientId = event.source.id;
    event.source.postMessage(event.data);
  }
});

self.addEventListener("notificationclick", function (event) {
  event.waitUntil(
    self.clients
      .matchAll({
        includeUncontrolled: true
      })
      .then(function (clientList) {
        if (clientList.length === 0) {
          self.clients.openWindow("/");
          return;
        }

        clientList.forEach((client) => {
          //only show on the client that triggered the notification
          if (event.notification.data.clientId !== client.id) {
            return;
          }
          client.focus();
          client.postMessage({
            type: "notification_click",
            data: {
              action: event.action || "click",
              notification: event.notification.data
            }
          });
          event.notification.close();
        });
      })
  );
});
