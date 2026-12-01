using System;
using System.Linq;
using Tecaverso.Labs.Chemistry.Solutions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Tecaverso.Editor
{
    public static class SolutionsPHValidation
    {
        [MenuItem("Tecaverso/Química/Verificar Soluções e pH")]
        public static void Run()
        {
            var a=new SaltSample();var b=new SaltSample();
            Check(a.Water() && a.Dose(Salt.KCl) && a.Dose(Salt.KCl),"Preparo de KCl");
            Equal(a.Dissolved(false),8.5,"Saturação a 20 °C");Equal(a.Dissolved(true),10,"Saturação a 40 °C");
            Check(a.Pour(b,false)==10,"Decantação");Equal(a.Mass+b.Mass,10,"Conservação de massa");
            Equal(a.Volume+b.Volume,25,"Conservação do volume");Equal(a.Mass-a.Dissolved(false),1.5,"Depósito ficou em A");
            Check(!b.Dose(Salt.NaCl) && b.Water(),"Recusa de mistura e diluição");Equal(b.Concentration(false),3400.0/35.0,"Concentração após diluição");
            for(int i=0;i<8;i++) b.Water();
            Check(b.Volume==200 && !b.Water() && a.Pour(b,false)==0,"Limite de volume");
            b.Clear();Check(b.Dose(Salt.NaCl) && b.Water() && a.Pour(b,false)==0,"Sais diferentes");
            var t=new Titration();Equal(t.PH,2,"Ácido inicial",1e-6);Check(t.Curve.Count==0,"Eletrodo fora");
            t.Immerse(true);for(int i=0;i<4;i++)Check(t.Dose(5),"Bureta");
            Equal(t.PH,7,"Ponto de equivalência");Check(t.Curve.Count==5,"Curva medida");
            t.Pause();Check(!t.Dose(1) && t.Added==20,"Pausa");t.Pause();t.Dose(1);
            Check(t.PH>8 && t.PH<12,"Excesso de base");t.Immerse(false);t.Dose(1);Check(t.Curve.Count==6,"Sonda retirada");
            t.Restart(true);Equal(t.PH,12,"Base inicial",1e-6);Check(t.Curve.Count==0,"Reinício");
            var scene=SceneManager.GetSceneByPath(SolutionsPHAuthoring.ScenePath);bool opened=!scene.isLoaded;
            if(opened && Application.isPlaying)throw new Exception("Ative a sala em Play Mode.");
            if(opened)scene=EditorSceneManager.OpenScene(SolutionsPHAuthoring.ScenePath,OpenSceneMode.Additive);
            try{
                var lab=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SolutionsPHLab>(true)).Single();
                var tools=lab.GetComponentsInChildren<SolutionTool>(true);Check(tools.Length==8,"Inventário de ferramentas");
                Check(tools.All(x=>x.tip && x.home && x.colliders.Count>0 && x.lab==lab),"Vínculos das ferramentas XR");
                Check(tools.Select(x=>x.kind).Distinct().Count()==8,"Um exemplar de cada instrumento");
                Check(lab.probe.probeStand.probe==lab.probe && lab.liquids.All(l=>l.surface && l.volumeSamples.Length>100),"Suporte e malhas de líquido");
                Check(lab.mouths.Distinct().Count()==3 && lab.boards.All(g=>g!=null) && !lab.Modal,"Comandos da cena");
                if(Application.isPlaying) VerifyPlay(lab,tools);
            }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
            Debug.Log("Soluções e pH · modelo, limites, leitura e referências XR verificados.");
        }
        static void VerifyPlay(SolutionsPHLab lab,SolutionTool[] tools)
        {
            var water=tools.Single(t=>t.kind==ToolKind.Water);
            var kcl=tools.Single(t=>t.kind==ToolKind.KCl);
            var pipette=tools.Single(t=>t.kind==ToolKind.Pipette);
            Check(!tools.Any(t=>t.isSelected) && lab.vessels.All(v=>v.Volume==0 && v.Mass==0) && lab.titration.Added==0 && !lab.titration.Paused,"Execute o teste de gestos em uma sessão nova.");
            try{
                Place(water,lab.mouths[0]);Activate(water);Place(kcl,lab.mouths[0]);Activate(kcl);
                Check(lab.vessels[0].Volume==25 && lab.vessels[0].Mass==5,"Estado do béquer");
                lab.clearA.onClick.Invoke();Check(lab.Modal && !lab.boards[0].blocksRaycasts,"Confirmação bloqueia o leitor");
                Activate(water);Check(lab.vessels[0].Volume==25,"Modal bloqueia dosagem");
                lab.cancel.onClick.Invoke();Check(!lab.Modal && lab.vessels[0].Mass==5,"Cancelar esvaziamento");
                Place(pipette,lab.mouths[0]);Activate(pipette);Check(lab.titration.Added==0,"Instrumento sobre estação incorreta");
                Place(pipette,lab.mouths[2]);Activate(pipette);Check(lab.titration.Added==1 && lab.titration.Curve.Count==0,"Dose com sonda fora");
                lab.pause.onClick.Invoke();Activate(pipette);Check(lab.titration.Paused && lab.titration.Added==1,"Pausa em operação");
            }finally{
                if(lab.Modal)lab.cancel.onClick.Invoke();
                foreach(var t in new[]{water,kcl,pipette})t.transform.SetPositionAndRotation(t.home.position,t.home.rotation);
                foreach(var b in new[]{lab.clearA,lab.reset}){b.onClick.Invoke();lab.confirm.onClick.Invoke();}
            }
        }
        static void Activate(SolutionTool tool)=>((IXRActivateInteractable)tool).OnActivated(new ActivateEventArgs{interactableObject=tool});
        static void Place(SolutionTool t,Transform mouth)=>t.transform.position+=mouth.position+Vector3.up*.05f-t.tip.position;
        static void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);}
        static void Equal(double actual,double expected,string label,double eps=1e-7)=>Check(Math.Abs(actual-expected)<eps,label);
    }
}
