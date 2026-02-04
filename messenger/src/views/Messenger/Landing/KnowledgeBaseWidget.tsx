import { faChevronRight } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import React from "react";
import { useNavigate } from "react-router";

export default function KnowledgeBaseWidget() {
  const navigate = useNavigate();
  const [searchText, setSearchText] = React.useState("");

  return (
    <div>
      <div className="font-semibold">find your answer now</div>
      <form
        onSubmit={(e) => {
          e.preventDefault();
          navigate(`/kb/search/${encodeURIComponent(searchText)}`);
        }}
      >
        <div className="flex w-full">
          <input
            type="text"
            placeholder="Search our articles..."
            value={searchText}
            onChange={(e) => setSearchText(e.currentTarget.value)}
            className="h-10 border flex-1 px-3 rounded-l"
          />
          <button
            type="submit"
            className="bg-cornflower-blue-600 text-white w-10 h-10 rounded-r"
          >
            <FontAwesomeIcon icon={faChevronRight} />
          </button>
        </div>
      </form>
    </div>
  );
}
