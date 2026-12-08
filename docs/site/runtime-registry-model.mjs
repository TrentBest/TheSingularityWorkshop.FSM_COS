export function createRuntimeRegistryModel() {
  const assemblies = new Map();
  let activeRuntimeId = null;

  function validateAssembly(assembly) {
    if (!assembly || typeof assembly !== "object") throw new TypeError("Assembly fixture must be an object.");
    if (!Number.isSafeInteger(assembly.runtimeId) || assembly.runtimeId < 0) {
      throw new TypeError("Runtime identity must be a non-negative safe integer.");
    }
    if (typeof assembly.name !== "string" || assembly.name.trim().length === 0) {
      throw new TypeError("Assembly fixture requires a non-empty name.");
    }
  }

  return Object.freeze({
    register(assembly) {
      validateAssembly(assembly);
      if (assemblies.has(assembly.runtimeId)) return false;
      assemblies.set(assembly.runtimeId, Object.freeze({
        runtimeId: assembly.runtimeId,
        name: assembly.name,
        version: String(assembly.version ?? "illustrative"),
        provenance: "illustrative-browser-fixture"
      }));
      return true;
    },
    activate(runtimeId) {
      if (!assemblies.has(runtimeId)) return false;
      activeRuntimeId = runtimeId;
      return true;
    },
    clearActive() {
      activeRuntimeId = null;
    },
    remove(runtimeId) {
      if (!assemblies.delete(runtimeId)) return false;
      if (activeRuntimeId === runtimeId) activeRuntimeId = null;
      return true;
    },
    snapshot() {
      return Object.freeze({
        activeRuntimeId,
        assemblies: Object.freeze([...assemblies.values()])
      });
    }
  });
}
