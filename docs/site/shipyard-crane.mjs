import { evaluateCompositionScenario } from "./composition-scenarios.mjs";

const STAGES = Object.freeze([
  Object.freeze({ id: "order", title: "01 · Work order", detail: "The host's RuntimeManifest declares requested roots and versions." }),
  Object.freeze({ id: "inventory", title: "02 · Cargo inventory", detail: "The host-supplied catalog is the available capability inventory." }),
  Object.freeze({ id: "rigging", title: "03 · Dependency rigging", detail: "Resolve the complete dependency closure before any load begins." }),
  Object.freeze({ id: "inspection", title: "04 · Inspection gantry", detail: "Validate identity, versions, relationships, cycles and resource bounds." }),
  Object.freeze({ id: "lift", title: "05 · Crane sequence", detail: "Load each prerequisite before the capability that depends on it." }),
  Object.freeze({ id: "reconcile", title: "06 · Reconciliation", detail: "Run bounded arbitration; convergence must occur within the configured limit." }),
  Object.freeze({ id: "commission", title: "07 · Commissioned assembly", detail: "A successful composition returns a RuntimeAssembly to its requesting host." }),
  Object.freeze({ id: "handoff", title: "08 · Outbound handoff", detail: "The host owns the next step. This exhibit does not start FSM_Execution or launch an application." })
]);

export function buildShipyardSequence(scenarioId) {
  const result = evaluateCompositionScenario(scenarioId);
  const failed = result.outcome !== "succeeded";
  const hasLoadPlan = result.loadOrder.length > 0;
  const stages = STAGES.map((stage, index) => {
    let state = "ready";
    let evidence = stage.detail;
    if (index === 0) evidence = `${result.roots.length} requested root(s) in the fixture work order.`;
    if (index === 1) evidence = result.loadOrder.length
      ? `Host catalog supplied the fixture entries; ${result.loadOrder.length} capability entries resolved into the load plan.`
      : "Host catalog supplied the fixture, but dependency closure did not resolve into a load plan.";
    if (index === 2) {
      state = ["missing-root", "missing-dependency", "dependency-cycle", "version-mismatch", "invalid-manifest"].includes(result.outcome) ? "blocked" : "complete";
      evidence = result.outcome === "succeeded" || result.outcome === "arbitration-exhausted"
        ? `${result.loadOrder.length} bundle(s) in the resolved dependency closure.`
        : result.explanation;
    }
    if (index === 3) {
      state = failed && !hasLoadPlan ? "blocked" : "complete";
      evidence = failed && !hasLoadPlan ? "Preflight rejected the fixture; no load plan may proceed." : "Fixture graph passed structural resolution checks.";
    }
    if (index === 4) {
      state = hasLoadPlan ? "complete" : "blocked";
      evidence = hasLoadPlan
        ? result.loadOrder.map((bundle, position) => `${position + 1}. ${bundle.name} (#${bundle.bundleId})`).join(" → ")
        : "No prerequisite-first load sequence was produced.";
    }
    if (index === 5) {
      state = result.outcome === "succeeded" ? "complete" : result.outcome === "arbitration-exhausted" ? "blocked" : "not-reached";
      evidence = `${result.arbitration.requiredRounds} round(s) required · ${result.arbitration.maximumRounds} allowed. ${result.explanation}`;
    }
    if (index === 6) {
      state = result.outcome === "succeeded" ? "complete" : "blocked";
      evidence = result.outcome === "succeeded" ? "Fixture reports a successful RuntimeAssembly composition result." : "No RuntimeAssembly was produced for this rejected fixture.";
    }
    if (index === 7) {
      state = result.outcome === "succeeded" ? "boundary" : "not-reached";
      evidence = "Host handoff boundary only. No workflow execution, application launch, or FSM_Execution adapter is invoked.";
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
