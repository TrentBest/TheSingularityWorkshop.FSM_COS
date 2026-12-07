import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { createAssemblyHallModel, describeTraceEvent } from "../../docs/site/assembly-trace-view.mjs";

const trace = JSON.parse(await readFile(new URL("../../docs/site/data/assembly-trace.json", import.meta.url), "utf8"));

test("projects the captured .NET trace into a prerequisite-first Assembly Hall model", () => {
  const model = createAssemblyHallModel(trace);
  assert.deepEqual(model.roots.map(bundle => bundle.name), ["Report"]);
  assert.deepEqual(model.loadOrder.map(bundle => bundle.name), ["Data source", "Report"]);
  assert.equal(model.arbitration.roundsExecuted, 1);
  assert.equal(model.arbitration.maximumRounds, 10);
  assert.equal(model.outcome, "succeeded");
  assert.equal(model.execution.performed, false);
  assert.match(model.execution.reason, /adapter is not implemented/);
});

test("describes the captured loading and arbitration events", () => {
  const model = createAssemblyHallModel(trace);
  assert.equal(describeTraceEvent(model.events[0], "Data source"),
    "Loaded Data source as a prerequisite-first composition step.");
  assert.equal(describeTraceEvent(model.events[2], "Data source"),
    "Arbitrated Data source in round 1.");
});

test("rejects a missing dependency instead of hiding it", () => {
  const broken = structuredClone(trace);
  broken.catalog.find(bundle => bundle.bundleId === 1).dependencies = [99];
  assert.throws(() => createAssemblyHallModel(broken), /Dependency 99 is missing/);
});

test("rejects dependency cycles", () => {
  const broken = structuredClone(trace);
  broken.catalog.find(bundle => bundle.bundleId === 2).dependencies = [1];
  assert.throws(() => createAssemblyHallModel(broken), /Dependency cycle/);
});

test("rejects a captured load sequence that violates prerequisite order", () => {
  const broken = structuredClone(trace);
  broken.events = broken.events.map(event =>
    event.phase === "loading" ? { ...event, bundleId: event.bundleId === 2 ? 1 : 2 } : event);
  broken.result.bundleIds = [1, 2];
  assert.throws(() => createAssemblyHallModel(broken), /before prerequisite/);
});

test("rejects a trace that implies execution happened", () => {
  const broken = structuredClone(trace);
  broken.execution.performed = true;
  assert.throws(() => createAssemblyHallModel(broken), /unperformed FSM_Execution boundary/);
});

test("rejects unsupported capture provenance", () => {
  const broken = structuredClone(trace);
  broken.captureKind = "browser-simulation";
  assert.throws(() => createAssemblyHallModel(broken), /schema or capture kind/);
});
