import {
  differenceInMinutes,
  differenceInSeconds,
  format,
  isThisYear,
  isToday,
  isYesterday
} from "date-fns";

function formatDisplayDate(isoDate: string) {
  const date = new Date(isoDate);
  const now = new Date();

  const secondsDiff = differenceInSeconds(now, date);
  const minutesDiff = differenceInMinutes(now, date);

  if (secondsDiff < 60) {
    return "Now";
  }

  if (minutesDiff < 60) {
    return `${minutesDiff} mins ago`;
  }

  if (isToday(date)) {
    return format(date, "h:mm a");
  }

  if (isYesterday(date)) {
    return `Yesterday at ${format(date, "h:mm a")}`;
  }

  if (isThisYear(date)) {
    return format(date, "M/dd 'at' h:mm a");
  }

  return format(date, "M/dd/yyyy 'at' h:mm a");
}

export default formatDisplayDate;
