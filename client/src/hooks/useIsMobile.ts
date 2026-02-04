import useScreenWidth from "./useScreenWidth";
export default function useIsMobile() {
  const screenWidth = useScreenWidth();
  return screenWidth < 801;
}
