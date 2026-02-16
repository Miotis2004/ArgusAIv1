import axios from 'axios';

const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

export const api = axios.create({
  baseURL: API_URL,
});

export interface Workspace {
  id: string;
  name: string;
}

export interface Document {
  id: string;
  fileName: string;
  uploadedAt: string;
}

export interface ChatRequest {
  workspaceId: string;
  conversationId?: string;
  message: string;
  mode: 'Answer' | 'Evaluate' | 'Memo' | 'Agent';
  model: string;
}

export interface ChatResponse {
  runId: string;
  messageId: string;
  content: string;
  isDone: boolean;
}

export const getWorkspaces = async () => {
  const response = await api.get<Workspace[]>('/workspaces');
  return response.data;
};

export const createWorkspace = async (name: string) => {
  const response = await api.post<Workspace>('/workspaces', JSON.stringify(name), {
    headers: { 'Content-Type': 'application/json' }
  });
  return response.data;
};

export const getDocuments = async (workspaceId: string) => {
  const response = await api.get<Document[]>(`/documents/${workspaceId}`);
  return response.data;
};

export const uploadDocument = async (workspaceId: string, file: File) => {
  const formData = new FormData();
  formData.append('file', file);
  const response = await api.post<Document>(`/documents/${workspaceId}/upload`, formData);
  return response.data;
};
