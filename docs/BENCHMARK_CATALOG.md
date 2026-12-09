![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# FSM_COS Benchmark Catalog

**Status: initial executable catalog; no performance conclusions have been established.** This catalog names stable benchmark definitions and defines the identity/evidence contract for every execution. It is separate from the package runtime and from unit-test correctness assertions.

## Identity rules

- Definition ID answers what is being measured and is permanent: COS-<FAMILY>-<NNN>.
- Run ID answers which invocation produced this evidence and must be unique. The harness writes BenchmarkDotNet.Artifacts/BenchmarkRunIdentity.txt on every invocation. CI labels runs COSRUN-<workflow-run-id>-<attempt>-<commit-prefix>; local runs include a UTC timestamp and random suffix.
- A new semantic operation or materially changed workload receives a new definition ID. Do not reuse or renumber retired IDs. Keep retired entries here with their retirement reason.
- A run is not identified by its timestamp alone. Preserve the run ID with the commit SHA, runtime, OS, architecture, processor count, benchmark tool version, parameters, build configuration and raw BenchmarkDotNet artifacts.
- A definition ID is embedded in the benchmark method name and BenchmarkDotNet description so results remain searchable if display names or source paths change.

## Implemented benchmark definitions

| Stable ID | Benchmark operation | Measurement boundary | Workload parameters |
|---|---|---|---|
| COS-ARB-001 | Compose bundles with one changing arbitration round | Full FsmCos.Execute with one arbitration round that changes bundle state before convergence | 1, 10, 100, 1,000 bundles |
| COS-CMP-001 | Execute empty manifest | Full empty-manifest composition and returned RuntimeAssembly | Empty |
| COS-CMP-002 | Compose independent roots | Full composition of independent root bundles; catalog, bundles, and manifest are prepared in global setup | 1, 10, 100, 1,000 roots |
| COS-CMP-003 | Compose dependency chain | Full composition of one requested root with a linear dependency chain | 1, 10, 100 bundles |
| COS-CMP-004 | Compose roots with shared dependency | Full composition of multiple requested roots that share one dependency | 1, 10, 100, 1,000 roots |
| COS-CFG-001 | Compose roots with external configuration | Full composition with configuration bytes supplied by the configured source | 1, 10, 100, 1,000 roots |
| COS-ERR-001 | TryExecute unresolved root | Non-throwing composition API for a missing requested root; expected failure result is returned | One missing root |
| COS-MAN-001 | Build roots and construct runtime manifest | Allocate root entries and construct a RuntimeManifest inside the timed method | 1, 10, 100, 1,000 roots |
| COS-MAN-002 | Construct runtime manifest from prepared roots | Construct a RuntimeManifest from root entries prepared in global setup; isolates constructor cost | 1, 10, 100, 1,000 roots |
| COS-ASM-001 | Lookup existing bundle by ID | Lookup an existing bundle in a prepared RuntimeAssembly | 1, 10, 100, 1,000 bundles |
| COS-ASM-002 | Lookup missing bundle by ID | Lookup a missing bundle in a prepared RuntimeAssembly | 1, 10, 100, 1,000 bundles |
| COS-ASM-003 | Typed lookup existing bundle by ID | Typed lookup of an existing bundle in a prepared RuntimeAssembly | 1, 10, 100, 1,000 bundles |
| COS-ASM-004 | Typed lookup missing bundle by ID | Typed lookup of a missing bundle in a prepared RuntimeAssembly | 1, 10, 100, 1,000 bundles |
| COS-ASM-005 | Lookup first bundle by type | Type-based lookup in a prepared RuntimeAssembly | 1, 10, 100, 1,000 bundles |
| COS-REG-001 | Register one experience in empty registry | Construct a fresh RuntimeExperienceRegistry and register one precomposed RuntimeAssembly; registry construction is included | One case; no parameter |
| COS-REG-002 | Lookup existing experience | Lookup an existing runtime identity in a prepared registry | 1, 10, 100, 1,000 experiences |
| COS-REG-003 | Activate existing experience | Change selected runtime identity in a prepared registry | 1, 10, 100, 1,000 experiences |
| COS-REG-004 | Snapshot registered experiences | Create the immutable membership snapshot from a prepared registry | 1, 10, 100, 1,000 experiences |
| COS-LOAD-001 | Construct runtime load plan | Construct the Published-state tracker from valid pinned entries and a prepared schedule | 1, 10, 100, 1,000 entries |
| COS-LOAD-002 | Lookup published bundle state | Read one entry's Published state from a prepared plan | 1, 10, 100, 1,000 entries |
| COS-LOAD-003 | Re-mark localized bundle (idempotent) | Reapply the Localized transition to a prepared plan | 1, 10, 100, 1,000 entries |
| COS-LOAD-004 | Lookup loaded bundle state | Read one entry's Loaded state from a prepared plan | 1, 10, 100, 1,000 entries |
| COS-LOAD-005 | Evaluate eligible promotions | Evaluate localized entries against a prepared dependency schedule and deterministic evaluator | 1, 10, 100, 1,000 entries |
| COS-LOAD-006 | Construct plan and mark bundle loaded | Construct a fresh plan, localize the terminal independent entry, then mark it loaded | 1, 10, 100, 1,000 entries |
| COS-SCH-001 | Construct dependency schedule | Construct the validated dependency graph from prepared entries and edges | 1, 10, 100, 1,000 entries |
| COS-SCH-002 | Query dependencies of middle entry | Read the prerequisite list for the middle entry in a prepared chain | 1, 10, 100, 1,000 entries |
| COS-SCH-003 | Check dependency readiness | Check readiness of the first chain entry using a deterministic loaded-state predicate | 1, 10, 100, 1,000 entries |
| COS-SCH-004 | Enumerate independent entries | Read the independent-entry projection from a prepared chain | 1, 10, 100, 1,000 entries |
| COS-SCH-005 | Query dependencies for missing bundle | Query a bundle ID absent from the prepared schedule | 1, 10, 100, 1,000 entries |
| COS-SCH-006 | Check readiness of independent bundle | Check readiness of the terminal independent entry | 1, 10, 100, 1,000 entries |
| COS-VAL-001 | Validate staged manifest and schedule | Validate pinned staged entries, dependency schedule, and root parity | 1, 10, 100, 1,000 entries |
| COS-VAL-002 | Validate manifest without staged metadata | Exercise the no-staged-metadata validation path | 1, 10, 100, 1,000 roots |

The implemented catalog currently contains 32 stable definitions across composition, arbitration, configuration, failure, manifest construction, assembly lookup, registry operations, load-plan state, dependency scheduling, and staged-manifest validation. Parameterized invocations are distinct measurements but do not receive new definition IDs.

All timed methods return their result to BenchmarkDotNet to prevent dead-code elimination. MemoryDiagnoser records managed allocation and GC data. ShortRunJob is the initial CI-friendly sampling profile, not a final publication-quality protocol. Re-run any apparent regression with a longer, controlled job before making a performance claim.
## Planned coverage queue

Add each item as a separately named definition only after its workload contract and equivalence checks are explicit.

| Family | Planned coverage |
|---|---|
| COS-MAN | Empty-manifest and bounded-input boundary cases; snapshot and immutable-input cost beyond the current root-construction benchmarks |
| COS-CAT | Catalog lookup success/miss, version match/mismatch, dictionary scale and lookup counts |
| COS-DEP | Wide dependency fan-out, multiple roots, deep chains, shared dependency closure, duplicate roots, duplicate/conflicting versions |
| COS-LOAD | Real host-reported localization/load transitions, load callback cost, configuration retrieval/copy and payload size; current COS-LOAD definitions measure plan-state bookkeeping only |
| COS-ARB | Multi-round convergence, near-limit convergence and non-convergence/failure reporting; current COS-ARB-001 covers one changing round |
| COS-ERR | Request validation, dependency missing, invalid graph/cycle, load failure and rollback/compensation paths |
| COS-RES | Resource bounds, configuration byte bounds, large manifest/dependency inputs |
| COS-E2E | Direct workload versus equivalent MicroBundle composition; startup/composition separated from steady-state execution and teardown |
| COS-CON | Concurrency only where a real concurrent host workload exists; FSM_COS composition itself is not assumed thread-safe |
| COS-MEM | Allocation and GC pressure across repeated independent composition runs |

## Benchmark integrity checkpoint

The first captured full-suite run, [workflow #48233851065](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48233851065) at commit `4568223abc0574a2883b2aeb467a9785dc377209`, enumerated 121 parameterized cases. Inspection of its retained raw BenchmarkDotNet logs found that 56 cases across COS-LOAD, COS-SCH, and COS-VAL failed during global setup: their fixture content hashes used a prefixed/non-hex string rather than the 64-hex form required by `MicroBundleReference`. BenchmarkDotNet emitted `NA` rows while the workflow still reported success. Those 56 measurements are invalid and the run is not a complete suite baseline.

The fixture now derives deterministic 64-hex SHA-256 values through `BenchmarkIdentities.ContentHashFor`. The benchmark workflow now fails if fewer than 14 result reports or 118 cases are produced, or if any CSV case has a missing/NA/NaN mean. COS-REG-001 was also separated from the parameterized registry benchmark class so the same empty-registry operation is measured once rather than repeated under irrelevant ExperienceCount parameters. Corrected full-suite run [#48254874063](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48254874063) passed at exact head `efd7285492527f8f1329185c923b6e1386cb928a`: the integrity step validated 118 measured cases across 14 CSV reports, with no missing/NA/NaN means, and retained raw evidence artifact [16261029947](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48254874063/artifacts/16261029947). This establishes complete measurement coverage for that benchmark revision, not a stable performance baseline or a regression threshold. A follow-up run [#48257266232](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48257266232) is running against the later code checkpoint that adds the mandatory materializer-verified digest guard.

## Evidence and comparison rules

1. Do not compare unlike workloads or call composition cost per-tick overhead. FSM_COS composes a runtime; the host owns the steady-state update loop.
2. Keep setup, catalog creation, bundle creation and manifest creation outside composition measurements unless a benchmark explicitly names them as part of the measured operation.
3. Preserve raw CSV/Markdown/HTML and environment evidence; never overwrite previous evidence as if it were the same execution.
4. Record whether the benchmark uses the current FSM_COS source commit and which dependency lane it uses. A passing run does not itself prove performance stability.
5. Initially collect evidence without failing builds on noisy timing thresholds. Add CiAi regression policy only after stable baselines, variance rules and runner consistency are established.
6. No result, speedup, complexity claim or baseline is asserted until the suite has actually run and raw artifacts have been inspected.

## Run locally

From the repository root:

```sh
dotnet restore benchmarks/FSM_COS.Benchmarks/FSM_COS.Benchmarks.slnx
dotnet run --project benchmarks/FSM_COS.Benchmarks/FSM_COS.Benchmarks.csproj --configuration Release -- --filter '*COS_*'
```

The workflow retains BenchmarkDotNet.Artifacts/**, the run identity file and runner environment report as a uniquely named artifact. The project is intentionally excluded from the package solution and package contents.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
