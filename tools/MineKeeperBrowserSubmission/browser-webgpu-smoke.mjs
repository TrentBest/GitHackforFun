import assert from "node:assert/strict";
import { createServer } from "node:http";
import { readFile, mkdir, stat, writeFile } from "node:fs/promises";
import { extname, resolve, sep } from "node:path";
import { pathToFileURL } from "node:url";

const visualizerRoot = resolve(process.env.VISUALIZE_ROOT ?? "./_dependencies/TheSingularityWorkshop.Visualize");
const fixture = resolve(visualizerRoot, process.env.MINEKEEPER_SUBMISSION_RELATIVE_PATH ?? "./artifacts/minekeeper-browser-submission.json");
const outputDirectory = resolve(process.env.MINEKEEPER_BROWSER_PROOF_DIR ?? "./artifacts/minekeeper-browser-proof");
const playwrightEntry = process.env.PLAYWRIGHT_MODULE_PATH;
assert.ok(playwrightEntry, "PLAYWRIGHT_MODULE_PATH must point to the installed Playwright module.");
const { chromium } = await import(pathToFileURL(playwrightEntry).href);
const submission = JSON.parse(await readFile(fixture, "utf8"));
assert.equal(submission.schema, "visualize.browser-submission.v1");
assert.ok(submission.source.sourceId, "The Mine Keeper session identity must be present.");
assert.ok(submission.commands.length > 0, "The exported frame must contain draw commands.");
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
    const filePath = resolve(visualizerRoot, "." + pathname);
    if (filePath !== visualizerRoot && !filePath.startsWith(visualizerRoot + sep)) {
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
  server.listen(8766, "127.0.0.1", resolveListen);
});

let browser;
try {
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
  await page.goto("http://127.0.0.1:8766/samples/ArrayFirstWorkload/WebGpuRunner/visualizer-frame.html", { waitUntil: "networkidle" });
  await page.locator("#submission").setInputFiles(fixture);
  const renderButton = page.getByRole("button", { name: "Render all commands" });
  await page.waitForFunction(() => {
    const button = document.querySelector("#render");
    const status = document.querySelector("#status")?.textContent ?? "";
    return (button && !button.disabled) || status.startsWith("Submission rejected:");
  }, null, { timeout: 30000 });
  const validationStatus = await page.locator("#status").textContent();
  assert.equal(await renderButton.isEnabled(), true, "Visualize browser decoder rejected the live Mine Keeper frame: " + validationStatus);
  await renderButton.click();
  await page.waitForFunction(() => {
    const status = document.querySelector("#status")?.textContent ?? "";
    return status.startsWith("SUBMITTED") || status.startsWith("Render failed:");
  }, null, { timeout: 30000 });
  const renderStatus = await page.locator("#status").textContent();
  assert.ok(renderStatus?.startsWith("SUBMITTED"), "Visualize WebGPU submission failed: " + renderStatus);
  assert.deepEqual(pageErrors, [], "The browser host raised an uncaught page error.");
  assert.ok(renderStatus.includes("source: " + submission.source.sourceId + " @ " + submission.source.sourceRevision));
  assert.ok(renderStatus.includes("ordered draw calls: " + submission.commands.length));
  assert.ok(renderStatus.includes("total indices: " + submission.commands.reduce((sum, command) => sum + command.indexCount, 0)));

  const screenshotPath = resolve(outputDirectory, "minekeeper-visualize-webgpu.png");
  await page.locator("#surface").screenshot({ path: screenshotPath });
  const screenshot = await stat(screenshotPath);
  assert.ok(screenshot.size > 1024, "The browser canvas screenshot is unexpectedly small.");
  const evidence = await page.evaluate(() => ({
    userAgent: navigator.userAgent,
    secureContext: isSecureContext,
    webGpuAvailable: Boolean(navigator.gpu),
    canvasWidth: document.querySelector("#surface").width,
    canvasHeight: document.querySelector("#surface").height,
    status: document.querySelector("#status").textContent
  }));
  assert.equal(evidence.webGpuAvailable, true);
  await writeFile(resolve(outputDirectory, "browser-proof.json"), JSON.stringify({
    schema: "gitHackforFun.minekeeper.visualize-webgpu-proof.v1",
    evidenceClass: "CHROMIUM_SWIFTSHADER_SOFTWARE_WEBGPU",
    source: submission.source,
    commandCount: submission.commands.length,
    indexCount: submission.commands.reduce((sum, command) => sum + command.indexCount, 0),
    screenshot: "minekeeper-visualize-webgpu.png",
    screenshotBytes: screenshot.size,
    ...evidence
  }, null, 2) + "\n");
  console.log("MINEKEEPER_WEBGPU_PIXEL_CAPTURE=" + screenshotPath);
  console.log("MINEKEEPER_WEBGPU_EVIDENCE=" + resolve(outputDirectory, "browser-proof.json"));
  console.log(evidence.status);
} finally {
  await browser?.close();
  await new Promise(resolveClose => server.close(resolveClose));
}
