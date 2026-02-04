// Messenger Initialization
const params = new URLSearchParams(window.location.search);
const siteId = params.get("siteId");
const deploymentId = params.get("deploymentId");

window.__velaro = window.__velaro || {
  siteId,
  deploymentId,
  zIndex: "9999"
};

// SDK loader
(function (n, t, c) {
  function i(n) {
    return e._h ? e._h.apply(null, n) : e._q.push(n);
  }
  var e = {
    _q: [],
    _h: null,
    _v: "1.0",
    on: function () {
      i(["on", c.call(arguments)]);
    },
    once: function () {
      i(["once", c.call(arguments)]);
    },
    off: function () {
      i(["off", c.call(arguments)]);
    },
    get: function () {
      if (!e._h)
        throw new Error("[Messenger] You can't use getters before load.");
      return i(["get", c.call(arguments)]);
    },
    call: function () {
      i(["call", c.call(arguments)]);
    },
    init: function () {
      var n = t.createElement("script");
      (n.async = !0),
        (n.type = "module"),
        (n.src = import.meta.env.VITE_MESSENGER_EMBED_URL),
        t.head.appendChild(n);
    }
  };
  !n.__velaro.asyncInit && e.init(), (n.Messenger = n.Messenger || e);
})(window, document, [].slice);

// Event listeners
window.addEventListener("DOMContentLoaded", function () {
  (function () {
    Messenger.on("visibility_changed", (visibility) => {
      console.log("visibility changed", visibility);
    });

    Messenger.on("ready", () => {
      console.log(Messenger.get("visibility"));
      console.log("ready");
    });
  })();
});
