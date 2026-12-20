import assert from "node:assert/strict";
import { createServer } from "node:http";
import { readFile, mkdir, stat, writeFile } from "node:fs/promises";
import { extname, resolve, sep } from "node:path";
import { pathToFileURL } from "node:url";

const siteRoot = resolve("docs/site");
const outputDirectory = resolve(siteRoot, "assembly-hall");
const playwrightEntry = process.env.PLAYWRIGHT_MODULE_PATH;
assert.ok(playwrightEntry, "PLAYWRIGHT_MODULE_PATH must point to the installed Playwright ESM entry.");
await mkdir(outputDirectory, { recursive: true });

const mimeTypes = new Map([
  [".html", "text/html; charset=utf-8"],
  [".mjs", "text/javascript; charset=utf-8"],
  [".js", "text/javascript; charset=utf-8"],
  [".json", "application/json; charset=utf-8"]
]);
const server = createServer(async (request, response) => {
  try {
    const pathname = decodeURIComponent(new URL(request.url, "http://localhost").pathname);
    const requestedPath = resolve(siteRoot, "." + pathname);
    const filePath = pathname.endsWith("/") ? resolve(requestedPath, "index.html") : requestedPath;
    if (filePath !== siteRoot && !filePath.startsWith(siteRoot + sep)) {
      response.writeHead(403).end("Forbidden");
      return;
    }
    const bytes = await readFile(filePath);
    response.writeHead(200, { "content-type": mimeTypes.get(extname(filePath)) ?? "application/octet-stream" });
    response.end(bytes);
  } catch {
    response.writeHead(404).end("Not found");
  }
});
await new Promise((resolveListen, reject) => {
  server.once("error", reject);
  server.listen(8765, "127.0.0.1", resolveListen);
});

let browser;
try {
  const { chromium } = await import(pathToFileURL(playwrightEntry).href);
  browser = await chromium.launch({
    headless: true,
    args: [
      "--enable-unsafe-webgpu",
      "--enable-unsafe-swiftshader",
      "--enable-features=Vulkan",
      "--enable-gpu",
      "--use-angle=swiftshader",
      "--use-vulkan=swiftshader",
      "--use-webgpu-adapter=swiftshader"
    ]
  });
  const page = await browser.newPage({ viewport: { width: 1440, height: 1000 }, deviceScaleFactor: 1 });
  const pageErrors = [];
  page.on("pageerror", error => pageErrors.push(error.message));
  await page.goto("http://127.0.0.1:8765/assembly-hall/", { waitUntil: "networkidle" });
  await page.waitForFunction(() => {
    const status = document.querySelector("#status")?.textContent ?? "";
    return status.startsWith("SUBMITTED") || status.startsWith("RENDER FAILED:");
  }, null, { timeout: 30000 });
  const status = await page.locator("#status").textContent();
  assert.ok(status?.startsWith("SUBMITTED"), "Visualize browser render failed: " + status);
  assert.match(status, /source: FSM_COS\.AssemblyHall\.SceneFixture @ revision 1/);
  assert.match(status, /ordered draw calls: 7/);
  assert.match(status, /total indices: 252/);
  assert.deepEqual(pageErrors, [], "The browser host raised an uncaught page error.");

  const evidenceDirectory = resolve(outputDirectory, "evidence");
  await mkdir(evidenceDirectory, { recursive: true });
  const screenshotPath = resolve(evidenceDirectory, "assembly-hall-webgpu.png");
  await page.locator("#surface").screenshot({ path: screenshotPath });
  const screenshot = await stat(screenshotPath);
  assert.ok(screenshot.size > 1024, "The browser canvas screenshot is unexpectedly small.");

  const browserEvidence = await page.evaluate(() => ({
    userAgent: navigator.userAgent,
    secureContext: isSecureContext,
    webGpuAvailable: Boolean(navigator.gpu),
    canvasWidth: document.querySelector("#surface").width,
    canvasHeight: document.querySelector("#surface").height,
    status: document.querySelector("#status").textContent
  }));
  assert.equal(browserEvidence.webGpuAvailable, true);
  await writeFile(resolve(outputDirectory, "browser-evidence.json"), JSON.stringify({
    schema: "fsm-cos.assembly-hall.browser-webgpu-evidence.v1",
    source: "FSM_COS.AssemblyHall.SceneFixture@1",
    screenshot: "evidence/assembly-hall-webgpu.png",
    screenshotBytes: screenshot.size,
    ...browserEvidence
  }, null, 2) + "\n");
  console.log("ASSEMBLY_HALL_BROWSER_PIXEL_CAPTURE=" + screenshotPath);
  console.log("ASSEMBLY_HALL_BROWSER_EVIDENCE=" + resolve(outputDirectory, "browser-evidence.json"));
  console.log(status);
} finally {
  await browser?.close();
  await new Promise(resolveClose => server.close(resolveClose));
}
