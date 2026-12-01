const $=id=>document.getElementById(id);
const fresh=()=>({v:0,m:0,s:""});
const salts=[fresh(),fresh()], curve=[];
let active=0,temp=20,marks=true,particles=false,ions=false,intro=0,added=0,acid=true,inSample=false,paused=false,indicator=0,destructive="";
const f=(x,d=1)=>x.toLocaleString("pt-BR",{minimumFractionDigits:d,maximumFractionDigits:d});
const dissolved=b=>Math.min(b.m,b.v*(b.s==="KCl"?(temp===20?.34:.40):.36));
const ph=()=>{const q=(20-added)*(acid?1:-1)*.01/(20+added);const mag=(Math.abs(q)+Math.sqrt(q*q+4e-14))/2;return q>=0?-Math.log10(mag):14+Math.log10(mag)};
function record(){if(inSample&&!paused&&!curve.some(p=>p[0]===added))curve.push([added,ph()]);}
function status(id,msg){$(id).textContent=msg;}
function render(){
 const b=salts[active];for(let i=0;i<2;i++){const be=salts[i],el=$("jar"+i);el.classList.toggle("nomarks",!marks);el.firstElementChild.style.height=(be.v/2)+"%";el.lastElementChild.style.height=Math.min(13,(be.m-dissolved(be))*1.4)+"px";}
 $("mass").innerHTML=salts.map((be,i)=>`<b>${i?"B":"A"} · ${be.s||"Água"} · ${be.v} mL</b> · ${f(be.m)} g no total · ${f(dissolved(be))} g dissolvidos · ${be.v?f(1000*dissolved(be)/be.v)+" g/L":"— g/L"}`).join("<br>")+`<br>${temp} °C · sólido no fundo de ${active?"B":"A"}: ${f(b.m-dissolved(b))} g`;
 $("lens").hidden=!particles;$("lens").textContent="Mesmo volume · A "+("•".repeat(salts[0].v?Math.ceil(12*dissolved(salts[0])/salts[0].v):0)||"—")+" / B "+("•".repeat(salts[1].v?Math.ceil(12*dissolved(salts[1])/salts[1].v):0)||"—");
 const p=ph(),low=indicator?3.1:6,high=indicator?4.4:7.6,shade=p<low?0:p>high?2:1;
 const colors=indicator?["#c45453","#dd8e4e","#e2d878"]:["#e1d56d","#75b689","#6096ca"];
 $("phjar").firstElementChild.style.background=colors[shade];$("phjar").firstElementChild.style.height=((20+added)/.6)+"%";
 $("probe").textContent=!inSample?"Fora da amostra":(paused?"Pausa · ":"")+"pH "+f(p,2);
 $("reading").innerHTML=`<b>${acid?"HCl + NaOH":"NaOH + HCl"}</b> · ${added} mL dosados · ${indicator?"Alaranjado de metila (3,1–4,4)":"Azul de bromotimol (6,0–7,6)"}<br>Indicador ${(indicator?["vermelho","laranja","amarelo"]:["amarelo","verde","azul"])[shade]}${ions?" · "+(p<6.99?"Excesso de H₃O⁺":p>7.01?"Excesso de OH⁻":"Sem excesso ácido/base"):""}`;
 const pts=curve.map(([x,y])=>(25+x*4.5)+","+(111-y*6.1)).join(" ");
 $("plot").innerHTML=`<path d="M24 15V112H207" fill="none" stroke="#182c44"/><g fill="#20334b" font-size="11"><text x="5" y="22">pH</text><text x="0" y="112">0</text><text x="1" y="33">14</text><text x="73" y="133">Titulante (mL)</text><text x="191" y="124">40</text></g><polyline points="${pts}" fill="none" stroke="#7746ab" stroke-width="2.4"/>${curve.map(([x,y])=>`<circle cx="${25+x*4.5}" cy="${111-y*6.1}" r="2.4" fill="#7746ab"/>`).join("")}`;
 for(const [op,val] of Object.entries({select0:active===0,select1:active===1,marks,particles,ions,pause:paused,probe:inSample}))document.querySelector('[data-op="'+op+'"]').setAttribute("aria-pressed",val);
}
function execute(op){const b=salts[active],other=salts[1-active];const prep=t=>status("prepMessage",t),msg=t=>status("phMessage",t);
 if(op==="select0"||op==="select1")active=op==="select1"?1:0;
 else if(op==="water"){if(b.v>=200)prep("Frasco cheio. Transfira uma porção antes de adicionar água.");else {const amount=Math.min(25,200-b.v);b.v+=amount;prep("Água adicionada · "+amount+" mL.");}}
 else if(op==="nacl"||op==="kcl"){const salt=op==="nacl"?"NaCl":"KCl";if(b.s&&b.s!==salt)prep("Use o outro frasco ou esvazie este antes de trocar o sal.");else {b.s=salt;b.m+=5;prep(b.m>dissolved(b)?"Há sólido no fundo. Compare o limite e a massa dissolvida.":"Dose de 5 g dissolvida.");}}
 else if(op==="pour"){if(!b.v||other.v===200)prep("Confira o volume da origem e o espaço no destino.");else if(other.s&&b.s&&other.s!==b.s)prep("As amostras contêm sais diferentes.");else{const amount=Math.min(10,b.v,200-other.v),mass=amount*dissolved(b)/b.v;other.v+=amount;other.m+=mass;if(mass>0)other.s=b.s;b.v-=amount;b.m-=mass;if(b.m<1e-8){b.m=0;b.s="";}prep("Porção transferida. Adicione água ao destino e compare as concentrações.");}}
 else if(op==="temp")temp=temp===20?40:20;else if(op==="marks")marks=!marks;else if(op==="particles")particles=!particles;
 else if(op==="guide")prep(["Prepare A com 25 mL de água e 5 g de KCl.","Compare A e B à mesma temperatura.","Verta 10 mL de A em B e dilua B com água."][intro++%3]);
 else if(op==="probe"){inSample=!inSample;record();}else if(op==="pause"){paused=!paused;record();msg(paused?"Leitura pausada. Retome para dosar.":"Leitura retomada.");}
 else if(op==="small"||op==="large"){if(paused)msg("Retome a leitura para dosar.");else if(added===40)msg("Amostra cheia. Reinicie para repetir.");else{added+=Math.min(op==="small"?1:5,40-added);record();msg(ph()>=6&&ph()<=8?"Faixa-alvo atingida.":"Volume adicionado. Compare a cor com o valor medido.");}}
 else if(op==="indicator")indicator=1-indicator;else if(op==="ions")ions=!ions;
 else if(["empty","reset","sample","hub"].includes(op)){destructive=op;$("question").textContent={empty:"Esvaziar o frasco "+(active?"B":"A")+"?",reset:"Reiniciar a amostra de pH?",sample:"Trocar a amostra e iniciar outra curva?",hub:"Sair do laboratório?"}[op];$("modal").showModal();}
 else if(op==="cancel"){$("modal").close();destructive="";}
 else if(op==="confirm"){$("modal").close();if(destructive==="empty"){salts[active]=fresh();prep("Frasco esvaziado.");}else if(destructive==="hub"){location.href="../../gdd-quimica.md";return;}else{if(destructive==="sample")acid=!acid;added=0;paused=false;curve.length=0;record();msg("Nova amostra disponível.");}destructive="";}render();}
document.querySelectorAll("[data-op]").forEach(button=>button.onclick=()=>execute(button.dataset.op));render();
