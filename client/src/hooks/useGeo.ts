import React from "react";
import useApi from "@/hooks/useApi";

// Simple in-memory cache for geo lookups keyed by conversation id (or 'global')
const geoCache = new Map<string, { data: GeoLocation | null; expires: number }>();

export interface GeoLocation {
  ipAddress?: string;
  countryName?: string;
  countryCode?: string;
  cityName?: string;
  postalCode?: string;
  region?: string;
  latitude?: number | null;
  longitude?: number | null;
}

export default function useGeo(conversationId?: number, ttlMs: number = 1000 * 60 * 5) {
  const api = useApi();
  const [geo, setGeo] = React.useState<GeoLocation | null>(null);
  const [loading, setLoading] = React.useState<boolean>(true);

  // short negative cache for failures
  const negativeTtlMs = 1000 * 60;

  const fetchGeo = React.useCallback(
    async (force: boolean = false) => {
      setLoading(true);
      const key = conversationId ? `conv:${conversationId}` : "global";

      try {
        if (!force) {
          const entry = geoCache.get(key);
          if (entry && entry.expires > Date.now()) {
            setGeo(entry.data);
            setLoading(false);
            return;
          }
        }

        const resp = await api.messaging.get("Messenger/Conversations/Geo");
        if (!resp.ok) {
          // cache negative result briefly to avoid hammering failing backend
          geoCache.set(key, { data: null, expires: Date.now() + negativeTtlMs });
          setGeo(null);
          return;
        }

        if (resp.status === 204) {
          geoCache.set(key, { data: null, expires: Date.now() + negativeTtlMs });
          setGeo(null);
          return;
        }

        const data = (await resp.json()) as GeoLocation;
        geoCache.set(key, { data, expires: Date.now() + ttlMs });
        setGeo(data);
      } catch (e) {
        geoCache.set(key, { data: null, expires: Date.now() + negativeTtlMs });
        setGeo(null);
      } finally {
        setLoading(false);
      }
    },
    [api.messaging, conversationId, ttlMs]
  );

  React.useEffect(() => {
    let mounted = true;
    (async () => {
      if (!mounted) return;
      await fetchGeo();
    })();
    return () => {
      mounted = false;
    };
  }, [fetchGeo]);

  return {
    geo,
    loading,
    refresh: (force: boolean = false) => fetchGeo(force)
  };
}
