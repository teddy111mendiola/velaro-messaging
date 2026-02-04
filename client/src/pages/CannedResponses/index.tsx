import useApi from "@/hooks/useApi";
import useProfile from "@/hooks/useProfile";
import useTeams from "@/hooks/useTeams";
import {
  CannedResponse,
  Column,
  DefaultTabs,
  Edit01,
  LoadingSpinner,
  NewCannedResponse,
  Plus,
  PrimaryBlueButton,
  Subtitle,
  TableBase,
  Title,
  Tooltip,
  Trash01
} from "@velaro/velaro-component-lib";
import React, {
  ReactElement,
  useCallback,
  useEffect,
  useMemo,
  useState
} from "react";
import CannedResponseRightAsideEditor from "./CannedResponseRightAsideEditor";

interface CannedResponseTableItem {
  shortcut: ReactElement<any, any>;
  message: string;
  access: string;
  users: ReactElement<any, any>;
  actions: ReactElement<any, any>;
}

export default function CannedResponses() {
  const { getTeamNameById } = useTeams();
  const { profile } = useProfile();
  const [responses, setResponses] = useState<CannedResponse[]>([]);
  const [editingIndex, setEditingIndex] = useState<number | null>(null);
  const [selectedTab, setSelectedTab] = useState<"shared" | "private">(
    "private"
  );
  const api = useApi();
  const [loading, setLoading] = useState(true);

  const defaultCannedResponse: NewCannedResponse = {
    isGlobal: false,
    userId: profile.id,
    messages: [""],
    shortcut: ""
  };

  const filteredResponses = useMemo(() => {
    return responses.filter((response) => {
      if (selectedTab === "private") {
        return response.userId === profile.id;
      } else {
        return response.userId == null;
      }
    });
  }, [profile.id, responses, selectedTab]);

  const fetchResponses = useCallback(async () => {
    const response = await api.messaging.get("CannedResponses/List/User");
    setResponses(await response.json());
    setLoading(false);
  }, [api.messaging]);

  useEffect(() => {
    fetchResponses();
  }, [fetchResponses]);

  const deleteMessage = useCallback(
    async (cannedResponseId: number) => {
      if (confirm("Are you sure you want to delete this canned response?")) {
        await api.messaging.delete(`CannedResponses/${cannedResponseId}`);
        await fetchResponses();
      }
    },
    [api.messaging, fetchResponses]
  );

  const tableColumns: Column[] = useMemo(() => {
    const tableColumns: Column[] = [
      {
        label: "Shortcut",
        accessor: "shortcut"
      },
      {
        label: "Message Preview",
        accessor: "message"
      }
    ];

    if (selectedTab === "shared") {
      tableColumns.push({
        label: "Access",
        accessor: "access"
      });
    }

    tableColumns.push({
      label: "Users",
      accessor: "users",
      disableSort: true
    });

    if (selectedTab === "private") {
      tableColumns.push({
        label: "Actions",
        accessor: "actions",
        disableSort: true
      });
    }
    return tableColumns;
  }, [selectedTab]);

  const tableData = useMemo(() => {
    function getTeamsTooltip(teamsIds: number[]): string {
      return teamsIds
        .map((teamId) => {
          return getTeamNameById(teamId) || "Unknown Team";
        })
        .join(", ");
    }

    function getUsersColumn(response: CannedResponse): ReactElement<any, any> {
      if (response.isGlobal) {
        return <span>Everyone</span>;
      }

      const teamCount = response.teamIds?.length || 0;
      if (teamCount > 0) {
        return (
          <Tooltip
            text={getTeamsTooltip(response.teamIds || [])}
            direction="top"
          >
            <span className="cursor-pointer text-blue-500">
              {teamCount} {teamCount === 1 ? "Team" : "Teams"}
            </span>
          </Tooltip>
        );
      }

      if (response.userId) {
        return <span>{profile.displayName}</span>;
      }

      return <span>No access</span>;
    }

    const rows: CannedResponseTableItem[] = [];

    filteredResponses.forEach((response, i) => {
      const hasTeams = response.teamIds && response.teamIds.length > 0;
      rows.push({
        shortcut: (
          <span className="whitespace-nowrap">/{response.shortcut}</span>
        ),
        message: response.message,
        access: hasTeams || response.isGlobal ? "Shared" : "Private",
        users: getUsersColumn(response),
        actions: (
          <div className="flex gap-6 text-slate-500">
            <button className="underline" onClick={() => setEditingIndex(i)}>
              <Edit01 />
            </button>
            <button
              className="underline"
              onClick={() => deleteMessage(response.id)}
            >
              <Trash01 />
            </button>
          </div>
        )
      });
    });

    return rows;
  }, [deleteMessage, filteredResponses, getTeamNameById, profile.displayName]);

  if (loading) {
    return <LoadingSpinner />;
  }

  return (
    <div className="p-6 flex flex-col h-full">
      <div className="flex items-center justify-between mb-6">
        <div>
          <Title>Canned Responses</Title>
          <Subtitle>
            Type “/” plus shortcut to insert a canned response.
          </Subtitle>
        </div>
        <PrimaryBlueButton
          label="Add New"
          prefixIcon={<Plus />}
          onClick={() => setEditingIndex(-1)}
        />
      </div>
      <div className="flex items-end justify-start pb-8">
        <div>
          <DefaultTabs
            className="px-6"
            label={"Private"}
            active={selectedTab === "private"}
            onClick={() => setSelectedTab("private")}
          />
        </div>
        <div>
          <DefaultTabs
            className="px-6"
            label={"Shared"}
            active={selectedTab === "shared"}
            onClick={() => {
              setSelectedTab("shared");
            }}
          />
        </div>
        <div className="border-b-2 h-full border-slate-200 w-full"></div>
      </div>
      <div className="overflow-auto h-full">
        <TableBase columns={tableColumns} data={tableData} />
      </div>
      {editingIndex != null && editingIndex >= 0 && (
        <CannedResponseRightAsideEditor
          onClose={() => setEditingIndex(null)}
          cannedResonse={filteredResponses[editingIndex]}
          onSave={(updatedResponse) => {
            const cannedResponse = updatedResponse as CannedResponse;
            const index = responses.findIndex(
              (resp) => resp.id === cannedResponse.id
            );
            setResponses((prevResponses) =>
              prevResponses.map((resp, i) =>
                i === index ? cannedResponse : resp
              )
            );
            setEditingIndex(null);
          }}
        />
      )}
      {editingIndex != null && editingIndex === -1 && (
        <CannedResponseRightAsideEditor
          onClose={() => setEditingIndex(null)}
          cannedResonse={defaultCannedResponse}
          onSave={(newResponses) => {
            setResponses((prevResponses) => [
              ...prevResponses,
              ...(newResponses as CannedResponse[])
            ]);
            setEditingIndex(null);
          }}
        />
      )}
    </div>
  );
}
