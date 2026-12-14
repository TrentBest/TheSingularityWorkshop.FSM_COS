<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ConsumerScopedProviderPreparationTests

**Purpose.** Verifies that FSM_COS binds provider resolution to the actual MicroBundle receiving preparation and enforces host consumer grants without an unscoped fallback.

**Source.** [ConsumerScopedProviderPreparationTests.cs](../../../../tests/FSM_COS.Tests/ConsumerScopedProviderPreparationTests.cs)

## Covered behaviors

| Test | Contract verified |
|---|---|
| `Preparation_context_binds_each_request_to_its_actual_consumer_and_host_grants_are_independent` | Each preparable receives a distinct context while sharing one immutable closure-wide provider snapshot; requester identity is derived from its materialized descriptor and is getter-only; the resolver can grant one consumer and deny another for the same provider; missing provider, owner-version mismatch, and contract-version mismatch are rejected before resolver invocation; preparation order remains deterministic and all preparation precedes loading. |
| `Consumer_scoped_entry_point_rejects_a_missing_host_resolver` | Consumer-scoped composition requires a non-null host resolver and fails closed when it is absent. |

## Evidence limits

These tests use deterministic in-memory MicroBundle fixtures and the MicroBundleDomain development contract. They do not prove invocation-time authorization, provider revocation/expiry/quotas, real external providers, or production host integration.

## Related contracts

- [MicroBundlePreparationContext](../../src/FSM_COS/MicroBundlePreparationContext.md)
- [Consumer-scoped resolver contract](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/IConsumerScopedMicroBundleProviderResolver.cs)
- [Consumer-scoped preparation context](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/IConsumerScopedMicroBundlePreparationContext.cs)
- [Consumer guide](../../../CONSUMING_MICROBUNDLES.md)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
