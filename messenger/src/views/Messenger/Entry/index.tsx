import React from "react";
import { useNavigate } from "react-router";
import useStorage from "@/hooks/useStorage";
import LoadingSpinner from "@velaro/velaro-shared/src/components/LoadingSpinner";

export default function Entry() {
  const storage = useStorage();
  const navigate = useNavigate();

  React.useEffect(() => {
    const lastpath = storage.get("last_path");

    if (lastpath == "/" || !lastpath) {
      navigate("/landing");
    } else {
      console.log("lastpath", lastpath);
      navigate(lastpath);
    }
  }, [navigate, storage]);

  return (
    <div>
      <LoadingSpinner />
    </div>
  );
}
