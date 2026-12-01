using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Tecaverso.Liquids;

namespace Tecaverso.Labs.Chemistry.Solutions
{
    public sealed class SolutionsPHLab : MonoBehaviour
    {
        public LiquidPresentation[] liquids;
        public Transform[] mouths, sediment, graduation;
        public TMP_Text solutionReadout, phReadout, solutionStatus, phStatus, lens, question;
        public TitrationPlot plot;
        public GameObject modal;
        public CanvasGroup[] boards;
        public Button temperature, marks, particleView, guide, clearA, clearB, sample, indicator, ions, pause, reset, back, cancel, confirm;
        public SolutionTool probe;
        public readonly SaltSample[] vessels = {new(),new()};
        public readonly Titration titration = new();
        public bool Modal => modal && modal.activeSelf;
        bool warm, showMarks=true, showParticles, showIons, methyl;
        int step;
        Action pending;
        static readonly CultureInfo Pt = CultureInfo.GetCultureInfo("pt-BR");
        static string F(double value,int digits=1)=>value.ToString("F"+digits,Pt);
        const string PrepHint="Pegue um dosador, posicione a ponta sobre A ou B e aperte o gatilho.";
        const string PHHint="Mergulhe a sonda e solte-a no suporte. Dose para chegar à faixa de pH 6–8.";
        static readonly string[] Guide = {"Preparar · coloque 25 mL de água e 5 g de KCl em A.","Comparar · iguale os volumes em A e B e varie as massas de soluto.","Diluir · incline A sobre B, acione o gatilho e depois acrescente água a B."};
        void Start()
        {
            temperature.onClick.AddListener(()=>{warm=!warm;Refresh();});
            marks.onClick.AddListener(()=>{showMarks=!showMarks;Refresh();});
            particleView.onClick.AddListener(()=>{showParticles=!showParticles;Refresh();});
            guide.onClick.AddListener(()=>solutionStatus.text=Guide[step++%Guide.Length]);
            clearA.onClick.AddListener(()=>Ask("Esvaziar o béquer A?",()=>Empty(0),0));
            clearB.onClick.AddListener(()=>Ask("Esvaziar o béquer B?",()=>Empty(1),0));
            sample.onClick.AddListener(()=>Ask("Trocar a amostra e iniciar uma nova curva?",()=>Restart(true),1));
            indicator.onClick.AddListener(()=>{methyl=!methyl;Refresh();});
            ions.onClick.AddListener(()=>{showIons=!showIons;Refresh();});
            pause.onClick.AddListener(()=>{titration.Pause();phStatus.text=titration.Paused?"Leitura pausada. Retome para dosar.":PHHint;Refresh();});
            reset.onClick.AddListener(()=>Ask("Descartar a amostra e reiniciar esta curva?",()=>Restart(false),1));
            back.onClick.AddListener(()=>Ask("Sair da sala e voltar ao Hub?",()=>SceneManager.LoadSceneAsync("Assets/_Project/Hub/Scenes/Hub.unity"),2));
            cancel.onClick.AddListener(()=>Finish(false));confirm.onClick.AddListener(()=>Finish(true));
            solutionStatus.text=PrepHint;phStatus.text=PHHint;
            plot.series=titration;
            Refresh();
        }
        void Update()
        {
            if (!probe || Modal) return;
            Vector3 p=mouths[2].InverseTransformPoint(probe.tip.position);
            var fluid=liquids[2];var local=fluid.transform.InverseTransformPoint(probe.tip.position);
            bool under = p.x*p.x+p.z*p.z<.10f*.10f && local.y>=fluid.localBounds.min.y && probe.tip.position.y<=fluid.SurfaceY;
            if(under!=titration.Immersed){titration.Immerse(under);Refresh();}
        }
        void Ask(string text,Action action,int board)
        {
            if(Modal)return;
            pending=action;question.text=text;
            var t=boards[board].transform;
            modal.transform.SetPositionAndRotation(t.position-t.forward*.045f,t.rotation);
            foreach(var group in boards){group.interactable=false;group.blocksRaycasts=false;}
            boards[board].alpha=0;
            modal.SetActive(true);
        }
        void Finish(bool accepted)
        {
            var action=pending;pending=null;modal.SetActive(false);
            foreach(var group in boards){group.interactable=true;group.blocksRaycasts=true;group.alpha=1;}
            if(accepted)action?.Invoke();
        }
        void Empty(int i){vessels[i].Clear();solutionStatus.text="Béquer "+(i==0?"A":"B")+" esvaziado.";Refresh();}
        void Restart(bool swap){titration.Restart(swap);phStatus.text=PHHint;Refresh();}
        public bool Use(SolutionTool tool)
        {
            if(Modal)return false;
            if(tool.kind==ToolKind.Probe)return false;
            bool phTool=tool.kind==ToolKind.Pipette||tool.kind==ToolKind.Burette;
            var status=phTool?phStatus:solutionStatus;
            int target=-1;
            for(int i=phTool?2:0;i<(phTool?3:2);i++){
                if((tool.kind==ToolKind.A&&i==0)||(tool.kind==ToolKind.B&&i==1))continue;
                var p=mouths[i].InverseTransformPoint(tool.tip.position);
                if(p.x*p.x+p.z*p.z<=.155f*.155f && p.y>=-.08f && p.y<=.30f){target=i;break;}
            }
            if(target<0){status.text=phTool?"Aproxime a ponta da boca da amostra de pH.":"Posicione a saída sobre o béquer de destino.";return false;}
            bool ok;
            if(phTool){
                int before=titration.Added;
                ok=titration.Dose(tool.kind==ToolKind.Pipette?1:5);
                status.text=!ok?(titration.Paused?"Retome a leitura para dosar.":"Capacidade atingida. Reinicie a amostra.") : titration.Immersed && titration.PH>=6 && titration.PH<=8?"Faixa-alvo atingida · pH entre 6 e 8.":"Dose adicionada · "+(titration.Added-before)+" mL.";
            }else{
                var v=vessels[target];
                switch(tool.kind){
                    case ToolKind.Water:
                        int before=v.Volume;ok=v.Water();status.text=ok?"Água adicionada · "+(v.Volume-before)+" mL.":"Béquer cheio. Transfira uma porção.";break;
                    case ToolKind.NaCl:case ToolKind.KCl:
                        ok=v.Dose(tool.kind==ToolKind.KCl?Salt.KCl:Salt.NaCl);status.text=!ok?"Use outro béquer para um sal diferente.":v.Mass>v.Dissolved(warm)?"Há sólido no fundo. Compare o limite de solubilidade.":"5 g de sal dissolvidos.";break;
                    default:
                        if(Vector3.Angle(tool.transform.up,Vector3.up)<48){status.text="Incline o béquer sobre a outra amostra para decantar.";return false;}
                        int volume=vessels[1-target].Pour(v,warm);ok=volume>0;
                        status.text=ok?"Transferidos "+volume+" mL de solução. O depósito ficou na origem.":"Confira a origem, a capacidade e a compatibilidade dos sais.";break;
                }
            }
            Refresh();return ok;
        }
        public void Refresh()
        {
            string readout="";
            string particles="Mesmo volume de solução";
            for(int i=0;i<2;i++){
                var v=vessels[i];var id=i==0?"A":"B";double dissolved=v.Dissolved(warm),excess=v.Mass-dissolved;
                liquids[i].fill=v.Volume/(float)SaltSample.Capacity;
                sediment[i].gameObject.SetActive(excess>.0001);
                var s=sediment[i].localScale;s.y=Mathf.Clamp((float)excess*.0015f,.002f,.04f);sediment[i].localScale=s;
                graduation[i].gameObject.SetActive(showMarks);
                readout+=id+" · "+(v.SaltType==Salt.None?(v.Volume==0?"vazio":"água"):v.SaltType.ToString())+" · "+v.Volume+" mL · "+(v.Volume==0?"—":F(v.Concentration(warm)))+" g/L\n"+F(v.Mass)+" g totais · "+F(dissolved)+" g dissolvidos · "+F(excess)+" g sólidos\n";
                particles+="     "+id+" ["+new string('•',Mathf.CeilToInt((float)v.Concentration(warm)/40))+"]";
            }
            solutionReadout.text=readout.TrimEnd();lens.gameObject.SetActive(showParticles);lens.text=particles;
            var p=titration.PH;int band=p<(methyl?3.1:6)?0:p>(methyl?4.4:7.6)?2:1;
            string[] names=methyl?MethylColors:BromoColors;
            liquids[2].tint=(methyl?MethylTints:BromoTints)[band];liquids[2].fill=(20+titration.Added)/60f;
            foreach(var liquid in liquids)liquid.Refresh(0);
            phReadout.text=(titration.AcidFirst?"Amostra: 20 mL HCl · titulante: NaOH":"Amostra: 20 mL NaOH · titulante: HCl")+" · 0,010 mol/L · 25 °C\n"+titration.Added+" mL dosados · "+(titration.Immersed?"pH "+F(p,2):"Sonda fora da amostra")+"\n"+(methyl?"Alaranjado de metila (3,1–4,4)":"Azul de bromotimol (6,0–7,6)")+" · "+names[band]+(showIons?"\n"+(p<6.99?"Excesso de H₃O⁺":p>7.01?"Excesso de OH⁻":"Sem excesso de ácido ou base"):"");
            Label(temperature,warm?"40 °C":"20 °C");Label(marks,showMarks?"Marcas · sim":"Marcas · não");Label(particleView,showParticles?"Lupa · sim":"Lupa · não");Label(ions,showIons?"Íons · sim":"Íons · não");Label(pause,titration.Paused?"Continuar":"Pausar");
            plot.SetVerticesDirty();
        }
        static readonly string[] MethylColors={"vermelho","laranja","amarelo"},BromoColors={"amarelo","verde","azul"};
        static readonly Color[] MethylTints={new(.84f,.22f,.22f),new(.92f,.48f,.14f),new(.95f,.85f,.16f)},BromoTints={new(.95f,.85f,.16f),new(.22f,.74f,.39f),new(.15f,.44f,.93f)};
        static void Label(Button b,string text)=>b.GetComponentInChildren<TMP_Text>().text=text;
    }
}
