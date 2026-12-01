using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Content.Interaction;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Tecaverso.Interaction;
using Tecaverso.Labs.Chemistry.MixtureSeparation;
using static Tecaverso.Editor.MixtureSeparationArt;
using Object = UnityEngine.Object;
using BenchUI = Tecaverso.Editor.BiologyWorldUI;

namespace Tecaverso.Editor
{
    public static class MixtureSeparationAuthoring
    {
        public const string ScenePath = Folder + "/Scenes/MixtureSeparation.unity";
        static Vector3 P(float x,float y,float z) => new Vector3(x,y,z);
        static TMP_Text Caption(Transform p,string message,Vector3 position,int size=24,float width=420) =>
            BenchUI.Caption(p,message,position,new Vector2(width,100),size);
        static Transform Block(Transform p,string name,Vector3 at,Vector3 size,Material material,bool solid=false) =>
            Shape(p,name,PrimitiveType.Cube,at,size,material,solid);

        [MenuItem("Tecaverso/Química/Criar sala de separação de misturas")]
        public static void Create()
        {
            if (File.Exists(ScenePath)) return;
            Init();
            var scene = BiologyRoomAuthoring.Begin(ScenePath);
            var root = At(null,"Separação de misturas", Vector3.zero);
            var lab = root.gameObject.AddComponent<MixtureSeparationLab>();
            Bench(root);
            Samples(lab);
            WorkingStation(lab);
            Tools(lab);
            MakeUI(lab);
            MixtureSeparationSightLines.Arrange(lab);
            foreach (var b in root.GetComponentsInChildren<Selectable>(true)) InteractionMotionBootstrap.Ensure(b);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Falha ao salvar a sala de separação.");
            AssetDatabase.SaveAssets();
        }

        static void Bench(Transform root)
        {
            Block(root,"Tampo de operação",P(-.43f,.90f,.08f),P(3.05f,.10f,1.28f),Pale,true);
            foreach(float x in new[]{-1.82f,.96f})
                Block(root,"Suporte da bancada",P(x,.425f,.12f),P(.10f,.85f,1.02f),Graphite,true);
            Block(root,"Borda da bancada",P(-.43f,.854f,-.512f),P(3.05f,.035f,.032f),Blue);
            Caption(root,"SEPARAÇÃO DE MISTURAS",P(-.2f,2.25f,.90f),60,1350);
            Caption(root,"Aponte para uma amostra. Pegue o instrumento e solte-o no suporte central.",P(-.2f,2.11f,.90f),29,1800);
        }

        static void Samples(MixtureSeparationLab lab)
        {
            var rack=At(lab.transform,"Amostras",P(-1.55f,.95f,.01f));
            lab.samples = new XRSimpleInteractable[4];
            for (int i=0;i<4;i++)
            {
                float x=(i%2-.5f)*.40f, z=(i/2)*.48f-.19f, y=(i/2)*.16f;
                var place=At(rack,"Suporte · "+MixtureSeparationLab.SampleNames[i],P(x,y,z));
                Block(place,"Base",P(0,-.012f,0),P(.35f,.024f,.29f),Graphite);
                if (y>0) Block(place,"Degrau",P(0,-.086f,0),P(.34f,.15f,.28f),Pale);
                var flask=At(place,MixtureSeparationLab.SampleNames[i],Vector3.zero);
                var glass=Turn(flask,"Frasco de amostra","Frasco de amostra",Glass,Vector3.zero,new Vector2(.002f,0),new Vector2(.074f,0),new Vector2(.083f,.023f),new Vector2(.083f,.135f),new Vector2(.043f,.17f),new Vector2(.038f,.22f),new Vector2(.032f,.22f),new Vector2(.032f,.173f),new Vector2(.075f,.134f),new Vector2(.075f,.025f),new Vector2(.001f,.013f));
                var cap=Shape(flask,"Tampa",PrimitiveType.Cylinder,P(0,.222f,0),P(.083f,.012f,.083f),Blue);
                Shape(flask,"Amostra",PrimitiveType.Cylinder,P(0,.061f,0),P(.145f,.045f,.145f),i==3?Ink:Water);
                if (i==0||i==2) Shape(flask,"Depósito de areia",PrimitiveType.Sphere,P(0,.024f,-.009f),P(.13f,.038f,.13f),Sand);
                var col=flask.gameObject.AddComponent<CapsuleCollider>();col.radius=.083f;col.height=.24f;col.center=P(0,.12f,0);
                var item=flask.gameObject.AddComponent<XRSimpleInteractable>();item.colliders.Add(col);
                flask.gameObject.AddComponent<XRInteractionMotion>().visualTargets = new[]{glass.GetComponent<Renderer>(),cap.GetComponent<Renderer>()};
                lab.samples[i]=item;
                Caption(place,MixtureSeparationLab.SampleNames[i],P(0,.035f,-.163f),23,255);
            }
        }

