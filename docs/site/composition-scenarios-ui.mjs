import { evaluateCompositionScenario, listCompositionScenarios } from "./composition-scenarios.mjs";

const controls = document.querySelector("#scenario-controls");
const status = document.querySelector("#scenario-status");
const explanation = document.querySelector("#scenario-explanation");
const roots = document.querySelector("#scenario-roots");
const order = document.querySelector("#scenario-load-order");
const arbitration = document.querySelector("#scenario-arbitration");
const outcomeLabels = {
  succeeded: "Composition succeeded",
  "missing-root": "Requested root unavailable",
  "missing-dependency": "Dependency unavailable",
  "dependency-cycle": "Dependency cycle rejected",
  "version-mismatch": "Version mismatch rejected",
  "invalid-manifest": "Manifest rejected",
  "arbitration-exhausted": "Arbitration budget exhausted"
};

function item(tag, className, copy) {
  const element = document.createElement(tag);
  if (className) element.className = className;
  if (copy !== undefined) element.textContent = copy;
  return element;
}

function render(scenarioId) {
  const result = evaluateCompositionScenario(scenarioId);
  status.textContent = `SIMULATED · ${outcomeLabels[result.outcome]}`;
  status.dataset.state = result.outcome === "succeeded" ? "success" : "error";
  explanation.textContent = result.explanation;
  roots.replaceChildren(...result.roots.map(root =>
    item("li", "", `#${root.bundleId} · requested v${root.version}`)));
  order.replaceChildren(...(result.loadOrder.length
    ? result.loadOrder.map((bundle, index) => item("li", "", `${String(index + 1).padStart(2, "0")} · ${bundle.name} · #${bundle.bundleId}`))
    : [item("li", "muted", "No load sequence was produced.")]));
  arbitration.textContent =
    `${result.arbitration.requiredRounds} round(s) required · ${result.arbitration.maximumRounds} allowed. ${result.outcome === "succeeded" ? "Converged." : "No successful assembly was produced."}`;
  document.querySelectorAll("[data-scenario]").forEach(button =>
    button.setAttribute("aria-pressed", String(button.dataset.scenario === scenarioId)));
}

for (const scenario of listCompositionScenarios()) {
  const button = item("button", "scenario-button", scenario.title);
  button.type = "button";
  button.dataset.scenario = scenario.id;
  button.setAttribute("aria-pressed", "false");
  button.addEventListener("click", () => render(scenario.id));
  controls.append(button);
}
render("success");
