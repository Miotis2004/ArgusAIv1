# ArgusAI Production Strategy

This document converts the vision in `README.md` into an actionable production delivery plan.

## 1) Production Goals & SLOs

### Primary goals
- Deliver reliable, grounded AI responses with citation integrity.
- Keep latency predictable despite local-model variability.
- Make failures observable and recoverable.
- Ship safely using staged rollouts and automated quality gates.

### Initial SLO targets (first production phase)
- **Availability:** 99.9% monthly for API endpoints.
- **P95 response latency:**
  - `answer` mode: <= 6s for first token, <= 20s completion.
  - `evaluate`/`memo` mode: <= 15s completion.
- **Citation compliance:** >= 98% of grounded responses include valid citations.
- **Schema compliance:** >= 99% valid JSON for `evaluate` and `memo` after retries.
- **Error budget guardrail:** halt high-risk releases if 7-day burn rate exceeds target.

---

## 2) Reference Production Architecture

### Runtime topology
- **Frontend:** Azure Static Web Apps (React + TypeScript).
- **API:** Azure Container Apps hosting ASP.NET Core API.
- **Ingestion:** Azure Functions for async chunking/embedding workflows.
- **Data plane:** Managed Postgres + pgvector.
- **Model runtime:**
  - Phase 1: dedicated Ollama node pool for `gpt-oss:20b`.
  - Phase 2: pluggable second provider via `ILLMClient` abstraction for failover.

### Networking & trust boundaries
- Private networking between API, Functions, Postgres, and Ollama nodes.
- Public edge only at frontend and API gateway.
- All service-to-service auth via managed identity or workload identity.

### Scalability model
- API and Functions autoscale on CPU + request concurrency.
- Ollama pool scales independently using queue depth + token throughput metrics.
- Postgres uses connection pooling and read-replica strategy (if analytics load increases).

---

## 3) Release Plan (Phased)

### Phase A: Production foundation (2–3 weeks)
- Infrastructure as code for all core resources.
- Secrets management in Key Vault.
- Baseline OTel traces, logs, and metrics dashboards.
- CI quality gates: lint, tests, SAST, dependency scan, container scan.

### Phase B: Reliability hardening (2–4 weeks)
- Enforce citation and schema checks as blocking post-processors.
- Add run-level idempotency keys and retry classification.
- Introduce canary release strategy for API deployments.
- Build automated regression set for prompt/output quality.

### Phase C: Performance & scale (2–3 weeks)
- Load test `answer` streaming and ingestion pipelines.
- Tune retrieval topK, chunk size, and prompt template token budget.
- Add backpressure/queueing controls for model overload.
- Optimize Postgres vector indexes and vacuum/analyze schedules.

### Phase D: Security and compliance maturity (ongoing)
- Threat modeling and penetration test cycle.
- Data retention policies for runs/messages/citations.
- PII redaction in logs and prompt payloads.
- Formal incident response runbooks and on-call playbooks.

---

## 4) CI/CD Strategy

### Branch and environment model
- `main` -> production.
- `develop` -> integration environment.
- Short-lived feature branches with required PR checks.

### Pipeline stages
1. **Build & test** (frontend/backend/functions).
2. **Security scans** (SAST, dependency, IaC, image).
3. **Package artifacts** (container images + build outputs).
4. **Deploy to staging** with smoke tests.
5. **Canary deploy to production** (5% -> 25% -> 100%).
6. **Post-deploy verification** using SLO/error gates.

### Release safety controls
- Automatic rollback on error-rate or latency threshold breach.
- Feature flags for AI mode toggles (`agent`, `memo`, etc.).
- Database migration strategy: expand/migrate/contract only.

---

## 5) Data & Retrieval Strategy

### Ingestion and embeddings
- Azure Function performs deterministic chunking with versioned chunk policy.
- Persist embedding metadata: model, dimensions, chunk version, timestamp.
- Re-embedding jobs triggered when embedding model or chunk policy changes.

### Retrieval quality controls
- Maintain per-workspace retrieval constraints.
- Validate citations against retrieved chunk IDs before finalization.
- Add periodic offline evaluation set for retrieval precision@k and citation correctness.

### Database operations
- Use pgvector index strategy matched to dataset size and recall needs.
- Define maintenance windows for reindex/vacuum/analyze.
- Enable PITR backups and quarterly restore drills.

---

## 6) LLM Runtime Strategy

### Model operations
- Isolate model-serving nodes from API nodes.
- Warm model instances and monitor cold-start frequency.
- Enforce per-mode token budgets and timeout caps.

### Guardrail execution path
1. Retrieve evidence.
2. Generate candidate response.
3. Validate schema/citations.
4. Retry under constrained policy.
5. Return controlled fallback if validation still fails.

### Provider abstraction roadmap
- Keep all model calls through `ILLMClient`.
- Implement provider health scoring to route traffic.
- Add secondary provider for DR/failover without changing business logic.

---

## 7) Observability, Alerting, and Incident Response

### Golden signals and KPIs
- Request rate, error rate, latency, saturation.
- LLM-specific: retries, invalid JSON rate, citation compliance, token throughput.
- Product KPIs: completion rate by mode, user-perceived latency, ingestion turnaround.

### Dashboards
- Executive dashboard (SLO and reliability).
- Service dashboard (API/Function/Ollama/Postgres).
- AI quality dashboard (schema/citation/score distributions).

### Alerting policy
- Page on sustained SLO burn or API availability incidents.
- Ticket on non-critical drift (e.g., citation compliance trend degradation).
- Alert tuning every sprint to reduce noise.

### Incident handling
- Severity matrix (SEV1–SEV4).
- Mandatory postmortems for SEV1/SEV2 with corrective actions.
- Runbooks for: Ollama unavailable, Postgres degradation, malformed output spikes.

---

## 8) Security Strategy

### Identity and secrets
- Managed identity everywhere possible.
- Key Vault-backed secret rotation (DB creds, API keys, signing keys).
- No secrets in source control or CI logs.

### Application security
- Input validation + size limits at API boundary.
- Rate limiting per tenant/workspace.
- Strict CORS and CSP on frontend.
- Dependency patch cadence and CVE SLA.

### Data governance
- Encrypt at rest and in transit.
- Define retention and deletion workflows for user content.
- Audit trail for prompt/template/version changes.

---

## 9) Cost & Capacity Plan

### Cost drivers
- LLM inference compute.
- Postgres storage/IO.
- Telemetry ingestion.

### Cost controls
- Token budget per request/mode.
- Prompt compression and chunk-size optimization.
- Tiered logging verbosity (debug in lower envs, sampled in prod).
- Scheduled performance-cost review every two weeks.

---

## 10) 90-Day Execution Checklist

### Days 0–30
- Deploy baseline staging + prod infra.
- Implement CI/CD with policy gates and canary support.
- Stand up observability dashboards and critical alerts.

### Days 31–60
- Run reliability sprint (citation/schema compliance hardening).
- Execute load and chaos tests.
- Complete backup/restore and failover rehearsal.

### Days 61–90
- Launch controlled production traffic ramp.
- Track SLOs and optimize latency/token costs.
- Publish operational readiness review and next-quarter roadmap.

---

## Definition of Production Readiness

ArgusAI is production-ready when all of the following are true:
- SLOs are met for 2 consecutive weeks.
- Canary and rollback mechanisms are proven in live drills.
- Citation/schema guardrails are enforced with measurable compliance.
- On-call runbooks, alert tuning, and incident workflows are active.
- Disaster recovery restore test has passed.
