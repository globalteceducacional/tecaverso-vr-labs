const fs = require("node:fs"),
  path = require("node:path"),
  assert = require("node:assert/strict");
const { pathToFileURL } = require("node:url");
const root = path.resolve(__dirname, "../../..");
const { openBrowser } = require(
  root + "/Tools/tecaverso-demo/node_modules/@remotion/renderer",
);
(async () => {
  const out = path.join(root, "GeneratedMedia/GDD/separacao-de-misturas");
  fs.mkdirSync(out, { recursive: true });
  const browser = await openBrowser("chrome", {
    browserExecutable: path.join(
      root,
      "Tools/tecaverso-demo/node_modules/.remotion/chrome-headless-shell/win64/chrome-headless-shell-win64/chrome-headless-shell.exe",
    ),
    logLevel: "error",
  });
  try {
    const page = await browser.newPage({
      context: () => null,
      logLevel: "error",
      indent: false,
      pageIndex: 0,
      onBrowserLog: null,
      onLog: () => {},
    });
    await page.setViewport({ width: 1190, height: 920, deviceScaleFactor: 1 });
    await page.goto({
      url: pathToFileURL(path.join(__dirname, "index.html")).href,
      timeout: 15000,
    });
    const capture = async (name) => {
      const { value: r } = await page
        ._client()
        .send("Page.captureScreenshot", { format: "png" });
      fs.writeFileSync(
        path.join(out, name + ".png"),
        Buffer.from(r.data, "base64"),
      );
    };
    await capture("bancada");
    await page.evaluate(() => document.querySelector("#lever").click());
    assert.match(
      await page.evaluate(() => document.querySelector("#message").textContent),
      /Encaixe/,
    );
    await capture("encaixe");
    await page.evaluate(() => {
      document.querySelectorAll("#samples button")[2].click();
      document.querySelector("#tools button").click();
      document.querySelector("#options button").click();
      document.querySelector("#lever").click();
      advance(0.47);
      document.querySelector("#lever").click();
    });
    await capture("filtracao");
    await page.evaluate(() => {
      document.querySelector("#lever").click();
      advance(1);
      document.querySelectorAll("#tools button")[2].click();
      document.querySelector("#options button").click();
      document.querySelector("#lever").click();
      advance(1);
      document.querySelector("#particles").click();
    });
    assert.match(
      await page.evaluate(() => document.querySelector("#result").textContent),
      /75,0 g/,
    );
    await capture("comparar");
    await page.evaluate(() => document.querySelector("#restart").click());
    await capture("confirmar");
    await page.evaluate(() => {
      document.querySelector("#confirm").click();
      document.querySelectorAll("#samples button")[3].click();
      document.querySelectorAll("#tools button")[3].click();
      document.querySelector("#spot").click();
      document.querySelectorAll("#options button")[1].click();
      document.querySelector("#lever").click();
      advance(1);
    });
    assert.match(
      await page.evaluate(() => document.querySelector("#result").textContent),
      /8,0 cm/,
    );
    await capture("cromatografia");
    await page.setViewport({ width: 375, height: 800, deviceScaleFactor: 1 });
    assert.equal(
      await page.evaluate(
        () => document.documentElement.scrollWidth <= innerWidth,
      ),
      true,
    );
    console.log(
      "6 estados capturados. Encaixe inválido, pausa, filtração e destilação em sequência, leitura em papel, reinício e largura móvel verificados.",
    );
  } finally {
    await browser.close({ silent: true });
  }
})().catch((e) => {
  console.error(e);
  process.exitCode = 1;
});
