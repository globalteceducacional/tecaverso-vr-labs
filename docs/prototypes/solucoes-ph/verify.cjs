const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const { pathToFileURL } = require("node:url");
const root = path.resolve(__dirname, "../../..");
const modules = path.join(root, "Tools/tecaverso-demo/node_modules");
const out = path.join(root, "GeneratedMedia/GDD/solucoes-ph");
const {openBrowser} = require(path.join(modules, "@remotion/renderer"));
(async () => {
  fs.mkdirSync(out, {recursive:true});
  const browser = await openBrowser("chrome", {logLevel:"error", browserExecutable:path.join(modules,".remotion/chrome-headless-shell/win64/chrome-headless-shell-win64/chrome-headless-shell.exe")});
  try {
    const page = await browser.newPage({context:()=>null, logLevel:"error", indent:false,pageIndex:0,onBrowserLog:null,onLog:()=>{}});
    await page.setViewport({width:1440,height:1000,deviceScaleFactor:1});
    await page.goto({url:pathToFileURL(path.join(__dirname,"index.html")).href, timeout:15000});
    const click = (...ops)=>page.evaluate(steps=>steps.forEach(op=>document.querySelector('[data-op="'+op+'"]').click()),ops);
    const read = id=>page.evaluate(i=>document.getElementById(i).textContent,id);
    async function snap(name) {
      const {value:r} = await page._client().send("Page.captureScreenshot",{format:"png",captureBeyondViewport:true});
      fs.writeFileSync(path.join(out,name+".png"),Buffer.from(r.data,"base64"));
    }
    await snap("entrada");
    await click("water","kcl","kcl","pour","select1","water","particles");
    assert.match(await read("mass"),/35 mL/);
    await snap("preparo");
    await click("nacl");
    assert.match(await read("prepMessage"),/outro frasco/);
    await snap("recusa");
    await click("probe","large","large","large","large","ions");
    assert.match(await read("probe"),/7,00/);
    await click("small","pause","small");
    assert.match(await read("phMessage"),/Retome/);
    await snap("leitura");
    await click("reset");
    await snap("confirmacao");
    await click("cancel");
    assert.match(await read("reading"),/21 mL/);
    await click("reset","confirm","sample","confirm");
    assert.match(await read("probe"),/12,00/);
    console.log("Dosagem, transferência, recusa, equivalência, ultrapassagem, pausa e confirmação verificadas. Cinco prévias salvas.");
  } finally {await browser.close({silent:true});}
})().catch(err=>{console.error(err);process.exitCode=1;});
