import {
  faFileExcel,
  faFileWord,
  faFile
} from "@fortawesome/free-solid-svg-icons";

export async function generatePreview(file: File) {
  if (isFileImage(file)) {
    return { imageSrc: URL.createObjectURL(file), icon: null };
  } else if (file.name.endsWith(".docx")) {
    return await handleDocxPreview(file);
  } else if (file.name.endsWith(".xlsx") || file.name.endsWith(".xls")) {
    return await handleExcelPreview(file);
  } else {
    return { imageSrc: null, icon: faFile };
  }
}

async function handleDocxPreview(file: File) {
  try {
    // Dynamically import mammoth and html2canvas only when needed
    const [mammoth, html2canvas] = await Promise.all([
      import("mammoth"),
      import("html2canvas")
    ]);
    
    const arrayBuffer = await file.arrayBuffer();
    const result = await mammoth.convertToHtml({ arrayBuffer });
    const container = document.createElement("div");
    container.innerHTML = result.value;

    const tempContainer = document.createElement("div");
    tempContainer.style.width = "1000px";
    tempContainer.style.height = "1000px";
    tempContainer.style.overflow = "hidden";
    tempContainer.appendChild(container.cloneNode(true));

    document.body.appendChild(tempContainer);
    const canvas = await html2canvas.default(tempContainer, { scale: 0.5 });
    document.body.removeChild(tempContainer);

    return { imageSrc: canvas.toDataURL(), icon: faFileWord };
  } catch (error) {
    console.error("Error reading DOCX:", error);
    return { imageSrc: null, icon: faFileWord };
  }
}

async function handleExcelPreview(file: File) {
  try {
    // Dynamically import XLSX and html2canvas only when needed
    const [XLSX, html2canvas] = await Promise.all([
      import("xlsx"),
      import("html2canvas")
    ]);
    
    const arrayBuffer = await file.arrayBuffer();
    const workbook = XLSX.read(arrayBuffer, { type: "array" });
    const sheetName = workbook.SheetNames[0];
    const worksheet = workbook.Sheets[sheetName];

    const jsonData = XLSX.utils.sheet_to_json(worksheet, { header: 1 });
    const slicedData = jsonData
      .slice(0, 10)
      .map((row) => (row as unknown[]).slice(0, 5));
    const limitedWorksheet = XLSX.utils.aoa_to_sheet(slicedData);
    const limitedHtml = XLSX.utils.sheet_to_html(limitedWorksheet);

    const tempContainer = document.createElement("div");
    tempContainer.style.width = "1000px";
    tempContainer.style.height = "1000px";
    tempContainer.style.overflow = "hidden";
    tempContainer.innerHTML = limitedHtml;

    const style = document.createElement("style");
    style.textContent = `
      table { border-collapse: collapse; width: 100%; }
      td, th { border: 1px solid #ddd; padding: 8px; }
      th { background-color: #f2f2f2; }
    `;
    tempContainer.appendChild(style);

    document.body.appendChild(tempContainer);
    const canvas = await html2canvas.default(tempContainer, {
      scale: 0.5,
      backgroundColor: "#ffffff"
    });
    document.body.removeChild(tempContainer);

    return { imageSrc: canvas.toDataURL(), icon: faFileExcel };
  } catch (error) {
    console.error("Error reading Excel:", error);
    return { imageSrc: null, icon: faFileExcel };
  }
}

function isFileImage(file: File) {
  return file && file["type"].split("/")[0] === "image";
}
