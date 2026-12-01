using System;
using System.Linq;
using Tecaverso.Labs.Chemistry.Electrochemistry;
using Tecaverso.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Object=UnityEngine.Object;

namespace Tecaverso.Editor
{
    public static class ElectrochemistryValidation
    {
        static void Verify(bool rule,string issue)
        {if(!rule)throw new InvalidOperationException(issue);}
        public static string Domain()
        {
            Metal[] m={Metal.Zn,Metal.Fe,Metal.Cu};
            int[,] signed={{0,32,110},{-32,0,78},{-110,-78,0}};
            for(int i=0;i<3;i++)for(int j=0;j<3;j++)
            foreach(bool reverse in new[]{false,true})foreach(bool redB in new[]{false,true})foreach(bool closed in new[]{false,true}){
                var r=GalvanicCell.Evaluate(m[i],m[j],m[i],m[j],true,true,closed,redB,reverse);
                Verify(r.measurable && r.centivolts==signed[i,j]*(redB!=reverse?1:-1), "Polaridade ou potencial incorreto.");
                Verify(r.conducting==(closed&&i!=j), "Corrente com carga aberta ou potenciais iguais.");
                Verify(r.anodeAtA==(i<j),"Sentido da oxidação.");
            }
            foreach(bool bridge in new[]{false,true})foreach(bool cables in new[]{false,true}){
                var r=GalvanicCell.Evaluate(Metal.Zn,Metal.Cu,Metal.Zn,Metal.Cu,bridge,cables,true,true,false);
                Verify(r.measurable==(bridge&&cables),"Circuito incompleto produziu tensão.");
            }
            Verify(!GalvanicCell.Evaluate(Metal.None,Metal.Cu,Metal.Zn,Metal.Cu,true,true,true,true,false).measurable,"Eletrodo ausente.");
            Verify(!GalvanicCell.Evaluate(Metal.Zn,Metal.Cu,Metal.Fe,Metal.Cu,true,true,true,true,false).measurable,"Eletrólito incompatível.");
            Verify(!GalvanicCell.TryRoute(Dock.TerminalA,Dock.TerminalB,out _,out _),"Curto entre semicélulas aceito.");
            Verify(!GalvanicCell.TryRoute(Dock.Black,Dock.Red,out _,out _),"Curto nos bornes aceito.");
            Verify(!GalvanicCell.TryRoute(null,Dock.Red,out _,out _),"Cabo solto aceito.");
            return "72 combinações de metais, cabos, ponteiras e carga; ausências e curtos verificados.";
        }
        static ElectrochemistryLab Active()
        {
            Verify(Application.isPlaying && SceneManager.GetActiveScene().path==ElectrochemistryAuthoring.ScenePath,"Abra Eletroquímica em Play Mode.");
            return Object.FindFirstObjectByType<ElectrochemistryLab>();
        }
        static ElectrochemicalPiece Pick(ElectrochemistryLab lab,PieceKind kind,Metal metal=Metal.None)
            =>lab.pieces.First(p=>p.kind==kind&&p.metal==metal&&!p.Docked);