        static void WorkingStation(MixtureSeparationLab lab)
        {
            var p=lab.transform;
            const float center=-.14f,z=.31f;
            var source=Vessel(p,"Reservatório de entrada",P(-.73f,1.40f,z));
            lab.feed=Liquid(source,.78f);
            Tube(p,"Suporte do reservatório",P(-.81f,.95f,z+.10f),P(-.81f,1.4f,z+.10f),.017f,Metal);
            var plate=Shape(p,"Placa de aquecimento",PrimitiveType.Cylinder,P(-.73f,1.389f,z),P(.32f,.014f,.32f),Graphite);
            lab.heating=plate.GetComponent<Renderer>();lab.cold=Graphite;lab.hot=Hot;
            var supply=At(p,"Alimentação por gravidade",Vector3.zero);lab.supply=supply.gameObject;
            Tube(supply,"Linha de alimentação",P(-.63f,1.53f,z),P(center-.055f,1.53f,z),.011f,Glass);
            Tube(supply,"Saída da alimentação",P(center-.055f,1.53f,z),P(center,1.515f,z),.011f,Metal);
            var head=At(p,"Cabeça de destilação",Vector3.zero);lab.distillationHead=head.gameObject;
            Shape(head,"Vedação",PrimitiveType.Cylinder,P(-.73f,1.672f,z),P(.245f,.015f,.245f),Graphite);
            Tube(head,"Pescoço de vidro",P(-.73f,1.677f,z),P(-.73f,1.75f,z),.025f,Glass);
            Tube(head,"Saída de vapor",P(-.73f,1.75f,z),P(center-.197f,1.512f,z),.014f,Glass);
            head.gameObject.SetActive(false);
            Caption(p,"Entrada",P(-.73f,1.30f,z-.13f));
            var vessel=Vessel(p,"Coletor graduado",P(center,.952f,z));
            lab.outlet=Liquid(vessel,0);
            Caption(p,"Coletor",P(center,.99f,z-.158f),21,200);
            foreach(var vol in new[]{.06f,.12f,.18f,.24f})
                Block(vessel,"Graduação",P(.042f,vol,-.110f),P(.043f,.003f,.007f),Paper);
            var socketRoot=At(p,"Suporte de montagem",P(center,1.22f,z));
            lab.socket=socketRoot.gameObject.AddComponent<SeparationSocket>();lab.socket.lab=lab;lab.socket.showInteractableHoverMeshes=false;
            lab.socket.attachTransform=At(socketRoot,"Encaixe",Vector3.zero);
            var trigger=socketRoot.gameObject.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.radius=.24f;
            var rb=socketRoot.gameObject.AddComponent<Rigidbody>();rb.useGravity=false;rb.isKinematic=true;
            Tube(p,"Haste do suporte",P(center+.19f,.95f,z+.042f),P(center+.19f,1.33f,z+.042f),.012f,Metal);
            Tube(p,"Garra do suporte",P(center+.19f,1.27f,z+.042f),P(center,1.27f,z+.04f),.012f,Blue);
            Caption(p,"Encaixe",P(center,1.76f,z+.03f),25);
            lab.drop=Shape(p,"Gota no coletor",PrimitiveType.Sphere,P(center,1.20f,z),P(.017f,.031f,.017f),Water);
            lab.drop.gameObject.SetActive(false);
            var grains=At(source,"Grãos em suspensão",Vector3.zero);lab.waterGrains=grains.gameObject;
            lab.suspended=new Transform[14];
            for(int i=0;i<lab.suspended.Length;i++) lab.suspended[i]=Shape(grains,"Grão",PrimitiveType.Sphere,P(Mathf.Cos(i)*.07f,.05f+i%5*.025f,Mathf.Sin(i)*.07f),P(.016f,.012f,.014f),Sand);
            lab.pile=Shape(source,"Sedimento",PrimitiveType.Sphere,P(0,.027f,0),Vector3.one*.03f,Sand);
            Block(p,"Bandeja de resíduo",P(.29f,.966f,z),P(.26f,.03f,.21f),Paper);
            lab.retained=Shape(p,"Areia retida",PrimitiveType.Sphere,P(.29f,.993f,z),Vector3.one*.03f,Sand);
            lab.pile.gameObject.SetActive(false);lab.retained.gameObject.SetActive(false);
            Caption(p,"Resíduo",P(.29f,1.069f,z-.12f),21,165);
            var control=At(p,"Alavanca",P(.69f,.955f,-.14f));lab.lever=control.gameObject.AddComponent<XRLever>();Unity3DControlVisuals.Lever(lab.lever,1.24f);
            control.gameObject.AddComponent<XRInteractionMotion>().visualTargets=lab.lever.handle.GetComponentsInChildren<Renderer>();
            lab.leverCaption=Caption(p,"Transferência",P(.69f,1.02f,-.42f),23,255);
        }

