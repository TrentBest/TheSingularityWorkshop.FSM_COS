import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";

const manifestUrl = new URL("../../docs/site/data/assembly-hall.storybuilder.v1.json", import.meta.url);
const manifest = JSON.parse(await readFile(manifestUrl, "utf8"));

const expectedBeatIds = [
  "20000000-0000-4000-8000-000000000001",
  "20000000-0000-4000-8000-000000000002",
  "20000000-0000-4000-8000-000000000003",
  "20000000-0000-4000-8000-000000000004",
  "20000000-0000-4000-8000-000000000005",
  "20000000-0000-4000-8000-000000000006",
  "20000000-0000-4000-8000-000000000007",
  "20000000-0000-4000-8000-000000000008",
  "20000000-0000-4000-8000-000000000009"
];

test("Assembly Hall consumer fixture preserves StoryBuilder scene identity and review state", () => {
  assert.equal(manifest.schema, "storybuilder.authored-scene-beat.v1");
  assert.equal(manifest.sceneId, "10000000-0000-4000-8000-000000000002");
  assert.equal(manifest.sceneRevisionId, "10000000-0000-4000-8000-000000000003");
  assert.equal(manifest.sceneRevisionNumber, 1);
  assert.equal(manifest.status, "readyForReview");
  assert.equal(manifest.captureMode, "beatByBeat");
  assert.equal(manifest.beats.length, 9);
  assert.deepEqual(manifest.beats.map(beat => beat.id), expectedBeatIds);
  assert.deepEqual(manifest.beats.map(beat => beat.sequence), [1, 2, 3, 4, 5, 6, 7, 8, 9]);
});

test("every proposed beat retains caption and accessibility text without inventing canon or media", () => {
  for (const beat of manifest.beats) {
    assert.equal(beat.status, "proposed", `beat ${beat.sequence} must remain proposed`);
    assert.deepEqual(beat.eventIds, []);
    assert.deepEqual(beat.mediaReferences, []);
    assert.ok(beat.textAlternatives.some(item => item.kind === "caption" && item.text.trim()));
    assert.ok(beat.textAlternatives.some(item => item.kind === "accessibilityDescription" && item.text.trim()));
  }
});

test("the authored proposal keeps the execution and registry truth boundaries explicit", () => {
  assert.match(manifest.beats[6].captureNote, /remains unimplemented/);
  assert.match(manifest.beats[7].captureNote, /selection metadata/);
  assert.match(manifest.beats[7].captureNote, /does not unload or dispose/);
});
