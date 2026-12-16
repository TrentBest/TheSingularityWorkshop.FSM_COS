const SCENARIOS = Object.freeze([
  Object.freeze({
    id: "success",
    title: "Successful composition",
    description: "One requested report capability pulls in its data prerequisite; the prerequisite is ordered first and arbitration converges.",
    runtimeId: 4101,
    roots: Object.freeze([{ bundleId: 10, version: "1.0.0" }]),
    catalog: Object.freeze([
      Object.freeze({ bundleId: 20, name: "Data source", version: "1.0.0", dependencies: Object.freeze([]) }),
      Object.freeze({ bundleId: 10, name: "Report", version: "1.0.0", dependencies: Object.freeze([20]) })
    ]),
    arbitration: Object.freeze({ requiredRounds: 2, maximumRounds: 5 })
  }),
  Object.freeze({
    id: "missing",
    title: "Missing dependency",
    description: "The requested report names a data prerequisite that the host catalog cannot resolve.",
    runtimeId: 4102,
    roots: Object.freeze([{ bundleId: 10, version: "1.0.0" }]),
    catalog: Object.freeze([
      Object.freeze({ bundleId: 10, name: "Report", version: "1.0.0", dependencies: Object.freeze([99]) })
    ]),
    arbitration: Object.freeze({ requiredRounds: 1, maximumRounds: 5 })
  }),
  Object.freeze({
    id: "cycle",
    title: "Dependency cycle",
    description: "Two capabilities require each other; the graph cannot be ordered into a valid prerequisite-first load sequence.",
    runtimeId: 4103,
    roots: Object.freeze([{ bundleId: 30, version: "1.0.0" }]),
    catalog: Object.freeze([
      Object.freeze({ bundleId: 30, name: "Planner", version: "1.0.0", dependencies: Object.freeze([31]) }),
      Object.freeze({ bundleId: 31, name: "Resolver", version: "1.0.0", dependencies: Object.freeze([30]) })
    ]),
    arbitration: Object.freeze({ requiredRounds: 1, maximumRounds: 5 })
  }),
  Object.freeze({
    id: "exhaustion",
    title: "Arbitration exhausted",
    description: "The dependency graph is valid and ordered, but the bounded arbitration budget is insufficient to converge.",
    runtimeId: 4104,
    roots: Object.freeze([{ bundleId: 40, version: "1.0.0" }]),
    catalog: Object.freeze([
      Object.freeze({ bundleId: 40, name: "Coordinator", version: "1.0.0", dependencies: Object.freeze([]) })
    ]),
    arbitration: Object.freeze({ requiredRounds: 4, maximumRounds: 2 })
  }),
  Object.freeze({
    id: "missing-root",
    title: "Requested root missing",
    description: "The manifest requests a capability that the host catalog does not contain.",
    runtimeId: 4105,
    roots: Object.freeze([{ bundleId: 50, version: "1.0.0" }]),
    catalog: Object.freeze([
      Object.freeze({ bundleId: 51, name: "Unrelated capability", version: "1.0.0", dependencies: Object.freeze([]) })
    ]),
    arbitration: Object.freeze({ requiredRounds: 1, maximumRounds: 5 })
  }),
  Object.freeze({
    id: "version-mismatch",
    title: "Requested version mismatch",
    description: "The host catalog resolves the requested identity but supplies a different version.",
    runtimeId: 4106,
    roots: Object.freeze([{ bundleId: 60, version: "2.0.0" }]),
    catalog: Object.freeze([
      Object.freeze({ bundleId: 60, name: "Versioned capability", version: "1.0.0", dependencies: Object.freeze([]) })
    ]),
    arbitration: Object.freeze({ requiredRounds: 1, maximumRounds: 5 })
  }),
  Object.freeze({
    id: "invalid-manifest",
    title: "Invalid manifest",
    description: "The manifest repeats a requested root identity and must be rejected before dependency resolution.",
    runtimeId: 4107,
    roots: Object.freeze([
      { bundleId: 70, version: "1.0.0" },
      { bundleId: 70, version: "1.0.0" }
    ]),
    catalog: Object.freeze([
      Object.freeze({ bundleId: 70, name: "Repeated capability", version: "1.0.0", dependencies: Object.freeze([]) })
    ]),
    arbitration: Object.freeze({ requiredRounds: 1, maximumRounds: 5 })
  })
]);

export function listCompositionScenarios() {
  return SCENARIOS;
}

export function evaluateCompositionScenario(scenarioId) {
  const scenario = SCENARIOS.find(item => item.id === scenarioId);
  if (!scenario) throw new RangeError(`Unknown composition scenario: ${scenarioId}`);

  const catalog = new Map(scenario.catalog.map(bundle => [bundle.bundleId, bundle]));
  const roots = [];
  const rootIds = new Set();
  for (const root of scenario.roots) {
    if (rootIds.has(root.bundleId)) {
      return result(scenario, "invalid-manifest", [], `Manifest repeats root identity ${root.bundleId}.`);
    }
    rootIds.add(root.bundleId);
    const bundle = catalog.get(root.bundleId);
    if (!bundle) return result(scenario, "missing-root", [], `Requested root ${root.bundleId} is absent from the host catalog.`);
    if (bundle.version !== root.version) {
      return result(scenario, "version-mismatch", [], `Requested root ${root.bundleId} version ${root.version}, catalog provides ${bundle.version}.`);
    }
    roots.push(bundle);
  }
  if (roots.length === 0) return result(scenario, "invalid-manifest", [], "Manifest declares no requested roots.");

  const visiting = new Set();
  const visited = new Set();
  const loadOrder = [];
  function visit(bundleId) {
    const bundle = catalog.get(bundleId);
    if (!bundle) throw new Error(`Dependency ${bundleId} is missing from the host catalog.`);
    if (visiting.has(bundleId)) throw new Error(`Dependency cycle reaches ${bundle.name} (${bundleId}).`);
    if (visited.has(bundleId)) return;
    visiting.add(bundleId);
    for (const dependencyId of bundle.dependencies) visit(dependencyId);
    visiting.delete(bundleId);
    visited.add(bundleId);
    loadOrder.push(bundle);
  }

  try {
    for (const root of roots) visit(root.bundleId);
  } catch (error) {
    const message = error instanceof Error ? error.message : "Dependency graph could not be resolved.";
    const outcome = message.includes("cycle") ? "dependency-cycle" : "missing-dependency";
    return result(scenario, outcome, [], message);
  }

  const { requiredRounds, maximumRounds } = scenario.arbitration;
  if (requiredRounds > maximumRounds) {
    return result(scenario, "arbitration-exhausted", loadOrder,
      `Required ${requiredRounds} rounds, but the configured maximum is ${maximumRounds}; convergence was not reached.`);
  }
  return result(scenario, "succeeded", loadOrder,
    `Converged in ${requiredRounds} round(s) within the configured maximum of ${maximumRounds}.`);
}

function result(scenario, outcome, loadOrder, explanation) {
  return Object.freeze({
    scenarioId: scenario.id,
    title: scenario.title,
    runtimeId: scenario.runtimeId,
    outcome,
    explanation,
    roots: Object.freeze(scenario.roots.map(root => Object.freeze({ ...root }))),
    loadOrder: Object.freeze(loadOrder.map(bundle => Object.freeze({
      bundleId: bundle.bundleId,
      name: bundle.name,
      version: bundle.version,
      dependencies: Object.freeze([...bundle.dependencies])
    }))),
    arbitration: Object.freeze({ ...scenario.arbitration }),
    evidenceClassification: "illustrative-browser-simulation",
    executionPerformed: false
  });
}