        static void Tools(MixtureSeparationLab lab)
        {
            lab.tools=new SeparationTool[4];
            for (int i=0;i<4;i++)
            {
                var kind=(Instrument)(i+1);
                var home=At(lab.transform,"Berço · "+kind,P(-1+i*.42f,.974f,-.328f));
                Shape(home,"Anel de apoio",PrimitiveType.Cylinder,P(0,-.012f,0),P(.263f,.012f,.25f),Graphite);
                var root=At(lab.transform,MixtureSeparationLab.ToolNames[i+1],home.position);
                InstrumentArt(root,i);
                var collider=root.gameObject.AddComponent<BoxCollider>();collider.center=P(0,.155f,0);collider.size=i==2?P(.40f,.32f,.13f):P(i==3?.18f:.24f,i==3?.43f:.31f,.18f);
                var rb=root.gameObject.AddComponent<Rigidbody>();rb.useGravity=false;rb.isKinematic=true;
                var grab=root.gameObject.AddComponent<SeparationTool>();grab.home=home;grab.lab=lab;grab.kind=kind;
                grab.movementType=XRBaseInteractable.MovementType.Kinematic;grab.throwOnDetach=false;grab.useDynamicAttach=true;grab.colliders.Add(collider);
                root.gameObject.AddComponent<XRInteractionMotion>().visualTargets=root.GetComponentsInChildren<Renderer>(true);
                lab.tools[i]=grab;
                Caption(home,MixtureSeparationLab.ToolNames[i+1],P(0,.028f,-.175f),23,235);
                if(i==0)
                {
                    lab.filterCake=Shape(root,"Areia no papel",PrimitiveType.Sphere,P(0,.238f,0),Vector3.one*.03f,Sand);
                    lab.filterCake.gameObject.SetActive(false);
                }
                if(i==2)
                {
                    lab.condensate=Shape(root,"Condensado na parede interna",PrimitiveType.Sphere,P(.09f,.13f,-.014f),P(.019f,.012f,.024f),Water);
                    lab.condensate.gameObject.SetActive(false);
                }
                if(i!=3)continue;
                var chamber=Turn(root,"Cuba de desenvolvimento","Cuba de solvente",Glass,Vector3.zero,new Vector2(.001f,0),new Vector2(.083f,0),new Vector2(.089f,.078f),new Vector2(.085f,.083f),new Vector2(.077f,.080f),new Vector2(.075f,.009f),new Vector2(.001f,.009f));
                lab.solventBath=Shape(chamber,"Banho de solvente",PrimitiveType.Cylinder,P(0,.031f,0),P(.149f,.02f,.149f),Water).gameObject;
                lab.solventBath.SetActive(false);
                var marks=At(root,"Migração de pigmentos",Vector3.zero);lab.chromatogram=marks.gameObject;
                lab.front=Block(marks,"Frente de solvente",P(0,.09f,-.007f),P(.105f,.003f,.003f),Water);
                lab.blueBand=Shape(marks,"Banda azul",PrimitiveType.Sphere,P(0,.09f,-.011f),P(.055f,.013f,.007f),Ink);
                lab.yellowBand=Shape(marks,"Banda amarela",PrimitiveType.Sphere,P(0,.09f,-.015f),P(.043f,.013f,.007f),Yellow);
                marks.gameObject.SetActive(false);
            }
        }

