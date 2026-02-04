import { faPaperclip } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import React from "react";
import PaperClipIcon from "@velaro/velaro-shared/src/svg/stroke-icons/paperclip.svg?react";

interface Props {
  onAddAttachments(files: File[]): void;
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
      <button
        className="flex text-slate-gray-400 "
        onClick={() => {
          fileInputRef.current?.click();
        }}
      >
        <PaperClipIcon />
      </button>
    </>
  );
}
