<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Host Integration Boundary: WebPage

FSM_COS is a platform-neutral composition library. It does not ship a WebPage-specific catalog, Blazor adapter, application lifecycle manager, or rendering component. A WebPage host can consume FSM_COS by implementing the host-owned catalog/configuration contracts and deciding how to use the resulting `RuntimeAssembly`. FSM_Execution is the Workshop workflow-execution owner; its current `WorkflowDefinition` contract is not yet adapted to `RuntimeAssembly`.

## Responsibility boundary

- **FSM_Execution** — owns workflow execution and retained workflow lifecycle for its own contract; a RuntimeAssembly adapter is not implemented yet.\n- **WebPage / host** — owns platform lifecycle, user interface, routing, permissions, capability registration, and presentation.
- **Catalog / resolver** — locates and returns the MicroBundle instances requested by identity and version.
- **Configuration source** — optionally supplies per-bundle configuration.
- **FSM_COS** — validates the request and dependency closure, loads dependencies before dependents, runs bounded arbitration, and returns a `RuntimeAssembly` only after convergence.
- **MicroBundleDomain** — defines the MicroBundle contract and the domain behavior of each bundle.

FSM_COS does not discover artifacts by itself. A host-supplied `IMicroBundleCatalog` is the resolution boundary; the package contains no built-in Warehouse-backed or WebPage-specific resolver.

## Host integration sequence

1. Implement `IMicroBundleCatalog` for the host's source of MicroBundles.
2. Construct a `RuntimeManifest` with the requested root identities and versions.
3. Supply an optional `IMicroBundleConfigurationSource` when the host has external configuration.
4. Call `FsmCos.Execute`.
5. Hand the returned `RuntimeAssembly` to the supported execution integration when one exists; until then, the host owns any application-specific consumption. Presentation and platform lifecycle remain host responsibilities.

The [minimal consumer sample](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/samples/FSM_COS.MinimalConsumer/Program.cs) demonstrates the current dependency-first composition path with an in-memory catalog. It is a source-repository sample, not a built-in WebPage integration.

## Package dependencies

The source candidate `0.1.0-alpha.7` targets .NET 10 and declares direct dependencies on FSM_API 1.0.13, MicroBundleDomain 1.0.1, and FSM_UserIO 0.1.0-alpha.1. FSM_UserIO supplies the optional `SemanticIntent` value exposed by `RuntimeManifest` and carried to `RuntimeAssembly`; consumers must restore that dependency even when they do not supply an intent.

A source project's declared version does not prove that the same version is published. Check the [NuGet package page](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_COS) before selecting a package version.

## Current limits

The current kernel performs synchronous composition. It does not perform repository localization, verify artifact content hashes, continue loading in the background, promote deferred bundles into an already-running assembly, refresh a running manifest, replace bundle generations, or manage host lifecycle and retirement.

These limits apply to FSM_COS itself. A host may implement additional behavior around the returned assembly, but must define and test that behavior as a host-owned contract rather than assuming FSM_COS supplies it.

---

## 🔗 Resources & Support

- [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) · [FSM_API](https://github.com/TrentBest/FSM_API) · [FSM_Serialization](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization) · [WebPage](https://github.com/TrentBest/WebPage)
- [GitHub](https://github.com/TrentBest) · [Coder Legion](https://coderlegion.com/) · [Profile](https://coderlegion.com/user/The%2BSingularity%2BWorkshop) · [Patreon](https://www.patreon.com/c/TheSingularityWorkshop) · [PayPal](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
