(() => {
  const $ = id => document.getElementById(id);
  const potential = { Zn: -76, Fe: -44, Cu: 34 };
  const pieceIds = ["metalA", "solutionA", "metalB", "solutionB"];
  const state = { bridge: false, cables: false, closed: false, particles: false, reversed: false, detail: false };
  const volume = n => (Math.abs(n) / 100).toFixed(2).replace(".", ",");
  const voltage = n => (n === 0 ? "" : n > 0 ? "+" : "−") + volume(n) + " V";
  let toastTimer;
  function toast(message) {
    $("toast").textContent = message;
    $("toast").hidden = false;
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => $("toast").hidden = true, 2400);
  }
  function evaluate() {
    const a = $("metalA").value, b = $("metalB").value;
    if (pieceIds.some(id => !$(id).value)) return { why: "Encaixe as placas e os cartuchos nas duas semicélulas." };
    if (a !== $("solutionA").value || b !== $("solutionB").value) return { why: "O sulfato de cada semicélula deve corresponder ao metal da placa." };
    if (!state.bridge) return { why: "Encaixe a ponte salina para completar o caminho iônico." };
    if (!state.cables) return { why: "Conecte cada semicélula a um borne diferente." };
    const delta = potential[b] - potential[a];
    return { valid: true, delta, a, b, anode: delta ? (delta > 0 ? a : b) : null, cathode: delta ? (delta > 0 ? b : a) : null, current: state.closed && delta !== 0 };
  }
  function render() {
    const e = evaluate();
    for (const [suffix,side] of [["A","left"], ["B","right"]]) {
      const metal = $("metal"+suffix).value, salt = $("solution"+suffix).value;
      $(side+"Electrode").className = "electrode " + (metal || "off");
      $(side+"MetalLabel").textContent = metal;
      $(side+"SolutionLabel").textContent = salt ? salt+"SO₄" : "Recipiente "+suffix+" vazio";
      $(side+"Vessel").classList.toggle("ready", !!salt && salt === metal);
      $(side+"Vessel").dataset.salt=salt;
    }
    $("bridgeVisual").classList.toggle("off", !state.bridge);
    for (const wire of ["wireL","wireR"]) $(wire).classList.toggle("off", !state.cables);
    for (const [id,key] of [["bridge","bridge"],["cables","cables"],["switch","closed"],["particles","particles"],["probes","reversed"]])
      $(id).setAttribute("aria-pressed", state[key]);
    $("bridge").textContent = "Ponte salina · " + (state.bridge ? "encaixada" : "solta");
    $("cables").textContent = "Cabos · " + (state.cables ? "conectados" : "soltos");
    $("switchText").textContent = "Interruptor · " + (state.closed ? "fechado" : "aberto");
    $("lever").classList.toggle("closed",state.closed);
    $("particles").textContent = "Exibir fluxo · " + (state.particles ? "sim" : "não");
    $("probes").textContent = state.reversed ? "Ponteiras invertidas −/+" : "Inverter ponteiras ±";
    $("lamp").classList.toggle("on", !!e.current);
    $("lamp").setAttribute("aria-label", "Lâmpada "+(e.current ? "acesa" : "apagada"));
    $("lampText").textContent = e.current ? "Acesa" : "Apagada";
    $("flow").hidden = !(e.current && state.particles);
    // Mirror horizontal travel, preserving ion trajectories from the bridge into each solution.
    $("flow").classList.toggle("flipped", e.delta < 0);
    $("flowkey").textContent = e.current ? "e⁻: "+e.anode+" → "+e.cathode+" · K⁺ → cátodo · NO₃⁻ → ânodo" : "";
    $("meter").firstChild.textContent = e.valid ? voltage((state.reversed ? -1 : 1)*e.delta) : "— V";
    $("anode").textContent = e.valid ? e.anode || "Nenhum · metais iguais" : "—";
    $("cathode").textContent = e.valid ? e.cathode || "Nenhum · metais iguais" : "—";
    $("status").className = "status " + (e.valid ? "ok" : state.closed ? "bad" : "");
    $("status").textContent = e.valid ? e.current ? "Circuito fechado" : e.delta ? "Medição em circuito aberto" : "Mesmo metal · 0 V" : "Montagem incompleta";
    $("next").textContent = e.valid ? e.current ? "Siga as cargas no fio e na ponte. Compare com outro par." : e.delta ? "O voltímetro já mede a tensão. Feche a carga para acender a lâmpada." : "Experimente substituir uma semicélula." : e.why;
    if (!e.valid) state.detail = false;
    $("detailButton").disabled = !e.valid;
    $("detailButton").textContent = state.detail ? "Fechar consulta" : "Consultar semirreações";
    $("detail").hidden = !state.detail;
    if (state.detail) {
      $("detail").innerHTML = e.anode ? "<strong>Oxidação</strong><br>"+e.anode+" → "+e.anode+"²⁺ + 2e⁻<br><strong>Redução</strong><br>"+e.cathode+"²⁺ + 2e⁻ → "+e.cathode+"<br><strong>Reação global</strong><br>"+e.anode+" + "+e.cathode+"²⁺ → "+e.anode+"²⁺ + "+e.cathode+"<br>E° = "+volume(e.delta)+" V<br>25 °C · soluções ideais" : "Sem reação líquida. E° = 0,00 V.";
    }
  }
  for (const id of pieceIds) $(id).addEventListener("change", () => {
    const mate = id.startsWith("metal") ? "solution"+id.at(-1) : "metal"+id.at(-1);
    state.detail = false;
    if ($(id).value && $(mate).value && $(id).value !== $(mate).value) {
      $(id).value = ""; toast("Peça incompatível. Retire primeiro o par anterior.");
    }
    render();
  });
  for (const [id,key] of [["bridge","bridge"],["cables","cables"],["switch","closed"],["particles","particles"],["probes","reversed"],["detailButton","detail"]])
    $(id).addEventListener("click", () => {state[key]=!state[key];render();});
  function dialog(open) {
    $("dialog").hidden = !open;
    document.querySelector("main").inert = open;
    $(open ? "cancelReset" : "reset").focus();
  }
  $("reset").addEventListener("click", () => dialog(true));
  $("cancelReset").addEventListener("click", () => dialog(false));
  $("confirmReset").addEventListener("click", () => {
    for (const id of pieceIds) $(id).value = "";
    for (const key of Object.keys(state)) state[key]=false;
    dialog(false);render();toast("Montagem reiniciada.");
  });
  document.addEventListener("keydown", e => {if(e.key === "Escape" && !$("dialog").hidden)dialog(false);});
  $("hub").addEventListener("click", () => {
    document.querySelector("main").hidden=true;
    $("hubPreview").hidden=false;
    $("return").focus();
  });
  $("return").addEventListener("click", () => {
    $("hubPreview").hidden=true;document.querySelector("main").hidden=false;$("hub").focus();
  });
  const preset = new URLSearchParams(location.search).get("state");
  if (["incomplete","open","complete","detail","reset"].includes(preset)) {
    for (const [id,v] of [["metalA","Zn"],["metalB","Cu"],["solutionA","Zn"],["solutionB","Cu"]]) $(id).value=v;
    state.cables=true;state.closed=preset!=="open";state.bridge=preset!=="incomplete";
    state.detail=preset==="detail";state.particles=preset==="complete"||preset==="detail";
  }
  render();
  if (preset==="reset")dialog(true);
})();
