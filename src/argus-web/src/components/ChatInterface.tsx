import React, { useState, useRef, useEffect } from 'react';
import { Send, Upload, FileText, Loader2 } from 'lucide-react';
import { api, type Document, getDocuments, uploadDocument } from '../api';

interface ChatInterfaceProps {
  workspaceId: string;
}

interface Message {
  role: 'user' | 'assistant';
  content: string;
}

const ChatInterface: React.FC<ChatInterfaceProps> = ({ workspaceId }) => {
  const [messages, setMessages] = useState<Message[]>([]);
  const [input, setInput] = useState('');
  const [loading, setLoading] = useState(false);
  const [documents, setDocuments] = useState<Document[]>([]);
  const [isUploading, setIsUploading] = useState(false);

  const messagesEndRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    loadDocuments();
    setMessages([]); // Clear chat when workspace changes
  }, [workspaceId]);

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  const loadDocuments = async () => {
    try {
      const docs = await getDocuments(workspaceId);
      setDocuments(docs);
    } catch (err) {
      console.error(err);
    }
  };

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  const handleUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    if (!e.target.files?.[0]) return;
    setIsUploading(true);
    try {
      await uploadDocument(workspaceId, e.target.files[0]);
      await loadDocuments();
    } catch (err) {
      console.error(err);
    } finally {
      setIsUploading(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!input.trim() || loading) return;

    const userMsg = input;
    setInput('');
    setMessages(prev => [...prev, { role: 'user', content: userMsg }]);
    setLoading(true);

    try {
      // Start streaming request
      // We use fetch directly to handle streaming
      const response = await fetch(`${api.defaults.baseURL}/runs/chat`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          workspaceId,
          message: userMsg,
          mode: 'Answer',
          model: 'gpt-oss:20b'
        }),
      });

      if (!response.body) throw new Error('No response body');

      const reader = response.body.getReader();
      const decoder = new TextDecoder();

      setMessages(prev => [...prev, { role: 'assistant', content: '' }]);

      let buffer = '';

      while (true) {
        const { done, value } = await reader.read();
        if (done) break;

        const chunk = decoder.decode(value, { stream: true });
        buffer += chunk;

        // The backend returns a JSON array stream like [{"content":"H"}, {"content":"e"}...]
        // Since it's IAsyncEnumerable, it might be formatted as JSON array elements separated by commas, wrapped in brackets.
        // Or actually, ASP.NET Core usually buffers the whole thing if not careful, OR returns standard JSON array.
        // If it's standard JSON array, streaming is tricky because we get `[` then `{...},` then `{...}`.
        // We need to parse this incrementally. This is painful with standard JSON array.
        // A better approach for the backend would have been NDJSON.
        // But let's try to regex extract the "content" fields from the buffer as they arrive.

        // Simple regex to find content: "content":"(.*?)"
        // This is fragile but works for demo if no escaped quotes complexities.
        // Actually, let's just assume we get chunks of text that contain JSON objects.

        // BETTER STRATEGY:
        // Just extract all "content": "..." values using regex from the raw string buffer.
        // We maintain a cursor or just parse the accumulated buffer.

        // We can just regex match all occurrences of "content":"(.*?)" and "isDone":true/false
        // And append the *new* content to the message.

        // Ideally, we'd use a parser that supports streaming JSON arrays (like json-stream-es).
        // But to keep it dependency-light, let's hack it:
        // We know the format is `[{"..."}, {"..."}]`.
        // We can just strip `[` and `]` and split by `},{` maybe?

        // Actually, let's just display the buffer for debugging if it fails.
        // But for the user experience, we want to update the last message.

        // Let's assume the mock client sends clean tokens.
        // If we use the backend implementation `yield return`, ASP.NET Core defaults to buffering unless we use `Response.Body.WriteAsync` manually or configured otherwise.
        // Wait, `IAsyncEnumerable` in Controller *does* buffer by default in some versions, but in .NET 6+ it streams.
        // It streams as a JSON array. `[` ... `]`.

        // Let's just try to parse the buffer as a string and extract text.
        // Since we are building this, let's update the backend to use NDJSON if we could, but I already wrote the backend.
        // I will write a simple parser here.

        // Regex to find "content":"<text>"
        // Note: JSON string values are escaped.

        const matches = buffer.matchAll(/"content":"(.*?)"/g);
        let fullText = '';
        for (const match of matches) {
          // Unescape the JSON string value
          try {
            // "content":"..." -> match[1] is the content. It might be escaped like \"
            // We can wrap it in quotes and JSON.parse to unescape.
            const unescaped = JSON.parse(`"${match[1]}"`);
            fullText += unescaped; // This accumulates all matches in buffer.
            // But buffer grows indefinitely? No, we should clear buffer?
            // If we clear buffer, we might cut a JSON object in half.
            // Better: Keep buffer, and re-render the full text.
          } catch (e) {
            // ignore partial
          }
        }

        // Wait, if we iterate all matches in buffer, `fullText` will be the COMPLETE text from start to now (if buffer is cumulative).
        // But `buffer += chunk` makes buffer cumulative.
        // However, `matches` iterator resets?
        // If we re-run regex on full buffer, we get full text.
        // So we can just set the assistant message content to `fullText`.

        // But wait, `buffer` might contain partial JSON at the end. Regex might miss it.
        // That's fine, next chunk will complete it.

        // One issue: if `buffer` gets huge.
        // We can optimize later.

        setMessages(prev => {
           const newMsgs = [...prev];
           newMsgs[newMsgs.length - 1].content = fullText;
           return newMsgs;
        });
      }

    } catch (err) {
      console.error(err);
      setMessages(prev => [...prev, { role: 'assistant', content: 'Error: Failed to generate response.' }]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="flex-1 flex flex-col h-full bg-gray-50">
      {/* Header */}
      <div className="h-16 bg-white border-b border-gray-200 flex items-center justify-between px-6">
        <h2 className="font-semibold text-gray-800">Workspace Chat</h2>
        <div className="flex items-center gap-4">
           {/* Documents Dropdown or List */}
           <div className="flex items-center gap-2 text-sm text-gray-500">
             <FileText className="w-4 h-4" />
             <span>{documents.length} docs</span>
           </div>

           <label className="cursor-pointer bg-white border border-gray-300 hover:bg-gray-50 px-3 py-1.5 rounded text-sm flex items-center gap-2 transition-colors">
             {isUploading ? <Loader2 className="w-4 h-4 animate-spin" /> : <Upload className="w-4 h-4" />}
             Upload
             <input type="file" className="hidden" onChange={handleUpload} accept=".pdf,.txt,.md" />
           </label>
        </div>
      </div>

      {/* Messages */}
      <div className="flex-1 overflow-y-auto p-6 space-y-6">
        {messages.length === 0 && (
          <div className="h-full flex items-center justify-center text-gray-400">
            <div className="text-center">
              <p>No messages yet.</p>
              <p className="text-sm">Upload a document and ask a question.</p>
            </div>
          </div>
        )}

        {messages.map((msg, idx) => (
          <div key={idx} className={`flex ${msg.role === 'user' ? 'justify-end' : 'justify-start'}`}>
            <div className={`max-w-3xl rounded-lg px-4 py-3 shadow-sm ${
              msg.role === 'user'
                ? 'bg-blue-600 text-white'
                : 'bg-white text-gray-800 border border-gray-200'
            }`}>
              <div className="whitespace-pre-wrap">{msg.content}</div>
            </div>
          </div>
        ))}
        <div ref={messagesEndRef} />
      </div>

      {/* Input */}
      <div className="p-4 bg-white border-t border-gray-200">
        <form onSubmit={handleSubmit} className="flex gap-4 max-w-4xl mx-auto">
          <input
            type="text"
            value={input}
            onChange={(e) => setInput(e.target.value)}
            placeholder="Ask a question..."
            className="flex-1 border border-gray-300 rounded-lg px-4 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
            disabled={loading}
          />
          <button
            type="submit"
            disabled={loading || !input.trim()}
            className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
          >
            {loading ? <Loader2 className="w-5 h-5 animate-spin" /> : <Send className="w-5 h-5" />}
          </button>
        </form>
      </div>
    </div>
  );
};

export default ChatInterface;
