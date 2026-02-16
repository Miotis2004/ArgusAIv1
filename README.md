# ArgusAI - Production-Ready AI Reasoning Platform

ArgusAI is a full-stack AI application integrating a local LLM (Ollama) with a robust .NET backend and React frontend.

## Prerequisites

- **Docker Desktop** (or Engine + Compose)
- **Node.js** (v18+)
- **.NET 8 SDK** (if running locally without Docker)
- **Ollama** (Running locally on port 11434 if not using Dockerized Ollama)

## Quick Start (Docker)

1.  **Clone the repository**
2.  **Start the services:**
    ```bash
    docker-compose up -d --build
    ```
    This starts:
    - **Argus.Api** (http://localhost:5000)
    - **Postgres (pgvector)** (localhost:5432)
    - **Ollama** (localhost:11434)

3.  **Pull the LLM model:**
    ```bash
    docker exec -it argusai-ollama-1 ollama pull gpt-oss:20b
    # Or pull 'llama3' if gpt-oss:20b is not available/too large
    ```

4.  **Run the Frontend:**
    ```bash
    cd src/argus-web
    npm install
    npm run dev
    ```
    Access the UI at `http://localhost:5173`.

## Manual Setup (Without Docker Compose)

### 1. Database
Run a Postgres container with pgvector:
```bash
docker run --name pgvector -e POSTGRES_PASSWORD=password -p 5432:5432 -d ankane/pgvector
```

### 2. Backend
```bash
cd src/Argus.Api
dotnet run
```
The API will be available at `http://localhost:5272` (or configured port). Update `src/argus-web/.env` if needed.

### 3. Azure Functions (Ingestion)
```bash
cd src/Argus.IngestionFn
func start
```

### 4. Frontend
```bash
cd src/argus-web
npm run dev
```

## Architecture

- **Backend:** ASP.NET Core 8 Web API
- **Database:** PostgreSQL + pgvector
- **AI Engine:** Ollama (streaming + embeddings)
- **Frontend:** React + TypeScript + Tailwind CSS
- **Background Jobs:** Azure Functions (Queue Trigger)

## License
MIT
