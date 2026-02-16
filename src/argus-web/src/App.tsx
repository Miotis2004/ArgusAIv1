import { useState } from 'react';
import Sidebar from './components/Sidebar';
import ChatInterface from './components/ChatInterface';

function App() {
  const [selectedWorkspaceId, setSelectedWorkspaceId] = useState<string | null>(null);

  return (
    <div className="flex h-screen w-screen bg-gray-100 overflow-hidden font-sans text-gray-900">
      <Sidebar
        onSelectWorkspace={setSelectedWorkspaceId}
        selectedWorkspaceId={selectedWorkspaceId}
      />

      <main className="flex-1 flex flex-col h-full overflow-hidden relative">
        {selectedWorkspaceId ? (
          <ChatInterface workspaceId={selectedWorkspaceId} />
        ) : (
          <div className="flex items-center justify-center h-full text-gray-400">
            <p>Select a workspace to start.</p>
          </div>
        )}
      </main>
    </div>
  );
}

export default App;
