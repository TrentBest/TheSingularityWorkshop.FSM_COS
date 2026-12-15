<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Composition Outcomes and Failure Diagnostics

FSM_COS exposes two composition styles. Execute keeps the existing exception-based contract. TryExecute returns a RuntimeCompositionResult so a host can report failures without parsing exception messages.

## 01 — What does a composition outcome report?

### Inspecting a result

    RuntimeCompositionResult result = cos.TryExecute(manifest);
    if (result.Succeeded)
    {
        RuntimeAssembly assembly = result.Assembly!;
        // Hand the successfully composed runtime to the host.
    }
    else
    {
        Console.Error.WriteLine($"Composition stopped during {result.FailurePhase}.");
        Console.Error.WriteLine(result.Exception?.Message);
    }

A successful result contains an assembly and no failure details. A failed result contains the phase active when composition stopped and the original exception. The exception type, message, and inner details remain available.

### Failure phases

The table is ordered by the actual composition pipeline. `RuntimeCompositionPhase` retains explicit numeric values as stable public identifiers; those integers are not execution-order ranks (so `ProviderPreparation` remains value `4` even though it runs before `BundleLoading`). The regression test `Runtime_composition_phase_values_remain_stable_public_identifiers` protects those values.

| Phase | What was happening | Typical causes |
|---|---|---|
| RequestValidation | Checking manifest roots and published planning metadata | Invalid manifest, conflicting requested versions, malformed plan metadata, input limits |
| DependencyResolution | Resolving roots and validating the reachable dependency graph | Missing bundle, identity/version mismatch, invalid dependency declaration, cycle, graph limit, schedule mismatch |
| ProviderPreparation | Resolving exact typed provider handles and invoking optional preparation callbacks | Provider resolution failure, undeclared or version-mismatched provider, exception from `IMicroBundlePreparable.Prepare` |
| BundleLoading | Obtaining configuration and calling bundle load methods | Configuration-source failure, configuration limit, exception from bundle loading |
| Arbitration | Reconciling loaded bundles until a round reports no changes | Arbitration callback failure or failure to converge within the configured bound |

The phase tells the host where composition stopped; it does not guarantee a root-cause category. Catalogs and bundle callbacks can throw their own exception types, which TryExecute preserves.

## 02 — Why are failures phase-aware?

### Side-effect boundary

FSM_COS validates the complete reachable dependency graph, then runs optional provider preparation before bundle loading begins. Preparation is intended for validation and typed-handle acquisition, not irreversible effects. Once loading starts, bundle code and host-supplied callbacks can produce side effects. A failed result does not guarantee those effects are undone. If a bundle implements `IMicroBundleRollback`, FSM_COS attempts compensation in reverse load-attempt order after a load or arbitration failure. A failure during arbitration can still leave irreversible external effects.

The result is diagnostic information, not a transaction or sandbox. Compensation is opt-in and best-effort, not atomic rollback.

## 03 — How are failed compositions handled?

### Failure compensation

During load or arbitration failure, FSM_COS invokes `IMicroBundleRollback.RollbackLoad` for attempted bundles that implement the optional contract, in reverse attempt order. This includes a bundle whose `Load` itself threw, because it may have created partial side effects. This is best-effort compensation, not a transaction: bundles that do not implement the optional contract cannot be undone, and arbitrary external effects may be irreversible. If compensation callbacks fail, `Execute` throws an `AggregateException` containing the original composition failure first and then compensation failures; `TryExecute` returns that aggregate as its exception.

### Compatibility

TryExecute is additive. Existing callers can continue to use Execute and retain its exception behavior. Both methods share the same composition pipeline and resource limits.

See [Architecture](ARCHITECTURE.md), [Runtime Boundary](RUNTIME_BOUNDARY.md), [Arbitration and Convergence](ARBITRATION.md), and [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md) for the wider domain.

---

## 04 — See it in a minute

Inspect failure-focused cases in [FsmCosTests.cs](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/tests/FSM_COS.Tests/FsmCosTests.cs). The test suite is evidence for the checked cases, not a promise that every external side effect can be undone.

## 05 — Choose your next step

- [Architecture](ARCHITECTURE.md) — the complete composition flow.
- [RuntimeAssembly](RUNTIME_ASSEMBLY.md) — the success/failure handoff boundary.
- [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md) — consumer setup and troubleshooting.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
