export function parseQueryString(qs: string) {
  const obj: any = {};

  const items = qs.substr(1).split("&");

  items.forEach((item) => {
    const parts = item.split("=");
    obj[parts[0]] = decodeURIComponent(parts[1]);
  });

  return obj;
}

export function buildQueryString(obj: any) {
  let str = "";

  Object.keys(obj).forEach((key) => {
    str += `&${encodeURIComponent(key)}=${encodeURIComponent(obj[key])}`;
  });

  return str.substr(1);
}

export function hexToRgb(hex: string) {
  if (!hex) {
    return null;
  }

  // Expand shorthand form (e.g. "03F") to full form (e.g. "0033FF")
  const shorthandRegex = /^#?([a-f\d])([a-f\d])([a-f\d])$/i;

  hex = hex.replace(shorthandRegex, function (m, r, g, b) {
    return r + r + g + g + b + b;
  });

  const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex);
  return result
    ? {
        r: parseInt(result[1], 16),
        g: parseInt(result[2], 16),
        b: parseInt(result[3], 16)
      }
    : null;
}

export function getContrastedColor(hexColor: string) {
  // https://www.w3.org/TR/AERT/#color-contrast

  const rgb = hexToRgb(hexColor);

  if (!rgb) {
    return "#000000";
  }

  const r = rgb.r;
  const g = rgb.g;
  const b = rgb.b;

  const o = Math.round((r * 299 + g * 587 + b * 114) / 1000);

  if (o > 125) {
    return "#000000";
  } else {
    return "#ffffff";
  }
}

/**
 * Validates and normalizes a URL origin
 * @param url - URL string to validate
 * @returns Valid origin string or null if invalid
 */
export function getValidOrigin(url: string | undefined | null): string | null {
  if (!url || typeof url !== 'string' || url.trim() === '') {
    return null;
  }

  try {
    const parsed = new URL(url);
    // Ensure it's http/https
    if (parsed.protocol !== 'http:' && parsed.protocol !== 'https:') {
      return null;
    }
    return parsed.origin;
  } catch (error) {
    return null;
  }
}

/**
 * Determines the messenger origin with fallback chain
 * Priority: validated config override > env variable
 * @param configOrigin - Optional config override
 * @param envOrigin - Environment variable origin
 * @returns Valid messenger origin
 */
export function resolveMessengerOrigin(
  configOrigin: string | undefined,
  envOrigin: string
): string {
  // Try config override first
  const validConfigOrigin = getValidOrigin(configOrigin);
  if (validConfigOrigin) {
    console.log('[Velaro] Using config.messengerOrigin:', validConfigOrigin);
    return validConfigOrigin;
  }

  // Fallback to env (which should always be valid in production)
  const validEnvOrigin = getValidOrigin(envOrigin);
  if (validEnvOrigin) {
    return validEnvOrigin;
  }

  // This should never happen in production, but provide safety
  console.error('[Velaro] No valid messenger origin configured');
  throw new Error('Invalid messenger origin configuration');
}