        // A staged complete cell for framing an Editor capture. Runtime only.
        public static string Demonstrate()
        {
            var lab=Active();lab.ResetStation();
            void Put(ElectrochemicalPiece p,Dock role)=>Verify(lab.DockPiece(p,lab.sockets[(int)role]),"Encaixe da demonstração "+role);
            Put(Pick(lab,PieceKind.Electrode,Metal.Zn),Dock.PlateA);Put(Pick(lab,PieceKind.Cartridge,Metal.Zn),Dock.SaltA);
            Put(Pick(lab,PieceKind.Electrode,Metal.Cu),Dock.PlateB);Put(Pick(lab,PieceKind.Cartridge,Metal.Cu),Dock.SaltB);
            Put(Pick(lab,PieceKind.Bridge),Dock.Bridge);Put(lab.plugs[0],Dock.TerminalA);Put(lab.plugs[1],Dock.Black);
            Put(lab.plugs[2],Dock.TerminalB);Put(lab.plugs[3],Dock.Red);
            lab.load.value=true;lab.ToggleFlow();
            return lab.reading.text+" · "+lab.status.text;
        }
        public static string Run()
        {
            var summary=Domain();var lab=Active();Verify(lab&&lab.pieces.Length==17&&lab.sockets.Length==9,"Inventário de XR.");
            lab.ResetStation();
            var manager=lab.sockets[0].interactionManager;Verify(manager!=null,"Gerenciador XR ausente.");
            var hand=new GameObject("Mão de verificação de pilhas").AddComponent<XRRayInteractor>();hand.interactionManager=manager;
            void Select(XRBaseInteractable target){
                hand.transform.SetPositionAndRotation(target.transform.position,target.transform.rotation);
                manager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)target);
                Verify(target.isSelected,"Seleção XR falhou em "+target.name);
            }
            void Drop(XRBaseInteractable target)=>manager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)target);
            void Place(ElectrochemicalPiece p,Dock role,bool accepts=true){
                var s=lab.sockets[(int)role];Select(p);Drop(p);p.transform.position=s.transform.position;
                p.SendMessage("LateUpdate");Verify(accepts?p.Docked==s:p.Docked==null,"Validação do encaixe "+role);
                if(!accepts)Verify(Vector3.Distance(p.transform.position,p.home.position)<.01f,"Peça inválida não voltou ao estoque.");
            }
            void Click(XRBaseInteractable target){Select(target);Drop(target);}
            try{
                var zn=Pick(lab,PieceKind.Electrode,Metal.Zn);Place(zn,Dock.PlateA);
                Place(Pick(lab,PieceKind.Cartridge,Metal.Cu),Dock.SaltA,false);
                Place(Pick(lab,PieceKind.Cartridge,Metal.Zn),Dock.SaltA);
                Place(Pick(lab,PieceKind.Cartridge,Metal.Cu),Dock.SaltB);
                Place(Pick(lab,PieceKind.Electrode,Metal.Cu),Dock.PlateB);
                Place(lab.plugs[0],Dock.TerminalA);Place(lab.plugs[1],Dock.Black);
                Place(lab.plugs[2],Dock.TerminalB);Place(lab.plugs[3],Dock.Red);
                lab.load.value=true;Verify(!lab.Reading.measurable&&!lab.glow.enabled,"Ponte ausente.");
                var bridge=Pick(lab,PieceKind.Bridge);Place(bridge,Dock.Bridge);
                Verify(lab.reading.text=="+1,10 V"&&lab.glow.enabled,"Zn/Cu sob carga.");
                Click(lab.flowKey);
                Verify(lab.wires.All(w=>w.overlay.enabled)&&lab.ions.All(w=>w.overlay.enabled),"Fluxo científico.");
                lab.reverse.value=true;Verify(lab.reading.text=="−1,10 V"&&lab.Reading.anodeAtA,"Inversão de leitura mudou a química.");
                foreach(var wire in lab.wires)
                    Verify(Vector3.Distance(wire.cable.GetPosition(0),wire.start.position)<.005f &&
                           Vector3.Distance(wire.cable.GetPosition(wire.cable.positionCount-1),wire.end.position)<.005f,
                        "Cabo não acompanha a posição das duas ponteiras.");
                Verify(lab.liquidA.surface.enabled&&lab.liquidB.surface.enabled,"Líquidos ausentes com cartuchos encaixados.");
                lab.load.value=false;Verify(lab.Reading.measurable && !lab.glow.enabled && !lab.wires[0].overlay.enabled,"Circuito aberto.");
                Click(lab.rims[0]);Verify(UIVisibility.IsVisible(lab.detailsPanel) && lab.chemistry.text.Contains("Global"),"Consulta XR.");
                Click(lab.resetKey);Verify(lab.Modal&&!lab.load.enabled,"Confirmação não bloqueou alavanca.");
                lab.cancel.onClick.Invoke();Verify(!lab.Modal&&UIVisibility.IsVisible(lab.detailsPanel)&&lab.Reading.measurable,"Cancelar perdeu a consulta ou a pilha.");
                lab.close.onClick.Invoke();
                Select(zn);Verify(!lab.Reading.measurable,"Retirar uma placa não interrompeu a medida.");
                Drop(zn);zn.transform.position=zn.home.position;zn.SendMessage("LateUpdate");
                Click(lab.resetKey);lab.confirm.onClick.Invoke();
                Verify(lab.pieces.All(p=>!p.Docked)&&!lab.FlowVisible&&!lab.Reading.measurable,"Reinício.");
            } finally {Object.DestroyImmediate(hand.gameObject);lab.ResetStation();}
            return "OK. "+summary+" Montagem/remoção por XR, carga, consulta, fluxo e reinício com cancelamento.";
        }
    }
}
