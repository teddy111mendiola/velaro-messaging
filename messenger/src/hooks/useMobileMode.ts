import useScreenSize from "./useScreenSize";
import useIsMobileDevice from "@velaro/velaro-shared/src/hooks/useIsMobileDevice";

const mobileWidthCutoff = 801;

export default function useMobileMode() {
  const { width } = useScreenSize();
  const isMobileDevice = useIsMobileDevice();
  return { mobileMode: isMobileDevice || width < mobileWidthCutoff };
}
