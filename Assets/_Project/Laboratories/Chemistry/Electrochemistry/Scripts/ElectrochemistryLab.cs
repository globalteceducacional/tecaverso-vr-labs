using System;
using Tecaverso.Interaction;
using Tecaverso.Liquids;
using Tecaverso.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Content.Interaction;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Tecaverso.Labs.Chemistry.Electrochemistry
{
    public sealed class ElectrochemistryLab : MonoBehaviour
    {
        public ElectrochemicalPiece[] pieces, plugs;
        public ElectrochemicalSocket[] sockets;
        public ElectrochemicalFlow[] wires, ions;
        public LiquidPresentation liquidA, liquidB;
        public XRLever load, reverse;
        public XRSimpleInteractable flowKey, resetKey;
        public bool FlowVisible { get; private set; }
        public XRSimpleInteractable[] rims;
        public TMP_Text reading, status, roles, chemistry, loadLabel, flowLabel, redLabel;
        public Button consult, close, cancel, confirm, back;
        public GameObject operatingPanel, detailsPanel, resetPanel;
        public Renderer bulb;
        public Light glow;
        public Material unlitBulb, litBulb;
        public CellReading Reading { get; private set; }
        public bool Modal => UIVisibility.IsVisible(resetPanel);
        bool leaving, wasConsulting;
        void Start()
        {
            consult.onClick.AddListener(ShowDetail); close.onClick.AddListener(HideDetail);
            flowKey.selectEntered.AddListener(_=>ToggleFlow());resetKey.selectEntered.AddListener(_=>AskReset());
            cancel.onClick.AddListener(CancelReset);
            confirm.onClick.AddListener(ResetStation);back.onClick.AddListener(Back);
            foreach (var lever in new[]{load,reverse}){
                lever.onLeverActivate.AddListener(Refresh);lever.onLeverDeactivate.AddListener(Refresh);
            }
            foreach(var rim in rims) rim.selectEntered.AddListener(OnInspect);
            Refresh();
        }
        public void ToggleFlow(){if(!Modal){FlowVisible=!FlowVisible;Refresh();}}
        void OnInspect(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs e)
        {
            if(Modal) return;
            if(Reading.measurable) ShowDetail();
            else status.text="Cada placa precisa do sulfato do mesmo metal. Use os encaixes identificados.";
        }
        public bool Accepts(ElectrochemicalSocket socket,ElectrochemicalPiece piece)
        {
            if (Modal || socket.Occupant || !piece || piece.lab!=this) return false;
            int i=(int)socket.role;
            if (i>=5) return piece.kind==PieceKind.Plug;
            if (i==4) return piece.kind==PieceKind.Bridge;
            if (piece.kind!=(i%2==0?PieceKind.Electrode:PieceKind.Cartridge)) return false;
            var mate=sockets[i^1].Occupant;
            return !mate || mate.metal==piece.metal;
        }
        public void Remove(ElectrochemicalPiece p)
        {
            if(!p.Docked) return;
            p.Docked.Occupant=null; p.Docked=null;
            Refresh();
        }
        public ElectrochemicalSocket Nearest(Vector3 position)
        {
            ElectrochemicalSocket closest=null; float best=.205f;
            foreach(var socket in sockets){
                float dist=Vector3.Distance(socket.transform.position,position);
                if(dist<best){best=dist;closest=socket;}
            }
            return closest;
        }
        public void Guide(ElectrochemicalPiece p,ElectrochemicalSocket s)
        {
            if(s){
                status.text=Accepts(s,p)?"Solte para encaixar em "+s.name+"."
                    :s.Occupant?"Este encaixe está ocupado.":"Use o encaixe indicado para esta peça.";
                return;
            }
            status.text=p.kind==PieceKind.Electrode?"Leve a placa ao centro de um recipiente."
                :p.kind==PieceKind.Cartridge?"Leve o cartucho ao colar ao lado do recipiente A ou B."
                :p.kind==PieceKind.Bridge?"Alinhe a ponte com o berço entre os recipientes."
                :"Ligue cada cabo a um terminal da semicélula e a um borne da estação.";
        }
        public void Release(ElectrochemicalPiece p)
        {
            if (Modal){p.Anchor(p.home,true);return;}
            ElectrochemicalSocket closest=Nearest(p.transform.position);
            if(closest && DockPiece(p,closest)) return;
            p.Anchor(p.home,true);
            if(closest) status.text=closest.Occupant?"Encaixe ocupado. Retire primeiro a peça instalada."
                :"Peça incompatível. Confira o tipo de encaixe e o símbolo do metal.";
            else Refresh();
        }
        public bool DockPiece(ElectrochemicalPiece p,ElectrochemicalSocket s)
        {
            if(p.Docked || !Accepts(s,p)) return false;
            s.Seat(p);s.Occupant=p;p.Docked=s;p.Anchor(s.transform,true);
            Refresh(); return true;
        }
        Metal In(Dock role) => sockets[(int)role].Occupant ? sockets[(int)role].Occupant.metal : Metal.None;
        static Dock? At(ElectrochemicalPiece p) => p.Docked ? p.Docked.role : (Dock?)null;
        public void Refresh()
        {
            Metal a=In(Dock.PlateA), b=In(Dock.PlateB), sa=In(Dock.SaltA), sb=In(Dock.SaltB);
            bool first=GalvanicCell.TryRoute(At(plugs[0]),At(plugs[1]),out bool red0,out bool sideB0);
            bool second=GalvanicCell.TryRoute(At(plugs[2]),At(plugs[3]),out bool red1,out bool sideB1);
            bool route=first && second && red0!=red1 && sideB0!=sideB1;
            Reading=GalvanicCell.Evaluate(a,b,sa,sb,sockets[(int)Dock.Bridge].Occupant!=null,route,load.value,red0?sideB0:sideB1,reverse.value);
            bool live=Reading.conducting, distinct=Reading.measurable && a!=b;
            var anode=Reading.anodeAtA?a:b;var cathode=Reading.anodeAtA?b:a;
            reading.text=Reading.Display;
            status.text=Reading.instruction;
            roles.text=distinct?"Ânodo (−)   "+anode+"     Cátodo (+)   "+cathode:"Ânodo / cátodo   —";
            chemistry.text=distinct?"Oxidação   "+anode+" → "+anode+"²⁺ + 2e⁻\nRedução   "+cathode+"²⁺ + 2e⁻ → "+cathode
                +"\n\nGlobal   "+anode+" + "+cathode+"²⁺ → "+anode+"²⁺ + "+cathode
                +"\nE° = "+(Math.Abs(Reading.centivolts)/100f).ToString("0.00",System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))+" V"
                +"\n25 °C · soluções ideais · perdas desprezadas\n\nNO₃⁻ → ânodo     K⁺ → cátodo":"Sem reação líquida entre semicélulas idênticas.";
            consult.interactable=Reading.measurable;
            if(!Reading.measurable && UIVisibility.IsVisible(detailsPanel)) HideDetail();
            loadLabel.text=load.value?"Carga · fechada":"Carga · aberta";
            flowLabel.text=FlowVisible?"Fluxo · visível":"Fluxo · oculto";
            if(live && FlowVisible) status.text="Elétrons no fio: "+anode+" → "+cathode+". K⁺ segue ao cátodo e NO₃⁻ ao ânodo.";
            redLabel.text=reverse.value?"Leitura · invertida":"Leitura · direta";
            bulb.sharedMaterial=live?litBulb:unlitBulb;
            glow.enabled=live;
            SetLiquid(liquidA,sa); SetLiquid(liquidB,sb);
            bool flow=live && FlowVisible;
            for(int i=0;i<2;i++){
                Dock? start=At(plugs[i*2]);
                bool startAtCell=start==Dock.TerminalA || start==Dock.TerminalB;
                bool atB=i==0?sideB0:sideB1;
                bool startsAtAnode=atB!=Reading.anodeAtA;
                wires[i].SetFlow(flow,startAtCell==startsAtAnode?1:-1);
            }
            // Fixed ion paths run from left (A) to right (B).
            ions[0].SetFlow(flow,Reading.anodeAtA?1:-1);
            ions[1].SetFlow(flow,Reading.anodeAtA?-1:1);
        }
        static void SetLiquid(LiquidPresentation liquid,Metal salt)
        {
            liquid.tint=salt==Metal.Cu?new Color(.08f,.48f,.86f):salt==Metal.Fe?new Color(.52f,.76f,.57f):new Color(.84f,.92f,.96f);
            liquid.opacity=salt==Metal.Zn?.16f:.65f;
            liquid.fill=salt==Metal.None?0:.69f;
            liquid.Refresh(0f);
        }
        void ShowDetail()
        {
            if(!Reading.measurable || Modal)return;
            UIVisibility.Set(operatingPanel,false);UIVisibility.Set(detailsPanel,true);
        }
        void HideDetail(){UIVisibility.Set(detailsPanel,false);UIVisibility.Set(operatingPanel,true);}
        void AskReset()
        {
            if(Modal)return;
            // Never freeze a hand holding a piece or a lever.
            foreach(var p in pieces) if(p.isSelected){status.text="Solte a peça para reiniciar.";return;}
            if(load.isSelected||reverse.isSelected){status.text="Solte a alavanca para reiniciar.";return;}
            wasConsulting=UIVisibility.IsVisible(detailsPanel);
            UIVisibility.Set(detailsPanel,false);
            UIVisibility.Set(operatingPanel,false);UIVisibility.Set(resetPanel,true);
            load.enabled=reverse.enabled=flowKey.enabled=false;back.interactable=false;
        }
        void CancelReset(){
            UIVisibility.Set(resetPanel,false);UIVisibility.Set(operatingPanel,!wasConsulting);UIVisibility.Set(detailsPanel,wasConsulting);
            load.enabled=reverse.enabled=flowKey.enabled=true;back.interactable=true;
        }
        public void ResetStation()
        {
            wasConsulting=false;
            CancelReset();
            foreach(var s in sockets)s.Occupant=null;
            foreach(var p in pieces){p.Docked=null;p.Anchor(p.home,false);}
            FlowVisible=false;load.value=reverse.value=false;
            Refresh();
        }
        void Back()
        {
            if(leaving)return;
            leaving=true;SceneManager.LoadSceneAsync("Assets/_Project/Hub/Scenes/Hub.unity");
        }
    }
}
