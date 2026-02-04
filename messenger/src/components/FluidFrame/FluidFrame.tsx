import React, { useCallback, useEffect, useRef, useState } from "react";
import IFramePortal from "./IFramePortal";
import DefaultHead from "./DefaultHead";

/**
 * Use this component if you want to embed fluid content within
 * an iframe and have the iframe sized automatically.
 */

export default function FluidFrame({ style, children, ...rest }: any) {
  const [size, setSize] = useState({ width: 0, height: 0 });

  const onSizeCalculated = (width: number, height: number) => {
    setSize({ width, height });
  };

  const frameStyle = {
    ...style,
    width: size.width,
    height: size.height,
    border: "none",
    overflow: "hidden"
  };

  rest = { head: <DefaultHead />, ...rest };
  return (
    <IFramePortal style={frameStyle} {...rest}>
      <FluidFrameContent onSizeCalculated={onSizeCalculated}>
        {children}
      </FluidFrameContent>
    </IFramePortal>
  );
}

function FluidFrameContent({ children, onSizeCalculated }: any) {
  const elRef = useRef<HTMLDivElement>(null);
  const [dimensions, setDimensions] = useState({ width: 0, height: 0 });

  const handleResize = useCallback(() => {
    const el = elRef.current;
    if (el) {
      const newWidth = el.scrollWidth;
      const newHeight = el.offsetHeight;

      if (dimensions.width !== newWidth || dimensions.height !== newHeight) {
        setDimensions({ width: newWidth, height: newHeight });
        onSizeCalculated(newWidth, newHeight);
      }
    }
  }, [dimensions.height, dimensions.width, onSizeCalculated]);

  useEffect(() => {
    handleResize();
  }, [children, handleResize]);

  return (
    <div
      ref={elRef}
      style={{
        display: "inline-block"
      }}
    >
      {children}
    </div>
  );
}
