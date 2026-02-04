import React from "react";

export default function Panel({
  children,
  className
}: {
  children: React.ReactNode;
  className?: string;
}) {
  return (
    <div className={`${className} border rounded-lg p-4 bg-white`}>
      {children}
    </div>
  );
}
