import IconAttachment from "@/icons/IconAttachment";
import { Tooltip } from "@velaro/velaro-component-lib";
import React from "react";

interface Props {
  onAddAttachments(files: File[]): void;
  tabIndex: number;
}

export default function UploadButton(props: Props) {
  const fileInputRef = React.useRef<HTMLInputElement>(null);

  return (
    <>
      <input
        ref={fileInputRef}
        type="file"
        multiple
        style={{ display: "none" }}
        onChange={(e) => {
          const fileList = e.currentTarget.files;

          if (!fileList) {
            return;
          }

          const files: File[] = [];

          for (let i = 0; i < fileList.length; i++) {
            files.push(fileList[i]);
          }

          props.onAddAttachments(files);
        }}
      />
      <Tooltip text="Attach files" direction="top" offset="10px">
        <button
          className="flex items-center justify-center hover:text-cornflower-blue-500"
          onClick={() => {
            fileInputRef.current?.click();
          }}
          tabIndex={props.tabIndex}
        >
          <IconAttachment />
        </button>
      </Tooltip>
    </>
  );
}
