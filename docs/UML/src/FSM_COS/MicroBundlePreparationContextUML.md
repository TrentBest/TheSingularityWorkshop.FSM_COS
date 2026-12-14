<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# MicroBundlePreparationContext — UML neighborhood

**Evidence class:** source-checked adapter structure and authored resolution flow. **Target:** `TheSingularityWorkshop.FSM_COS.MicroBundlePreparationContext` and `ConsumerScopedMicroBundlePreparationContext`. **Source revision:** `development`; manually maintained.

```mermaid
flowchart TB
    Bundle["IMicroBundlePreparable"]
    Contract["Domain IMicroBundlePreparationContext"]
    ScopedContract["IConsumerScopedMicroBundlePreparationContext"]
    Legacy["MicroBundlePreparationContext"]
    Scoped["ConsumerScopedMicroBundlePreparationContext"]
    Closure["Resolved MicroBundle dependency closure"]
    LegacyResolver["Compatibility IMicroBundleProviderResolver"]
    ScopedResolver["Host IConsumerScopedMicroBundleProviderResolver"]
    Requester["Host-derived MicroBundleRequesterReference"]
    Declarations["Version-pinned provider snapshot"]
    Handle["Typed provider handle"]
    Bundle -->|"Prepare(context)"| Contract
    Legacy -.->|"implements"| Contract
    Scoped -.->|"implements"| ScopedContract
    ScopedContract -.->|"extends"| Contract
    Closure -->|"closure snapshot"| Legacy
    Closure -->|"closure snapshot"| Scoped
    Legacy -->|"Providers"| Declarations
    Scoped -->|"Providers"| Declarations
    Scoped -->|"Requester"| Requester
    Legacy -->|"compatibility lookup"| LegacyResolver
    Scoped -->|"requester + exact reference"| ScopedResolver
    LegacyResolver -->|"typed resolution"| Handle
    ScopedResolver -->|"grant-checked typed resolution"| Handle
```

## Resolution sequence

```mermaid
sequenceDiagram
    participant Fsm as FsmCos
    participant Bundle as Preparable MicroBundle
    participant Context as ConsumerScoped Context
    participant Resolver as Host consumer-scoped resolver
    Fsm->>Fsm: resolve and validate complete dependency closure
    loop each preparable bundle, ascending ID
        Fsm->>Context: create distinct context from current materialized bundle
        Note over Fsm,Context: Requester = bundle.Id + bundle.Descriptor.Version
        Fsm->>Bundle: Prepare(context)
        Bundle->>Context: inspect closure-wide Providers
        Bundle->>Context: TryGetProvider<T>(exact reference)
        Context->>Context: validate provider owner/version/declaration
        alt exact declaration
            Context->>Resolver: TryResolve<T>(Requester, reference)
            Resolver-->>Context: granted handle or denied
        else invalid / undeclared
            Context-->>Bundle: false + null; resolver not called
        end
    end
    Note over Fsm: Only after all preparation callbacks complete does Load begin
```

## Limits

The compatibility resolver cannot express consumer-specific grants. Consumer-scoped mode does not fall back to it. A returned handle is not perpetual invocation authorization: providers/hosts still own invocation-time revocation, expiry, quotas, and operation policy. This adapter does not define GUI rendering, provider execution, or execution lifecycle.

See [source companion](MicroBundlePreparationContext.md), [composition sequence](../../SequenceDiagrams/FsmCos-Execute.md), and [typed provider integration](../../../CONSUMING_MICROBUNDLES.md).

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
