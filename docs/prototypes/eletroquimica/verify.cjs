// Recreate the six offline GDD views and exercise the signed instrument.
const path = require("node:path");
const fs = require("node:fs");
const assert = require("node:assert/strict");
const { pathToFileURL } = require("node:url");
const root = path.resolve(__dirname, "../../..");
const tool = path.join(root, "Tools/tecaverso-demo/node_modules");
const { openBrowser } = require(path.join(tool, "@remotion/renderer"));
const output = path.join(root, "GeneratedMedia/GDD/eletroquimica");
(async () => {
  const browser = await openBrowser("chrome", {
    browserExecutable: path.join(tool, ".remotion/chrome-headless-shell/win64/chrome-headless-shell-win64/chrome-headless-shell.exe"),
    logLevel: "error",
  });
  try {
    const page = await browser.newPage({ context: () => null, logLevel: "error", indent: false, pageIndex: 0, onBrowserLog: null, onLog: () => {} });
    await page.setViewport({ width: 1440, height: 960, deviceScaleFactor: 1 });
    fs.mkdirSync(output, { recursive: true });
    for (const state of ["entry", "incomplete", "open", "complete", "detail", "reset"]) {
      await page.goto({ url: pathToFileURL(path.join(__dirname, "index.html")).href + "?state=" + state, timeout: 15000 });
      await page.evaluate(() => document.fonts.ready);
      const view = await page.evaluate(() => ({
        reading: document.querySelector("#meter").firstChild.textContent,
        light: document.querySelector("#lamp").classList.contains("on"),
        modal: !document.querySelector("#dialog").hidden,
        height: document.documentElement.scrollHeight,
      }));
      assert.equal(view.reading, ["entry", "incomplete"].includes(state) ? "— V" : "+1,10 V");
      assert.equal(view.light, ["complete", "detail", "reset"].includes(state));
      assert.equal(view.modal, state === "reset");
      const { value } = await page._client().send("Page.captureScreenshot", {
        format: "png", captureBeyondViewport: true, clip: { x: 0, y: 0, width: 1440, height: view.height, scale: 1 },
      });
      fs.writeFileSync(path.join(output, state + ".png"), Buffer.from(value.data, "base64"));
    }
    const trials = await page.evaluate(() => {
      const $ = id => document.getElementById(id);
      $("cancelReset").click();
      const result = [];
      for (const a of ["Zn","Fe","Cu"]) for (const b of ["Zn","Fe","Cu"]) {
        for(const id of ["metalA","metalB","solutionA","solutionB"]) $(id).value="";
        for (const [id,v] of [["metalA",a],["solutionA",a],["metalB",b],["solutionB",b]]) {
          $(id).value=v; $(id).dispatchEvent(new Event("change"));
        }
        const normal = $("meter").firstChild.textContent; $("probes").click();
        result.push([a,b,normal,$("meter").firstChild.textContent,$("lamp").classList.contains("on")]); $("probes").click();
      }
      return result;
    });
    const p = {Zn:-76,Fe:-44,Cu:34};
    const format = n => (n===0?"":n>0?"+":"−")+(Math.abs(n)/100).toFixed(2).replace(".",",")+" V";
    for (const [a,b,direct,reverse,on] of trials) {
      assert.equal(direct,format(p[b]-p[a])); assert.equal(reverse,format(p[a]-p[b])); assert.equal(on,a!==b);
    }
    const controls=await page.evaluate(()=>{
      const $=id=>document.getElementById(id);
      $("solutionA").value="Zn";$("solutionA").dispatchEvent(new Event("change"));
      const bad=$("solutionA").value==="" && $("meter").firstChild.textContent==="— V";
      $("reset").click();$("cancelReset").click();const canceled=$("metalA").value==="Cu";
      $("reset").click();$("confirmReset").click();const reset=$("metalA").value==="" && $("dialog").hidden;
      $("hub").click();const hub=!$("hubPreview").hidden;$("return").click();
      return {bad,canceled,reset,hub,returned:$("hubPreview").hidden};
    });
    assert.deepEqual(controls,{bad:true,canceled:true,reset:true,hub:true,returned:true});
    console.log("Eletroquímica: seis vistas, nove pares nas duas polaridades, incompatibilidade, reinício e saída.");
  } finally { await browser.close({silent:true}); }
})().catch(e => { console.error(e); process.exitCode=1; });
