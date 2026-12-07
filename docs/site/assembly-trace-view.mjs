const CAPTURE_KIND = "captured-from-real-dotnet-minimal-consumer";

export function createAssemblyHallModel(trace) {
  if (!trace || typeof trace !== "object" || Array.isArray(trace)) {
    throw new TypeError("Assembly Hall trace must be an object.");
  }
  if (trace.schemaVersion !== 1 || trace.captureKind !== CAPTURE_KIND) {
    throw new Error("Unsupported Assembly Hall trace schema or capture kind.");
  }
  if (!Array.isArray(trace.request?.roots) || trace.request.roots.length === 0) {
    throw new Error("The trace must declare at least one requested root.");
  }
  if (!Array.isArray(trace.catalog) || !Array.isArray(trace.events)) {
    throw new Error("The trace must include catalog and event arrays.");
  }

  const catalog = new Map();
  for (const bundle of trace.catalog) {
    if (!Number.isSafeInteger(bundle.bundleId) || bundle.bundleId <= 0 ||
        typeof bundle.name !== "string" || !bundle.name.trim() ||
        typeof bundle.version !== "string" || !Array.isArray(bundle.dependencies)) {
      throw new Error("Every catalog entry must have a positive identity, name, version, and dependency list.");
    }
    if (catalog.has(bundle.bundleId)) throw new Error(`Duplicate catalog identity ${bundle.bundleId}.`);
    catalog.set(bundle.bundleId, Object.freeze({ ...bundle, dependencies: Object.freeze([...bundle.dependencies]) }));
  }

  const roots = trace.request.roots.map(root => {
    const bundle = catalog.get(root.bundleId);
    if (!bundle || bundle.version !== root.version) {
      throw new Error(`Requested root ${root.bundleId} is missing or has a version mismatch.`);
    }
    return bundle;
  });

  const visiting = new Set();
  const included = new Set();
  function visit(bundleId) {
    const bundle = catalog.get(bundleId);
    if (!bundle) throw new Error(`Dependency ${bundleId} is missing from the catalog.`);
    if (visiting.has(bundleId)) throw new Error(`Dependency cycle reaches bundle ${bundleId}.`);
    if (included.has(bundleId)) return;
    visiting.add(bundleId);
    for (const dependencyId of bundle.dependencies) visit(dependencyId);
    visiting.delete(bundleId);
    included.add(bundleId);
  }
  for (const root of roots) visit(root.bundleId);

  const loadEvents = trace.events.filter(event =>
    event.phase === "loading" && event.action === "bundle-loaded");
  const loadedIds = loadEvents.map(event => event.bundleId);
  if (loadedIds.length !== included.size || new Set(loadedIds).size !== loadedIds.length ||
      loadedIds.some(id => !included.has(id))) {
    throw new Error("Captured load events must contain every reachable bundle exactly once.");
  }
  const loadPosition = new Map(loadedIds.map((id, index) => [id, index]));
  for (const id of included) {
    const bundle = catalog.get(id);
    for (const dependencyId of bundle.dependencies) {
      if (loadPosition.get(dependencyId) >= loadPosition.get(id)) {
        throw new Error(`Captured load order places ${bundle.name} before prerequisite ${catalog.get(dependencyId).name}.`);
      }
    }
  }

  if (!Array.isArray(trace.result?.bundleIds) ||
      trace.result.bundleIds.length !== loadedIds.length ||
      trace.result.bundleIds.some((id, index) => id !== loadedIds[index])) {
    throw new Error("RuntimeAssembly bundle order must match the captured load sequence.");
  }
  if (trace.result.outcome !== "succeeded" || trace.result.runtimeAssembly !== "RuntimeAssembly") {
    throw new Error("This exhibit requires a successful captured RuntimeAssembly composition.");
  }

  const arbitration = trace.arbitration;
  if (!arbitration || !Number.isSafeInteger(arbitration.roundsExecuted) ||
      !Number.isSafeInteger(arbitration.maximumRounds) ||
      arbitration.roundsExecuted < 1 || arbitration.maximumRounds < arbitration.roundsExecuted ||
      !Number.isSafeInteger(arbitration.convergedRoundIndex) ||
      arbitration.convergedRoundIndex < 0 || arbitration.convergedRoundIndex >= arbitration.roundsExecuted) {
    throw new Error("Captured arbitration bounds or convergence metadata are invalid.");
  }
  for (const event of trace.events) {
    if (!catalog.has(event.bundleId)) throw new Error(`Trace event references unknown bundle ${event.bundleId}.`);
    if (event.phase === "arbitration" &&
        (!Number.isSafeInteger(event.roundIndex) || event.roundIndex < 0 ||
         event.roundIndex >= arbitration.roundsExecuted)) {
      throw new Error("An arbitration event references an invalid round.");
    }
  }

  const execution = trace.execution;
  if (!execution || execution.boundary !== "FSM_Execution" || execution.performed !== false) {
    throw new Error("The captured trace must preserve the unperformed FSM_Execution boundary.");
  }

  return Object.freeze({
    runtimeId: trace.runtimeId,
    roots: Object.freeze(roots),
    loadOrder: Object.freeze(loadedIds.map(id => catalog.get(id))),
    events: Object.freeze(trace.events.map(event => Object.freeze({ ...event }))),
    arbitration: Object.freeze({ ...arbitration }),
    outcome: trace.result.outcome,
    execution: Object.freeze({ ...execution })
  });
}

export function describeTraceEvent(event, bundleName) {
  if (event.phase === "loading" && event.action === "bundle-loaded") {
    return `Loaded ${bundleName} as a prerequisite-first composition step.`;
  }
  if (event.phase === "arbitration" && event.action === "bundle-arbitrated") {
    return `Arbitrated ${bundleName} in round ${event.roundIndex + 1}.`;
  }
  return `Recorded ${event.phase} event “${event.action}” for ${bundleName}.`;
}
