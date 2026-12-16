import { buildShipyardSequence } from "./shipyard-crane.mjs";

const controls = document.querySelector("#shipyard-controls");
const status = document.querySelector("#shipyard-status");
const stagesHost = document.querySelector("#shipyard-stages");
const outcomeCopy = document.querySelector("#shipyard-outcome");
const labels = {
  succeeded: "COMPOSITION FIXTURE · READY FOR HOST HANDOFF",
  "missing-dependency": "INSPECTION HOLD · MISSING DEPENDENCY",
  "missing-root": "INTAKE HOLD · REQUESTED ROOT NOT FOUND",
  "dependency-cycle": "RIGGING HOLD · DEPENDENCY CYCLE",
  "version-mismatch": "INTAKE HOLD · VERSION MISMATCH",
  "invalid-manifest": "INTAKE HOLD · INVALID WORK ORDER",
  "arbitration-exhausted": "RECONCILIATION HOLD · BUDGET EXHAUSTED"
};

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined) node.textContent = text;
  return node;
}

function render(scenarioId) {
  const sequence = buildShipyardSequence(scenarioId);
  status.textContent = labels[sequence.outcome] ?? "COMPOSITION HOLD";
  status.dataset.state = sequence.outcome === "succeeded" ? "success" : "error";
  outcomeCopy.textContent = sequence.outcome === "succeeded"
    ? "The fixture reaches a composed RuntimeAssembly handoff. The crane stops at the host boundary; it does not start the vehicle."
    : "The fixture demonstrates a real composition stop condition. No successful RuntimeAssembly is represented and the outbound handoff remains closed.";
  stagesHost.replaceChildren(...sequence.stages.map((stage, index) => {
    const card = element("article", "shipyard-stage");
    card.dataset.state = stage.state;
    const top = element("div", "shipyard-stage-top");
    top.append(element("span", "shipyard-stage-number", String(index + 1).padStart(2, "0")));
    top.append(element("span", "shipyard-stage-state", stage.state.replaceAll("-", " ")));
    card.append(top, element("h3", "", stage.title), element("p", "muted", stage.evidence));
    return card;
  }));
  document.querySelectorAll("[data-shipyard-scenario]").forEach(button =>
    button.setAttribute("aria-pressed", String(button.dataset.shipyardScenario === scenarioId)));
}

for (const [id, label] of [
  ["success", "Commission a ship"],
  ["missing", "Missing cargo"],
  ["cycle", "Crossed rigging"],
  ["missing-root", "Requested root missing"],
  ["version-mismatch", "Wrong cargo version"],
  ["invalid-manifest", "Invalid work order"],
  ["exhaustion", "Crane budget exhausted"]
]) {
  const button = element("button", "scenario-button", label);
  button.type = "button";
  button.dataset.shipyardScenario = id;
  button.setAttribute("aria-pressed", "false");
  button.addEventListener("click", () => render(id));
  controls.append(button);
}
render("success");
