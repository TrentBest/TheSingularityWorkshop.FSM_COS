import { createAssemblyHallModel, describeTraceEvent } from "./assembly-trace-view.mjs";

const status = document.querySelector("#trace-status");
const rootsHost = document.querySelector("#trace-roots");
const orderHost = document.querySelector("#trace-load-order");
const detailTitle = document.querySelector("#trace-selection-title");
const detailBody = document.querySelector("#trace-selection-body");
const detailMeta = document.querySelector("#trace-selection-meta");
const arbitration = document.querySelector("#trace-arbitration");
const execution = document.querySelector("#trace-execution");
const eventsHost = document.querySelector("#trace-events");

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined) node.textContent = text;
  return node;
}

function renderSelection(bundle, rootIds, selectedButton) {
  rootsHost.querySelectorAll("button").forEach(button => button.setAttribute("aria-pressed", "false"));
  orderHost.querySelectorAll("button").forEach(button => button.setAttribute("aria-pressed", "false"));
  selectedButton?.setAttribute("aria-pressed", "true");
  detailTitle.textContent = bundle.name;
  detailBody.textContent = rootIds.has(bundle.bundleId)
    ? "Requested directly by the host manifest. FSM_COS resolves its complete prerequisite closure before assembly."
    : "Included because a requested capability depends on it. The prerequisite is loaded before the dependent capability.";
  detailMeta.replaceChildren(
    element("dt", "", "Bundle identity"),
    element("dd", "", String(bundle.bundleId)),
    element("dt", "", "Version"),
    element("dd", "", bundle.version),
    element("dt", "", "Dependencies"),
    element("dd", "", bundle.dependencies.length
      ? bundle.dependencies.map(id => String(id)).join(", ")
      : "None")
  );
}

async function start() {
  try {
    const response = await fetch("./data/assembly-trace.json", { cache: "no-store" });
    if (!response.ok) throw new Error(`Trace request failed (${response.status}).`);
    const trace = await response.json();
    const model = createAssemblyHallModel(trace);
    const rootIds = new Set(model.roots.map(bundle => bundle.bundleId));
    rootsHost.replaceChildren();
    orderHost.replaceChildren();
    eventsHost.replaceChildren();

    status.textContent = `Captured .NET result verified · runtime ${model.runtimeId} · schema v1`;
    for (const root of model.roots) {
      const button = element("button", "trace-module trace-root", `${root.name} · #${root.bundleId}`);
      button.type = "button";
      button.addEventListener("click", () => renderSelection(root, rootIds, button));
      rootsHost.append(button);
    }

    model.loadOrder.forEach((bundle, index) => {
      const item = element("li", "trace-step");
      const button = element("button", "trace-module", `${String(index + 1).padStart(2, "0")} · ${bundle.name}`);
      button.type = "button";
      button.addEventListener("click", () => renderSelection(bundle, rootIds, button));
      item.append(button);
      orderHost.append(item);
    });

    const first = orderHost.querySelector("button") ?? rootsHost.querySelector("button");
    const firstBundle = model.loadOrder[0] ?? model.roots[0];
    renderSelection(firstBundle, rootIds, first);

    arbitration.textContent =
      `Converged in round ${model.arbitration.convergedRoundIndex + 1}. ${model.arbitration.roundsExecuted} round(s) executed; configured maximum: ${model.arbitration.maximumRounds}.`;
    execution.textContent =
      `Not performed. The composition result stops at RuntimeAssembly; ${model.execution.boundary} remains a separate, unimplemented adapter boundary.`;

    model.events.forEach((event, index) => {
      const bundle = model.loadOrder.find(item => item.bundleId === event.bundleId);
      const item = element("li", "trace-event");
      item.append(
        element("span", "trace-event-index", String(index + 1).padStart(2, "0")),
        element("span", "trace-event-phase", event.phase),
        element("span", "trace-event-copy", describeTraceEvent(event, bundle.name))
      );
      eventsHost.append(item);
    });
  } catch (error) {
    status.textContent = "Captured trace could not be verified.";
    status.setAttribute("data-state", "error");
    detailTitle.textContent = "Exhibit unavailable";
    detailBody.textContent = error instanceof Error ? error.message : "An unexpected trace error occurred.";
  }
}

start();
