import { createRuntimeRegistryModel } from "./runtime-registry-model.mjs";

const registry = createRuntimeRegistryModel();
const status = document.querySelector("#registry-status");
const host = document.querySelector("#registry-assemblies");
const fixtures = [
  { runtimeId: 101, name: "Survey Console", version: "fixture-1" },
  { runtimeId: 202, name: "Archive Viewer", version: "fixture-1" }
];

function node(tag, className, copy) {
  const item = document.createElement(tag);
  if (className) item.className = className;
  if (copy !== undefined) item.textContent = copy;
  return item;
}

function action(label, callback) {
  const button = node("button", "registry-button", label);
  button.type = "button";
  button.addEventListener("click", callback);
  return button;
}

function render(message) {
  const snapshot = registry.snapshot();
  const active = snapshot.activeRuntimeId;
  status.textContent = message ?? (active === null
    ? `${snapshot.assemblies.length} retained · no runtime selected.`
    : `${snapshot.assemblies.length} retained · runtime ${active} selected (metadata only).`);
  host.replaceChildren();
  if (snapshot.assemblies.length === 0) {
    host.append(node("p", "muted", "No assemblies are registered yet. Compose a sample to begin."));
    return;
  }
  for (const assembly of snapshot.assemblies) {
    const selected = assembly.runtimeId === active;
    const card = node("article", "registry-card");
    card.dataset.active = String(selected);
    card.append(node("span", "registry-label", selected ? "Selected · metadata" : "Retained"));
    card.append(node("h3", "", assembly.name));
    card.append(node("p", "", `Runtime ID: ${assembly.runtimeId}`));
    card.append(node("p", "", `Version: ${assembly.version} · ${assembly.provenance}`));
    const actions = node("div", "registry-card-actions");
    const activate = action("Select runtime ID", () => {
      const ok = registry.activate(assembly.runtimeId);
      render(ok ? `Selected runtime ${assembly.runtimeId}. No execution was started.` : "Selection rejected; previous selection preserved.");
    });
    activate.disabled = selected;
    actions.append(activate, action("Remove registry entry", () => {
      const removed = registry.remove(assembly.runtimeId);
      render(removed
        ? `Forgot runtime ${assembly.runtimeId} from the registry. No unload or disposal occurred.`
        : "No matching registry entry existed.");
    }));
    card.append(actions);
    host.append(card);
  }
}

for (const fixture of fixtures) {
  document.querySelector(`#registry-compose-${fixture.runtimeId}`).addEventListener("click", () => {
    const registered = registry.register(fixture);
    render(registered
      ? `Composed and registered fixture ${fixture.runtimeId}; current selection was not changed.`
      : `Runtime ID ${fixture.runtimeId} is already registered; duplicate rejected.`);
  });
}

document.querySelector("#registry-clear").addEventListener("click", () => {
  registry.clearActive();
  render("Active selection cleared. All retained assemblies remain registered.");
});

render();
