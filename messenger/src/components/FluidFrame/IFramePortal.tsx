import React, { useEffect, useRef, useState } from "react";
import ReactDOM from "react-dom";

interface IFramePortalProps {
  head?: React.ReactNode;
  style?: React.CSSProperties;
  children?: React.ReactNode;
}

const srcDoc = `<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <meta http-equiv="X-UA-Compatible" content="ie=edge">
</head>
<body>
</body>
</html>`;

export default function IFramePortal({
  style,
  head,
  children
}: IFramePortalProps) {
  const iframeRef = useRef<HTMLIFrameElement>(null);
  const [contentDocument, setContentDocument] = useState<Document | null>(null);

  useEffect(() => {
    const iframe = iframeRef.current;

    const handleLoad = () => {
      if (iframe && iframe.contentDocument) {
        const doc = iframe.contentDocument;

        // Check if the body doesn't have an id attribute, indicating srcDoc isn't supported.
        if (!doc.body.id) {
          doc.write(srcDoc);
        }

        setContentDocument(doc);
      }
    };

    if (iframe) {
      iframe.addEventListener("load", handleLoad);
      return () => {
        iframe.removeEventListener("load", handleLoad);
      };
    }
  }, []);

  const headElement = contentDocument?.head;
  const bodyElement = contentDocument?.body;

  return (
    <iframe
      ref={iframeRef}
      srcDoc={srcDoc}
      style={style}
      title="Velaro Live Chat"
    >
      {headElement && ReactDOM.createPortal(head, headElement)}
      {bodyElement && ReactDOM.createPortal(children, bodyElement)}
    </iframe>
  );
}
