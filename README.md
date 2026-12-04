# Substation & Feeder Fault Triage (.NET + SQL + AI API)

An operational proof-of-concept demonstrating how an **ASP.NET Core (.NET 8) background worker** and **SQL Server** automate the classification, prioritization, and audit logging of unstructured electrical field inspection notes using an LLM API.

## Problem Solved
Field engineers submit daily substation and feeder inspection logs in free-text format. Manually reviewing hundreds of logs delays urgent responses to critical electrical hazards (such as transformer oil leaks, bushing overheating, or repeated breaker trips).

## Architecture & Tech Stack
* **Backend:** C# / .NET 8 (`IHostedService` background worker, `HttpClientFactory` with retry/fallback handling)
* **Database:** SQL Server (Relational schema, staging tables, triage views, and immutable raw audit logs)
* **AI Integration:** Structured JSON classification via LLM API + PII/location scrubbing prior to outbound calls
* **Lightweight Automation:** Minimal Python ingestion script for loading CSV field exports into SQL staging tables

## How AI Tools Were Used in Development
* **Runtime API:** Classifies raw technician notes into `EquipmentType`, `RiskSeverity` (`Routine`, `Watchlist`, `Critical`), and `RecommendedAction`.
* **Developer Workflow:** AI coding assistants were used to scaffold xUnit edge-case tests, draft repetitive DTOs, and optimize SQL/LINQ queries, with all code manually reviewed for safety and fallback reliability.

## Repository Structure
* `src/SubstationFaultTriage.csproj` – .NET 8 project file
* `src/FaultTriageWorker.cs` – C# service with PII scrubbing, AI API call, and manual-review fallback
* `sql/schema_and_views.sql` – SQL Server tables, indexes, and critical-fault triage views
* `scripts/ingest_logs.py` – Minimal Python script to load daily CSV logs into SQL staging
* `scripts/sample_inspection_logs.csv` – Sample electrical inspection log data for testing
