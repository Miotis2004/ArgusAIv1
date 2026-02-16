# What ArgusAI Actually Is

ArgusAI is a production-grade AI reasoning platform that turns a local large language model (Ollama + `gpt-oss:20b`) into a structured, reliable decision-support system.

It is **not** a chatbot.

It is a controlled AI service layer that:
- Grounds answers in uploaded documents
- Enforces structured outputs
- Validates model responses
- Scores reasoning quality using symbolic rules
- Streams responses in real time
- Logs and monitors every run

Its core purpose is to demonstrate responsible, production-oriented integration of generative AI in a full-stack system.

---

## The Problem ArgusAI Solves

Raw LLM behavior is powerful but inconsistent:
- Hallucinations
- Format drift
- Fabricated citations
- Ignored constraints
- Unstructured output where strict structure is required

ArgusAI solves this by building an engineering control layer around the model. It turns a probabilistic model into a governed application service.

---

## What Users Can Do

## 1) Create Workspaces

A workspace is a scoped project container where users can:
- Upload and manage documents
- Organize conversations
- Run evaluations
- Generate decision artifacts

All activity is namespaced and persisted by workspace.

## 2) Upload Documents

Users can upload PDFs, text files, or pasted content. The platform then:
1. Chunks documents into manageable segments
2. Generates embeddings via Ollama
3. Stores chunks in Postgres with pgvector
4. Indexes vectors for similarity search

This creates a private, searchable knowledge base for grounded reasoning.

## 3) Ask Questions (Grounded Q&A)

For questions like “What risks are identified in these documents?”, ArgusAI:
1. Runs vector similarity retrieval (topK chunk set)
2. Injects only relevant context into the prompt
3. Instructs the model to use provided evidence only
4. Requires citation of chunk IDs
5. Streams response tokens to the UI
6. Validates returned citations
7. Logs run metadata (latency, tokens, model, prompt version)

Output is therefore grounded, source-traceable, and auditable. If evidence is missing, the system is designed to return an explicit insufficient-evidence response instead of guessing.

## 4) Evaluate Arguments (Structured Mode)

Users can submit a claim and supporting evidence (or ask the system to retrieve evidence), and the model must return strict JSON, for example:
- `overallScore`
- `evidenceScore`
- `logicScore`
- `assumptionPenalty`
- `flags`
- `explanation`

After generation:
1. JSON schema validation runs
2. Invalid output triggers up to 2 retries
3. Symbolic scoring rules execute in C#
4. Final evaluation artifact is stored

This mode reframes the model as a reasoning assistant rather than a free-form text generator.

## 5) Generate Decision Memos

Users can request decision memos derived from documents. ArgusAI then:
- Retrieves relevant chunks
- Enforces structured memo sections
- Requires citations
- Validates schema-conformant output
- Logs full execution metadata

This demonstrates enterprise-style structured AI integration.

## 6) Agent Mode (Preview)

Agent mode supports controlled, multi-step workflows:
1. Model proposes a plan
2. Tools are callable only from an allowlisted registry
3. Tool outputs are validated between steps
4. Final response is emitted as a structured artifact

The agent cannot execute arbitrary actions; tool access is explicitly constrained. The design is compatible with MCP/A2A-style orchestration patterns.

---

## What Happens Under the Hood

## The Model Is Not Trusted

ArgusAI assumes the model can:
- Return invalid JSON
- Fabricate citations
- Ignore instructions
- Produce inconsistent outputs

Therefore, reliability is enforced at the platform layer via:
- Schema validation
- Citation verification
- Retry guardrails
- Prompt versioning
- Structured logging and telemetry

The LLM is treated as a reasoning engine, not a source of truth.

## How Reliability Is Enforced

### Citation enforcement
- Factual claims must cite valid chunk IDs
- Citation IDs must exist in the retrieved evidence set
- Fabricated IDs are flagged
- Missing citations trigger retry or warning handling

### Schema enforcement
- Structured tasks must match strict JSON schemas
- Parse/schema failures trigger bounded retries
- Final failure is logged and surfaced clearly

### Controlled retry policy
Retries are limited and only used for defined failure classes:
- Schema violations
- Missing required fields
- Citation non-compliance

### Observability
Each AI run captures:
- Model name
- Prompt version
- Estimated tokens in/out
- Latency
- Retry count
- Citation compliance
- Error category

Tracing spans the end-to-end path:
`Frontend → API → Retrieval → LLM → Post-processing`

---

## Why This Is Production-Ready

ArgusAI demonstrates production readiness through:
- Model abstraction and separation of concerns
- Strict input/output contracts
- Structured schema enforcement
- Guarded retries and fallback behavior
- Real-time streaming architecture
- CI/CD pipeline readiness
- Telemetry, logging, and alerting support
- Clear layering across Core, Infrastructure, and API

This mirrors practical enterprise AI system patterns.

---

## What Makes ArgusAI Technically Strong

It showcases:
- Full-stack implementation (React + C#/.NET)
- Serverless ingestion workflows (Azure Functions)
- Vector retrieval with pgvector
- Real-time streaming UX
- Guarded LLM orchestration
- Hybrid symbolic + LLM reasoning
- Observability and operations discipline
- DevOps deployment readiness

In short, it demonstrates both AI integration and operational engineering maturity.

---

## One-Sentence Description

ArgusAI is a production-grade AI reasoning platform that transforms a local LLM into a structured, traceable, and reliable decision-support system through retrieval grounding, schema enforcement, and symbolic validation.
