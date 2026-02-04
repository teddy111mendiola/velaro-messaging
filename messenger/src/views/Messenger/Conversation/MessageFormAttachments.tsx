import React, { useEffect, useState } from "react";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faTimes, faFile } from "@fortawesome/free-solid-svg-icons";
import { generatePreview } from "@/utils/filePreviews";
import AttachmentDeleteButton from "@velaro/velaro-shared/src/components/Buttons/AttachmentDeleteButton"

interface Props {
  attachments: File[];
  onUpdate(attachments: File[]): void;
}

export default function MessageFormAttachments(props: Props) {
  const [previews, setPreviews] = useState<{
    [key: string]: { imageSrc: string | null; icon: any };
  }>({});

  useEffect(() => {
    const updatePreviews = async () => {
      const previewsMap: {
        [key: string]: { imageSrc: string | null; icon: any };
      } = {};
      for (const file of props.attachments) {
        previewsMap[file.name] = await generatePreview(file);
      }
      setPreviews(previewsMap);
    };

    updatePreviews();
  }, [props.attachments]);

  function renderAttachment(file: File, index: number) {
    const preview = previews[file.name] || { imageSrc: null, icon: faFile };

    return (
      <div
        title={file.name}
        className="border relative rounded w-36 h-40 flex flex-col items-center justify-center"
        key={index}
      >
        {isFileImage(file) && (
          <>
            <img
              className="h-full min-h-0 object-scale-down flex-grow"
              src={preview.imageSrc!}
              onLoad={() => {
                URL.revokeObjectURL(preview.imageSrc!);
              }}
            />
            <AttachmentDeleteButton
              className="absolute top-0 right-0 text-slate-600 flex items-center justify-center"
              fileName={file.name}
              onRemove={() => {
                const updated = [...props.attachments];
                updated.splice(index, 1);
                props.onUpdate(updated);
              }}
            >
               <FontAwesomeIcon icon={faTimes} />
            </AttachmentDeleteButton>
          </>
        )}
        {!isFileImage(file) && (
          <>
            {preview.imageSrc ? (
              <img
                className="h-full min-h-0 object-scale-down flex-grow text-ellipsis"
                src={preview.imageSrc}
              />
            ) : (
              <FontAwesomeIcon
                icon={preview.icon}
                color="#353E44"
                className="fa-8x flex-grow h-full min-h-0"
              />
            )}
            <div className="flex justify-between items-center px-1 text-sm text-center w-full overflow-hidden whitespace-nowrap h-8 bg-slate-gray-100">
              <div className="flex-shrink-0">
                <FontAwesomeIcon icon={preview.icon} size="sm" />
              </div>
              <div className="flex-grow mx-1 truncate text-left">
                {file.name}
                <div className="text-[6px] text-gray-500 -mt-2">
                  People in this chat with the link can view
                </div>
              </div>
              <div className="flex-shrink-0">
                <AttachmentDeleteButton
                  className="text-slate-600"
                  fileName={file.name}
                  onRemove={() => {
                    const updated = [...props.attachments];
                    updated.splice(index, 1);
                    props.onUpdate(updated);
                  }}
                >
                  <FontAwesomeIcon icon={faTimes} />
                </AttachmentDeleteButton>
              </div>
            </div>
          </>
        )}
      </div>
    );
  }

  return (
    <div className="flex overflow-x-auto cursor-default">
      <div className="flex gap-5">
        {props.attachments.map(renderAttachment)}
      </div>
    </div>
  );
}

function isFileImage(file: File) {
  return file && file["type"].split("/")[0] === "image";
}
