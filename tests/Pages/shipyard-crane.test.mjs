import test from "node:test";
import assert from "node:assert/strict";
import { buildShipyardSequence } from "../../docs/site/shipyard-crane.mjs";

test("successful fixture reaches the host handoff boundary without executing it", () => {
  const sequence = buildShipyardSequence("success");
  assert.equal(sequence.outcome, "succeeded");
  assert.equal(sequence.stages.length, 9);
  assert.equal(sequence.stages[4].state, "not-exercised");
  assert.match(sequence.stages[4].evidence, /consumer-scoped resolver/);
  assert.equal(sequence.stages[5].state, "complete");
  assert.equal(sequence.stages[7].state, "complete");
  assert.equal(sequence.stages[8].state, "boundary");
  assert.equal(sequence.executionPerformed, false);
  assert.equal(sequence.runtimeAssemblyCreated, false);
  assert.match(sequence.stages[5].evidence, /Data source.*Report/);
});

test("provider preparation is disclosed but never simulated by the browser fixtures", () => {
  for (const scenarioId of ["success", "missing", "cycle", "exhaustion", "missing-root", "version-mismatch", "invalid-manifest"]) {
    const sequence = buildShipyardSequence(scenarioId);
    assert.equal(sequence.stages[4].id, "provider-preparation");
    assert.equal(sequence.stages[4].state, "not-exercised");
    assert.match(sequence.stages[4].evidence, /does not invoke provider preparation/);
  }
});

test("missing dependencies block inspection and do not invent a crane sequence", () => {
  const sequence = buildShipyardSequence("missing");
  assert.equal(sequence.stages[2].state, "blocked");
  assert.equal(sequence.stages[5].state, "blocked");
  assert.equal(sequence.stages[7].state, "blocked");
  assert.equal(sequence.stages[8].state, "not-reached");
});

test("arbitration exhaustion preserves the resolved load plan but blocks commissioning", () => {
  const sequence = buildShipyardSequence("exhaustion");
  assert.equal(sequence.stages[5].state, "complete");
  assert.equal(sequence.stages[6].state, "blocked");
  assert.equal(sequence.stages[7].state, "blocked");
  assert.equal(sequence.runtimeAssemblyCreated, false);
});

test("missing roots, wrong versions, and invalid manifests stop at intake", () => {
  for (const [scenarioId, expectedOutcome] of [
    ["missing-root", "missing-root"],
    ["version-mismatch", "version-mismatch"],
    ["invalid-manifest", "invalid-manifest"]
  ]) {
    const sequence = buildShipyardSequence(scenarioId);
    assert.equal(sequence.outcome, expectedOutcome);
    assert.equal(sequence.stages[2].state, "blocked");
    assert.equal(sequence.stages[3].state, "blocked");
    assert.equal(sequence.stages[5].state, "blocked");
    assert.equal(sequence.stages[7].state, "blocked");
    assert.equal(sequence.stages[8].state, "not-reached");
    assert.equal(sequence.runtimeAssemblyCreated, false);
  }
});
