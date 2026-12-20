import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";

const root = new URL("../../docs/site/assembly-hall/", import.meta.url);
const submission = JSON.parse(await readFile(new URL("submission.json", root), "utf8"));
const proof = JSON.parse(await readFile(new URL("submission.proof.json", root), "utf8"));
const host = await readFile(new URL("index.html", root), "utf8");

test("Assembly Hall browser fixture is an exporter-produced Visualize v1 frame", () => {
  assert.equal(submission.schema, "visualize.browser-submission.v1");
  assert.equal(submission.source.sourceId, "FSM_COS.AssemblyHall.SceneFixture");
  assert.equal(submission.source.sourceRevision, 1);
  assert.equal(submission.source.sourceRevisionId, "10000000-0000-4000-8000-000000000003");
  assert.equal(submission.commands.length, 7);
  assert.equal(submission.geometries.length, 1);
  assert.equal(submission.materials.length, 3);
  assert.ok(submission.commands.every(command => command.entityId > 0 && command.partId > 0));
  assert.ok(submission.commands.every(command => ["interactive", "near"].includes(command.representation)));\n  assert.ok(submission.commands.some(command => command.representation === "interactive"));\n  assert.ok(submission.commands.some(command => command.representation === "near"));
});

test("Assembly Hall proof preserves StoryBuilder identity and honest maturity boundaries", () => {
  assert.equal(proof.storyBuilder.sceneId, "10000000-0000-4000-8000-000000000002");
  assert.equal(proof.storyBuilder.sceneRevisionId, "10000000-0000-4000-8000-000000000003");
  assert.equal(proof.storyBuilder.status, "readyForReview");
  assert.equal(proof.storyBuilder.beatStatus, "proposed");
  assert.equal(proof.renderer.snapshotType, "RenderSceneSnapshot");
  assert.equal(proof.renderer.frameType, "RenderFrame");
  assert.equal(proof.renderer.commandCount, 7);
  assert.match(proof.scope, /not yet an FPS locomotion host/);
  assert.match(proof.scope, /No FSM_Execution adapter/);
});

test("browser host delegates frame decoding and WebGPU manifestation to Visualize", () => {
  assert.match(host, /from "\.\/browser-submission\.mjs"/);
  assert.match(host, /from "\.\/browser-webgpu-backend\.mjs"/);
  assert.match(host, /parseVisualizerBrowserSubmission/);
  assert.match(host, /createVisualizerWebGpuBackend/);
  assert.match(host, /new ResizeObserver/);
  assert.match(host, /pagehide/);
});
