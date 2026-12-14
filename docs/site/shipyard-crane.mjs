import { evaluateCompositionScenario } from "./composition-scenarios.mjs";

const STAGES = Object.freeze([
  Object.freeze({ id: "order", title: "01 · Work order", detail: "The host's RuntimeManifest declares requested roots and versions." }),
  Object.freeze({ id: "inventory", title: "02 · Cargo inventory", detail: "The host-supplied catalog is the available capability inventory." }),
  Object.freeze({ id: "rigging", title: "03 · Dependency rigging", detail: "Resolve the complete dependency closure before any load begins." }),
  Object.freeze({ id: "inspection", title: "04 · Inspection gantry", detail: "Validate identity, versions, relationships, cycles and resource bounds." }),
  Object.freeze({ id: "provider-preparation", title: "05 · Provider checkpoint", detail: "Optional typed-provider preparation uses a distinct context and host-derived requester identity for each preparable bundle." }),
  Object.freeze({ id: "lift", title: "06 · Crane sequence", detail: "Load each prerequisite before the capability that depends on it." }),
  Object.freeze({ id: "reconcile", title: "07 · Reconciliation", detail: "Run bounded arbitration; convergence must occur within the configured limit." }),
  Object.freeze({ id: "commission", title: "08 · Commissioned assembly", detail: "A successful composition returns a RuntimeAssembly to its requesting host." }),
  Object.freeze({ id: "handoff", title: "09 · Outbound handoff", detail: "The host owns the next step. This exhibit does not start FSM_Execution or launch an application." })
]);

export function buildShipyardSequence(scenarioId) {
  const result = evaluateCompositionScenario(scenarioId);
  const failed = result.outcome !== "succeeded";
  const hasLoadPlan = result.loadOrder.length > 0;
  const stages = STAGES.map(stage => {
    let state = "ready";
    let evidence = stage.detail;
    switch (stage.id) {
      case "order":
        evidence = `${result.roots.length} requested root(s) in the fixture work order.`;
        break;
      case "inventory":
        evidence = result.loadOrder.length
          ? `Host catalog supplied the fixture entries; ${result.loadOrder.length} capability entries resolved into the load plan.`
          : "Host catalog supplied the fixture, but dependency closure did not resolve into a load plan.";
        break;
      case "rigging":
        state = ["missing-root", "missing-dependency", "dependency-cycle", "version-mismatch", "invalid-manifest"].includes(result.outcome) ? "blocked" : "complete";
        evidence = result.outcome === "succeeded" || result.outcome === "arbitration-exhausted"
          ? `${result.loadOrder.length} bundle(s) in the resolved dependency closure.`
          : result.explanation;
        break;
      case "inspection":
        state = failed && !hasLoadPlan ? "blocked" : "complete";
        evidence = failed && !hasLoadPlan ? "Preflight rejected the fixture; no load plan may proceed." : "Fixture graph passed structural resolution checks.";
        break;
      case "provider-preparation":
        state = "not-exercised";
        evidence = "Implemented opt-in .NET path: each preparable bundle receives its own context; FSM_COS derives its requester identity from the materialized descriptor and asks the host's consumer-scoped resolver. This browser fixture does not invoke provider preparation or a live resolver.";
        break;
      case "lift":
        state = hasLoadPlan ? "complete" : "blocked";
        evidence = hasLoadPlan
          ? result.loadOrder.map((bundle, position) => `${position + 1}. ${bundle.name} (#${bundle.bundleId})`).join(" → ")
          : "No prerequisite-first load sequence was produced.";
        break;
      case "reconcile":
        state = result.outcome === "succeeded" ? "complete" : result.outcome === "arbitration-exhausted" ? "blocked" : "not-reached";
        evidence = `${result.arbitration.requiredRounds} round(s) required · ${result.arbitration.maximumRounds} allowed. ${result.explanation}`;
        break;
      case "commission":
        state = result.outcome === "succeeded" ? "complete" : "blocked";
        evidence = result.outcome === "succeeded" ? "Fixture reports a successful RuntimeAssembly composition result." : "No RuntimeAssembly was produced for this rejected fixture.";
        break;
      case "handoff":
        state = result.outcome === "succeeded" ? "boundary" : "not-reached";
        evidence = "Host handoff boundary only. No workflow execution, application launch, or FSM_Execution adapter is invoked.";
        break;
    }
    return Object.freeze({ ...stage, state, evidence });
  });
  return Object.freeze({
    scenarioId: result.scenarioId,
    title: result.title,
    outcome: result.outcome,
    evidenceClassification: "illustrative-browser-simulation",
    executionPerformed: false,
    runtimeAssemblyCreated: false,
    stages: Object.freeze(stages)
  });
}