        static RectTransform Row(Transform p, string name, float height)
        {
            var row=BenchUI.Rect(p,name);BenchUI.Height(row,height);
            var l=row.gameObject.AddComponent<HorizontalLayoutGroup>();
            l.spacing=8;l.childControlWidth=l.childControlHeight=l.childForceExpandWidth=l.childForceExpandHeight=true;return row;
        }
        static void MakeUI(MixtureSeparationLab lab)
        {
            var p=lab.transform;
            var panel=BenchUI.Panel(p,"Ficha do ensaio",P(1.62f,1.38f,.28f),new Vector2(700,550),.00165f,Quaternion.Euler(6,16,0));
            // The right-side panel faces the entry and leaves the glassware unobstructed.
            var body=BenchUI.Body(panel,18);lab.operating=body.gameObject;
            lab.title=BenchUI.Text(body,"Água + areia   /   Encaixe livre",42,29,true);
            lab.state=BenchUI.Text(body,"Pegue um instrumento e solte-o no suporte.",49,23);
            lab.balances=BenchUI.Text(body,"Entrada   100 g água\nColetor   0 g água\nAreia   0 g retida  ·  10 g na mistura",90,22);
            lab.comparison=BenchUI.Text(body,"Quantidades à velocidade didática",35,19,true);
            var row=Row(body,"Previsão",55);lab.hypotheses=new[]{BenchUI.Button(row,"Areia no papel",55),BenchUI.Button(row,"Areia no filtrado",55)};
            var inkRow=Row(body,"Preparação da tira",50);lab.spot=BenchUI.Button(inkRow,"Aplicar gota",50);lab.solvent=BenchUI.Button(inkRow,"Solvente A · trocar",50);
            lab.inspect=BenchUI.Button(body,"Exibir partículas",48);
            var nav=Row(body,"Navegação",50);lab.restart=BenchUI.Button(nav,"Reiniciar mistura",50);lab.hub=BenchUI.Button(nav,"Voltar ao Hub",50);
            lab.spot.gameObject.SetActive(false);lab.solvent.gameObject.SetActive(false);
            foreach(var button in lab.hypotheses)button.gameObject.SetActive(false);
            var modal=BenchUI.Body(panel,35);lab.confirmation=modal.gameObject;
            lab.question=BenchUI.Text(modal,"Reiniciar esta mistura?",72,29,true);
            BenchUI.Text(modal,"A montagem e as quantidades serão restauradas.",85,24);
            var confirmRow=Row(modal,"Decisão",60);lab.cancel=BenchUI.Button(confirmRow,"Cancelar",60);lab.confirm=BenchUI.Button(confirmRow,"Confirmar",60);modal.gameObject.SetActive(false);

            var view=At(p,"Corte de partículas",P(.30f,1.55f,.57f));lab.particleView=view.gameObject;
            Block(view,"Fundo da lente",P(0,0,.035f),P(.59f,.35f,.026f),Graphite);
            lab.legend=Caption(view,"Corte de partículas",P(0,-.118f,0),16,390);
            lab.grainDiagrams=new GameObject[4];
            for(int i=0;i<4;i++)
            {
                var diagram=At(view,"Corte de "+MixtureSeparationLab.ToolNames[i+1],Vector3.zero);lab.grainDiagrams[i]=diagram.gameObject;
                if(i==0||i==2)Block(diagram,"Separador",P(0,.035f,0),P(.009f,.18f,.008f),Paper);
                for(int k=0;k<12;k++)
                {
                    float x=(k%6-2.5f)*.079f,y=.013f+(k/6)*.072f;
                    bool large=i==0?k%6<3:i==1?k/6==0:i==2?k%6<3:k/6==0;
                    if(i==1&&large)y-=.042f;
                    var mat=i==3?(large?Yellow:Ink):large?(i==2?Ink:Sand):Water;
                    Shape(diagram,"Partícula didática",PrimitiveType.Sphere,P(x,y,-.009f),Vector3.one*(large?.036f:.021f),mat);
                }
            }
            view.gameObject.SetActive(false);
        }
    }
}
