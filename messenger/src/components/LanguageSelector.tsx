import React from "react";

interface LanguageSelectorProps {
  selectedLanguage: string;
  onChange: (language: string) => void;
  className?: string;
}

const LANGUAGES = [
  { code: "en", name: "English" },
  { code: "es", name: "Español" },
  { code: "fr", name: "Français" },
  { code: "de", name: "Deutsch" },
  { code: "it", name: "Italiano" },
  { code: "pt", name: "Português" },
  { code: "ru", name: "Русский" },
  { code: "ja", name: "日本語" },
  { code: "zh", name: "中文" },
  { code: "ko", name: "한국어" },
  { code: "ar", name: "العربية" },
  { code: "hi", name: "हिन्दी" },
  { code: "nl", name: "Nederlands" },
  { code: "pl", name: "Polski" },
  { code: "tr", name: "Türkçe" },
  { code: "vi", name: "Tiếng Việt" },
  { code: "th", name: "ไทย" },
  { code: "sv", name: "Svenska" },
  { code: "da", name: "Dansk" },
  { code: "no", name: "Norsk" },
  { code: "fi", name: "Suomi" }
];

export default function LanguageSelector({
  selectedLanguage,
  onChange,
  className = ""
}: LanguageSelectorProps) {
  const [searchTerm, setSearchTerm] = React.useState("");

  const filteredLanguages = React.useMemo(() => {
    if (!searchTerm) return LANGUAGES;
    const lower = searchTerm.toLowerCase();
    return LANGUAGES.filter(
      (lang) =>
        lang.name.toLowerCase().includes(lower) ||
        lang.code.toLowerCase().includes(lower)
    );
  }, [searchTerm]);

  return (
    <div className={`language-selector ${className}`}>
      <div className="mb-2">
        <input
          type="text"
          placeholder="Search languages..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          onClick={(e) => e.stopPropagation()}
          onMouseDown={(e) => e.stopPropagation()}
          className="w-full px-3 py-2 text-sm border border-slate-300 dark:border-slate-600 rounded-lg 
                     bg-white dark:bg-slate-700 
                     text-slate-900 dark:text-slate-100
                     placeholder-slate-400 dark:placeholder-slate-500
                     focus:ring-2 focus:ring-cornflower-blue-500 focus:border-cornflower-blue-500 outline-none"
        />
      </div>

      <div className="max-h-48 overflow-y-auto border border-slate-200 dark:border-slate-600 rounded-lg 
                      bg-white dark:bg-slate-700">
        {filteredLanguages.map((lang) => (
          <div
            key={lang.code}
            onClick={() => onChange(lang.code)}
            className={`px-3 py-2 text-sm cursor-pointer transition-colors
              ${
                selectedLanguage === lang.code
                  ? "bg-cornflower-blue-100 dark:bg-cornflower-blue-900 font-semibold"
                  : "hover:bg-slate-100 dark:hover:bg-slate-600"
              }`}
          >
            {lang.name}
          </div>
        ))}

        {filteredLanguages.length === 0 && (
          <div className="px-3 py-4 text-sm text-center text-slate-500">
            No languages found
          </div>
        )}
      </div>
    </div>
  );
}
