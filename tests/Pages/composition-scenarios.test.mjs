import test from "node:test";
import assert from "node:assert/strict";
import { evaluateCompositionScenario, listCompositionScenarios } from "../../docs/site/composition-scenarios.mjs";

test("publishes the four intended composition outcomes", () => {
  assert.deepEqual(listCompositionScenarios().map(item => item.id), ["success", "missing", "cycle", "exhaustion"]);
});

test("successful scenario derives prerequisite-first order and bounded convergence", () => {
  const result = evaluateCompositionScenario("success");
  assert.equal(result.outcome, "succeeded");
  assert.deepEqual(result.loadOrder.map(item => item.bundleId), [20, 10]);
  assert.equal(result.evidenceClassification, "illustrative-browser-simulation");
  assert.equal(result.executionPerformed, false);
});

test("missing dependency is distinct from a missing root", () => {
  const result = evaluateCompositionScenario("missing");
  assert.equal(result.outcome, "missing-dependency");
  assert.match(result.explanation, /Dependency 99 is missing/);
  assert.deepEqual(result.loadOrder, []);
});

test("dependency cycles are rejected before producing a load plan", () => {
  const result = evaluateCompositionScenario("cycle");
  assert.equal(result.outcome, "dependency-cycle");
  assert.match(result.explanation, /cycle/i);
  assert.deepEqual(result.loadOrder, []);
});

test("arbitration exhaustion preserves the valid load plan but fails composition", () => {
  const result = evaluateCompositionScenario("exhaustion");
  assert.equal(result.outcome, "arbitration-exhausted");
  assert.deepEqual(result.loadOrder.map(item => item.bundleId), [40]);
  assert.match(result.explanation, /not reached/);
});

test("unknown scenarios fail explicitly", () => {
  assert.throws(() => evaluateCompositionScenario("pretend-live"), /Unknown composition scenario/);
});
