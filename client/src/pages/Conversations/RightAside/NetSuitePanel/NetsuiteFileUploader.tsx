import useApi from "@/hooks/useApi";
import React, { useState, DragEvent, ChangeEvent } from "react";
import { IconRefresh } from "@velaro/velaro-component-lib";
import { IconUploadCloud } from "@velaro/velaro-component-lib";

interface Props {
  selectedConfigId: number;
}

export default function FileUpload(props: Props) {
  const [file, setFile] = useState<File | null>(null);
  const [uploading, setUploading] = useState(false);
  const [message, setMessage] = useState("");
  const api = useApi();

  const handleFileChange = (e: ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files.length > 0) {
      setFile(e.target.files[0]);
    }
  };

  const handleDrop = (e: DragEvent<HTMLDivElement>) => {
    e.preventDefault();
    if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
      setFile(e.dataTransfer.files[0]);
    }
  };

  const handleDragOver = (e: DragEvent<HTMLDivElement>) => {
    e.preventDefault();
  };

  const handleUpload = async () => {
    if (!file) {
      setMessage("Please select a file to upload.");
      return;
    }

    const formData = new FormData();
    formData.append("file", file);
    formData.append("folderId", String(1)); 
    try {
      setUploading(true);
      setMessage("");

      const response = await api.messaging.postFormData(
        "Netsuite/Integrations/FileUpload/Upload",
        formData
      );

      if (response.ok) {
        setMessage("File uploaded successfully!");
        setFile(null);
      } else {
        const errorText = await response.text();
        setMessage(`Error: ${response.status} - ${errorText}`);
      }
    } catch (error) {
      setMessage("Error uploading file: " + error);
    } finally {
      setUploading(false);
    }
  };

  return (
    <div className="">
      <div className="self-stretch flex justify-between items-start">
      <div className="justify-start text-slate-800 text-sm font-medium mb-4">Files</div>

        <div className="inline-flex gap-2 text-center justify-start text-slate-gray-600 hover:text-cornflower-blue-600 text-sm font-medium cursor-pointer" onClick={handleUpload}>
        <IconRefresh className="h-6 w-6" />   Sync
        </div>
      </div>

      <div
        onDrop={handleDrop}
        onDragOver={handleDragOver}
        className="border-2 border-dashed border-gray-400 rounded-md p-6 text-center cursor-pointer hover:border-blue-400 transition bg-slate-50 mb-4"
        onClick={() => document.getElementById("fileInput")?.click()}
      >
        {file ? (
          <p className="text-sm text-gray-700">Selected file: {file.name}</p>
        ) : (
          <p className="text-sm text-gray-500  inline-flex gap-2">
            <IconUploadCloud className="h-6 w-6" />
            Drag and Drop your file or <strong>Browse</strong>
          </p>
        )}
      </div>

      <input
        id="fileInput"
        type="file"
        onChange={handleFileChange}
        className="hidden"
      />

      {/* <button
        onClick={handleUpload}
        disabled={uploading}
        className="px-4 py-2 bg-blue-500 text-white rounded hover:bg-blue-600"
      >
        {uploading ? "Uploading..." : "Upload"}
      </button> */}

      {message && <p className="mt-4 text-sm text-gray-700">{message}</p>}
    </div>
  );
}
