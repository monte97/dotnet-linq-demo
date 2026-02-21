# LINQ Deep Dive — Demo Repository

Repository demo per la serie **LINQ Deep Dive** su [montelli.dev](https://montelli.dev).

Dominio: piattaforma di gestione flotta e assegnamento consegne.

## Struttura

```
src/
├── LinqDeepDive.Domain/         # Modelli + seed data (Bogus)
├── LinqDeepDive.Demo/           # Console app — errori before/after
├── LinqDeepDive.Benchmarks/     # BenchmarkDotNet
└── LinqDeepDive.Tracing/        # OpenTelemetry + Grafana LGTM
```

## Prerequisiti

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://docs.docker.com/get-docker/) (solo per il progetto Tracing)

## Quick Start

### Demo interattiva (errori comuni)

```bash
dotnet run --project src/LinqDeepDive.Demo
```

Seleziona la dimensione del dataset e la demo da eseguire. Ogni errore mostra il confronto before/after con tempi misurati.

### Benchmarks

```bash
# Tutti i benchmark
dotnet run -c Release --project src/LinqDeepDive.Benchmarks -- --filter *

# Singolo benchmark
dotnet run -c Release --project src/LinqDeepDive.Benchmarks -- --filter *ListVsHashSet*
```

### Tracing con Grafana LGTM

```bash
# Avvia lo stack LGTM (Grafana + Tempo + Loki + Mimir)
docker compose up -d

# Esegui le demo traced
dotnet run --project src/LinqDeepDive.Tracing

# Apri Grafana UI → Explore → Tempo
# http://localhost:3000
```

## Errori analizzati

| # | Errore | Before | After |
|---|--------|--------|-------|
| 1 | `List.Contains()` in loop | O(N×M) scansione lineare | `HashSet.Contains()` O(1) lookup |
| 2 | Scansione ripetuta per gruppo | O(Zone×Consegne) | `GroupBy` + `ToDictionary` singola scansione |
| 3 | Triplo nesting V×D×R | Esplosione combinatoria | Pre-indicizzazione con `ToLookup` |
| 4 | Allocazioni e mancato early exit | `ToList()` intermedi, `Count() > 0` | Pipeline lazy, `Any()`, `MaxBy()` |

## Serie di articoli

<!-- Link da aggiornare dopo la pubblicazione -->
1. **Articolo 1** — I 4 errori LINQ che tutti commettono
2. **Articolo 2** — Benchmark: quanto costano davvero?
3. **Articolo 3** — Deferred execution e l'execution model
4. **Articolo 4** — Osservare LINQ con OpenTelemetry e Grafana Tempo

## Licenza

MIT
