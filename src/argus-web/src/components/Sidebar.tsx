import React, { useEffect, useState } from 'react';
import { Box, Plus, Database } from 'lucide-react';
import { getWorkspaces, createWorkspace, type Workspace } from '../api';
import clsx from 'clsx';

interface SidebarProps {
  onSelectWorkspace: (id: string) => void;
  selectedWorkspaceId: string | null;
}

const Sidebar: React.FC<SidebarProps> = ({ onSelectWorkspace, selectedWorkspaceId }) => {
  const [workspaces, setWorkspaces] = useState<Workspace[]>([]);
  const [newWorkspaceName, setNewWorkspaceName] = useState('');
  const [isCreating, setIsCreating] = useState(false);

  useEffect(() => {
    loadWorkspaces();
  }, []);

  const loadWorkspaces = async () => {
    try {
      const data = await getWorkspaces();
      setWorkspaces(data);
    } catch (err) {
      console.error(err);
    }
  };

  const handleCreate = async () => {
    if (!newWorkspaceName.trim()) return;
    try {
      const ws = await createWorkspace(newWorkspaceName);
      setWorkspaces([ws, ...workspaces]);
      setNewWorkspaceName('');
      setIsCreating(false);
      onSelectWorkspace(ws.id);
    } catch (err) {
      console.error(err);
    }
  };

  return (
    <div className="w-64 bg-gray-900 text-white flex flex-col h-full border-r border-gray-800">
      <div className="p-4 border-b border-gray-800 flex items-center gap-2">
        <Database className="w-6 h-6 text-blue-400" />
        <h1 className="font-bold text-lg">ArgusAI</h1>
      </div>

      <div className="p-4 flex-1 overflow-y-auto">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-xs font-semibold text-gray-400 uppercase">Workspaces</h2>
          <button onClick={() => setIsCreating(!isCreating)} className="text-gray-400 hover:text-white">
            <Plus className="w-4 h-4" />
          </button>
        </div>

        {isCreating && (
          <div className="mb-4">
            <input
              type="text"
              value={newWorkspaceName}
              onChange={(e) => setNewWorkspaceName(e.target.value)}
              placeholder="Name..."
              className="w-full bg-gray-800 border border-gray-700 rounded px-2 py-1 text-sm mb-2"
            />
            <button onClick={handleCreate} className="w-full bg-blue-600 hover:bg-blue-700 text-xs py-1 rounded">
              Create
            </button>
          </div>
        )}

        <div className="space-y-1">
          {workspaces.map(ws => (
            <button
              key={ws.id}
              onClick={() => onSelectWorkspace(ws.id)}
              className={clsx(
                "w-full text-left px-3 py-2 rounded text-sm flex items-center gap-2 hover:bg-gray-800 transition-colors",
                selectedWorkspaceId === ws.id ? "bg-gray-800 text-blue-400" : "text-gray-300"
              )}
            >
              <Box className="w-4 h-4" />
              {ws.name}
            </button>
          ))}
        </div>
      </div>
    </div>
  );
};

export default Sidebar;
