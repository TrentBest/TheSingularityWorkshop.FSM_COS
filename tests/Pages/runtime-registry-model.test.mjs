import test from "node:test";
import assert from "node:assert/strict";
import { createRuntimeRegistryModel } from "../../docs/site/runtime-registry-model.mjs";

const first = { runtimeId: 101, name: "Survey Console", version: "fixture-1" };
const second = { runtimeId: 202, name: "Archive Viewer", version: "fixture-1" };

test("registration retains multiple assemblies without activating either", () => {
  const registry = createRuntimeRegistryModel();
  assert.equal(registry.register(first), true);
  assert.equal(registry.register(second), true);
  assert.equal(registry.snapshot().activeRuntimeId, null);
  assert.deepEqual(registry.snapshot().assemblies.map(item => item.runtimeId), [101, 202]);
});

test("duplicate identity is rejected without replacing the retained assembly", () => {
  const registry = createRuntimeRegistryModel();
  registry.register(first);
  assert.equal(registry.register({ ...first, name: "Replacement" }), false);
  assert.equal(registry.snapshot().assemblies[0].name, "Survey Console");
});

test("explicit selection switches identities while retaining both assemblies", () => {
  const registry = createRuntimeRegistryModel();
  registry.register(first);
  registry.register(second);
  assert.equal(registry.activate(101), true);
  assert.equal(registry.activate(202), true);
  assert.equal(registry.snapshot().activeRuntimeId, 202);
  assert.equal(registry.snapshot().assemblies.length, 2);
});

test("failed selection preserves the previously selected runtime", () => {
  const registry = createRuntimeRegistryModel();
  registry.register(first);
  registry.activate(101);
  assert.equal(registry.activate(999), false);
  assert.equal(registry.snapshot().activeRuntimeId, 101);
});

test("clearing selection preserves every retained assembly", () => {
  const registry = createRuntimeRegistryModel();
  registry.register(first);
  registry.register(second);
  registry.activate(101);
  registry.clearActive();
  assert.equal(registry.snapshot().activeRuntimeId, null);
  assert.equal(registry.snapshot().assemblies.length, 2);
});

test("removing active selection clears it; removing inactive entry preserves selection", () => {
  const registry = createRuntimeRegistryModel();
  registry.register(first);
  registry.register(second);
  registry.activate(101);
  assert.equal(registry.remove(202), true);
  assert.equal(registry.snapshot().activeRuntimeId, 101);
  assert.equal(registry.remove(101), true);
  assert.equal(registry.snapshot().activeRuntimeId, null);
  assert.equal(registry.snapshot().assemblies.length, 0);
});

test("fixture validation rejects malformed runtime identities and names", () => {
  const registry = createRuntimeRegistryModel();
  assert.throws(() => registry.register({ runtimeId: Number.MAX_SAFE_INTEGER + 1, name: "bad" }), /safe integer/);
  assert.throws(() => registry.register({ runtimeId: 1, name: "  " }), /non-empty name/);
});
