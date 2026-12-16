import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const failures = [];
try {
  const page = await browser.newPage({ viewport: { width: 1280, height: 900 } });
  page.on("pageerror", error => failures.push(error.message));
  page.on("console", message => {
    if (message.type() === "error") failures.push(message.text());
  });

  const response = await page.goto("http://127.0.0.1:4173/Card-Strategy/", { waitUntil: "networkidle" });
  if (!response?.ok()) throw new Error(`HTTP load failed: ${response?.status()}`);

  await page.getByText("記録図書館").first().waitFor();
  await page.locator(".speed-die").first().click();
  await page.locator(".page-card").first().click();
  await page.locator(".intent-die").first().click();
  await page.locator(".clash-card").first().waitFor();
  await page.locator(".win-rate strong").waitFor();

  const confirm = page.getByRole("button", { name: "この割り当てを確定" });
  if (await confirm.isDisabled()) throw new Error("Assignment confirm should be enabled");
  await confirm.click();
  await page.getByText(/割り当てを仮確定しました/).waitFor();

  await page.getByRole("button", { name: "計画をリセット" }).click();
  await page.locator(".empty-clash").waitFor();

  await page.setViewportSize({ width: 390, height: 844 });
  await page.reload({ waitUntil: "networkidle" });
  await page.locator(".battle-screen").waitFor();
  await page.locator(".speed-die").first().click();
  await page.locator(".page-card").first().click();
  await page.locator(".intent-die").first().click();
  await page.locator(".clash-card").first().waitFor();

  if (failures.length) throw new Error("Browser console/page errors: " + failures.join(" | "));
  console.log("PASS: desktop load, die/page/target selection, win-rate display, assignment, reset, mobile load and selection.");
} finally {
  await browser.close();
}
