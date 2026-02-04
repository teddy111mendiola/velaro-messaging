import React from "react";

interface Props {
  children: React.ReactNode;
  className?: string;
}

export default function MessageItem(props: Props) {
  return (
    <>
      <div className={`${props.className || ""} message-item mb-4`}>
        {props.children}
      </div>
      {/* <div className="thumbs hidden hover:visible">
        test
      </div> */}
    </>
  );
}
