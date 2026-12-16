import test from "node:test";
import assert from "node:assert/strict";
import { evaluateCompositionScenario, listCompositionScenarios } from "../../docs/site/composition-scenarios.mjs";

test("publishes seven distinct composition and preflight outcomes", () => {
  assert.deepEqual(listCompositionScenarios().map(item => item.id), [
    "success",
    "missing",
    "cycle",
    "exhaustion",
    "missing-root",
    "version-mismatch",
    "invalid-manifest"
  ]);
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

test("a missing requested root is distinct from a missing transitive dependency", () => {
  const result = evaluateCompositionScenario("missing-root");
  assert.equal(result.outcome, "missing-root");
  assert.match(result.explanation, /Requested root 50 is absent/);
  assert.deepEqual(result.loadOrder, []);
});

test("a resolved root with the wrong version is rejected before loading", () => {
  const result = evaluateCompositionScenario("version-mismatch");
  assert.equal(result.outcome, "version-mismatch");
  assert.match(result.explanation, /catalog provides 1.0.0/);
  assert.deepEqual(result.loadOrder, []);
});

test("duplicate manifest roots are rejected as an invalid manifest", () => {
  const result = evaluateCompositionScenario("invalid-manifest");
  assert.equal(result.outcome, "invalid-manifest");
  assert.match(result.explanation, /repeats root identity 70/);
  assert.deepEqual(result.loadOrder, []);
});
