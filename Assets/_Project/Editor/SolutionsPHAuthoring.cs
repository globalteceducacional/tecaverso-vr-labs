using System;
using System.Linq;
using Tecaverso.Interaction;
using Tecaverso.Labs.Chemistry.Solutions;
using Tecaverso.Liquids;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object = UnityEngine.Object;
using BenchUI = Tecaverso.Editor.BiologyWorldUI;

namespace Tecaverso.Editor
{
    public static class SolutionsPHAuthoring
    {
        public const string ScenePath = "Assets/_Project/Laboratories/Chemistry/SolutionsPH/Scenes/SolutionsPH.unity";
        const string AssetsRoot="Assets/_Project/Laboratories/Chemistry/Reactions/";
        static Material Mat(string n)=> AssetDatabase.LoadAssetAtPath<Material>(AssetsRoot+"Materials/"+n+".mat");
        static Material dark,blue,metal,glass,white,liquid;
        static Mesh jarMesh, liquidMesh;

        [MenuItem("Tecaverso/Química/Criar sala Soluções e pH")]
        public static void Create()
        {
            var scene=BiologyRoomAuthoring.Begin(ScenePath);
            dark=Mat("Grafite");blue=Mat("Azul");metal=Mat("Metal");glass=Mat("Vidraria neutra");white=Mat("Sólido branco");liquid=Mat("Liquid");
            var tank=AssetDatabase.LoadAllAssetsAtPath("Assets/ThirdParty/UnityLiquidSample/TankCylinder.fbx").OfType<Mesh>();
            jarMesh=tank.Single(m=>m.name=="Tank_Cylinder");liquidMesh=tank.Single(m=>m.name=="Tank_CylinderLiquid");
            var root=new GameObject("Soluções e pH");root.SetActive(false);
            var lab=root.AddComponent<SolutionsPHLab>();
            lab.liquids=new LiquidPresentation[3];lab.mouths=new Transform[3];lab.sediment=new Transform[2];lab.graduation=new Transform[2];lab.boards=new CanvasGroup[3];
            Bench(root.transform,-1.50f);Bench(root.transform,1.50f);
            Vessel(lab,0,new Vector3(-1.92f,1.12f,.28f));Vessel(lab,1,new Vector3(-1.12f,1.12f,.28f));Vessel(lab,2,new Vector3(1.50f,1.12f,.28f));
            Tool(lab,ToolKind.Water,"Água · 25 mL",new Vector3(-2.31f,1.03f,-.35f));
            Tool(lab,ToolKind.NaCl,"NaCl · 5 g",new Vector3(-1.55f,.97f,-.39f));
            Tool(lab,ToolKind.KCl,"KCl · 5 g",new Vector3(-.82f,.97f,-.39f));
            Tool(lab,ToolKind.Pipette,"Pipeta · 1 mL",new Vector3(.78f,1.12f,-.33f));
            Tool(lab,ToolKind.Burette,"Bureta · 5 mL",new Vector3(1.99f,1.18f,-.33f));
            lab.probe=Tool(lab,ToolKind.Probe,"Sonda de pH",new Vector3(2.54f,1.103f,-.33f));
            ProbeStand(lab);
            Boards(lab);
            ReaderTypography(lab);
            root.SetActive(true);
            lab.Refresh();Canvas.ForceUpdateCanvases();
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Falha ao salvar Soluções e pH.");
        }
        static Transform Child(Transform parent,string name,Vector3 p)
        {
            var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=p;return t;
        }
        static Transform Shape(Transform parent,string name,PrimitiveType type,Vector3 p,Vector3 size,Material material,bool solid=false)
        {
            var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=p;go.transform.localScale=size;
            go.GetComponent<Renderer>().sharedMaterial=material;if(!solid)Object.DestroyImmediate(go.GetComponent<Collider>());return go.transform;
        }
        static Transform MeshShape(Transform parent,string name,Mesh mesh,Material material,Vector3 size)
        {
            var t=Child(parent,name,Vector3.zero);t.localScale=size;t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;return t;
        }
        static void Bench(Transform root,float x)
        {
            var t=Child(root,"Bancada",new Vector3(x,0,.17f));
            Shape(t,"Tampo",PrimitiveType.Cube,new(0,.86f,0),new(2.72f,.09f,1.58f),dark,true);
            Shape(t,"Perfil",PrimitiveType.Cube,new(0,.81f,0),new(2.67f,.024f,1.56f),blue);
            foreach(float dx in new[]{-.95f,.95f})Shape(t,"Pé de bancada",PrimitiveType.Cube,new(dx,.40f,0),new(.11f,.8f,1.34f),metal,true);
        }
        static SolutionTool Grab(Transform parent,Transform t,ToolKind kind,SolutionsPHLab lab,string caption,Vector3 homePos)
        {
            var rb=t.gameObject.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;
            var grab=t.gameObject.AddComponent<SolutionTool>();grab.lab=lab;grab.kind=kind;grab.throwOnDetach=false;grab.useDynamicAttach=true;grab.movementType=XRBaseInteractable.MovementType.Kinematic;
            grab.home=Child(parent,"Apoio · "+caption,homePos);
            if(kind==ToolKind.A||kind==ToolKind.B) VesselCaption(parent,caption,homePos);
            else BenchUI.Caption(parent,caption,new(homePos.x,.86f,-.641f),new(365,57),23);
            return grab;
        }
        static void VesselCaption(Transform parent,string title,Vector3 pos)
        {
            // The front fascia is already occupied by the dosing tools. These plaques sit above the tabletop.
            var pivot=Child(parent,title+" · placa fixa",new(pos.x,.947f,pos.z-.263f));
            pivot.localRotation=Quaternion.Euler(40,0,0);
            Shape(pivot,"Placa",PrimitiveType.Cube,Vector3.zero,new(.54f,.084f,.014f),dark);
            BenchUI.Caption(pivot,title,new(0,0,-.009f),new(355,50),23);
        }
        static void Vessel(SolutionsPHLab lab,int index,Vector3 position)
        {
            var t=Child(lab.transform,index==2?"Amostra de pH":"Béquer "+(index==0?"A":"B"),position);
            Vector3 scale=Vector3.one*2.2f;
            var shell=MeshShape(t,"Vidraria",jarMesh,glass,scale);
            var fluid=MeshShape(t,"Líquido",liquidMesh,liquid,scale);
            var lp=fluid.gameObject.AddComponent<LiquidPresentation>();lp.surface=fluid.GetComponent<Renderer>();lp.localBounds=liquidMesh.bounds;lp.volumeSamples=CylinderSamples(lp.localBounds);
            lp.tint=new Color(.68f,.86f,.94f);lp.opacity=.62f;lab.liquids[index]=lp;
            float bottom=lp.localBounds.min.y*scale.y,top=lp.localBounds.max.y*scale.y;
            lab.mouths[index]=Child(t,"Boca",new(0,top+.022f,0));
            float radius=lp.localBounds.extents.x*scale.x;
            var graduation=Child(t,"Graduação",Vector3.zero);
            for(int i=1;i<=4;i++) {
                float y=Mathf.Lerp(bottom,top,i/4f);
                Shape(graduation,"Entalhe",PrimitiveType.Cube,new(radius*.38f,y,-radius*.95f),new(.035f,.003f,.003f),white);
            }
            if(index==2){VesselCaption(lab.transform,"Amostra · 60 mL",position);return;}
            lab.graduation[index]=graduation;
            lab.sediment[index]=Shape(t,"Sal não dissolvido",PrimitiveType.Cylinder,new(0,bottom+.012f,0),new(radius*1.45f,.005f,radius*1.45f),white);
            var tool=Grab(lab.transform,t,index==0?ToolKind.A:ToolKind.B,lab,index==0?"Béquer A · 200 mL":"Béquer B · 200 mL",position);
            var col=t.gameObject.AddComponent<CapsuleCollider>();col.radius=radius;col.height=top-bottom;tool.colliders.Add(col);
            tool.tip=Child(t,"Bico de vertimento",new(0,top,-radius));
            tool.doseEffect=Effect(tool.tip,false);
            t.gameObject.AddComponent<XRInteractionMotion>().visualTargets=new[]{shell.GetComponent<Renderer>()};
        }
        static Vector3[] CylinderSamples(Bounds b)
        {
            const int levels=40,rings=4,angles=8;
            var result=new Vector3[levels*rings*angles];int j=0;
            for(int h=0;h<levels;h++)for(int r=0;r<rings;r++)for(int a=0;a<angles;a++){
                float theta=(a+.3f*r)*2*Mathf.PI/angles,radius=Mathf.Sqrt((r+.5f)/rings);
                result[j++]=b.center+Vector3.Scale(b.extents,new(Mathf.Cos(theta)*radius,2*(h+.5f)/levels-1,Mathf.Sin(theta)*radius));
            }
            return result;
        }
        static SolutionTool Tool(SolutionsPHLab lab,ToolKind kind,string name,Vector3 p)
        {
            var t=Child(lab.transform,name,p);var tool=Grab(lab.transform,t,kind,lab,name,p);
            var mesh=Child(t,"Instrumento",Vector3.zero);
            bool spoon=kind==ToolKind.KCl||kind==ToolKind.NaCl;
            if(spoon){
                var bowl=AssetDatabase.LoadAssetAtPath<Mesh>(AssetsRoot+"Meshes/SpoonBowl.asset");
                MeshShape(mesh,"Concha",bowl,metal,Vector3.one).localPosition=Vector3.forward*.15f;
                Shape(mesh,"Cabo",PrimitiveType.Capsule,new(0,0,-.01f),new(.037f,.13f,.025f),kind==ToolKind.NaCl?blue:dark).localRotation=Quaternion.Euler(90,0,0);
                Shape(mesh,"Dose",PrimitiveType.Cylinder,new(0,.005f,.15f),new(.078f,.009f,.078f),white);
                tool.tip=Child(t,"Saída",new(0,.01f,.15f));
            }else if(kind==ToolKind.Water){
                Shape(mesh,"Reservatório",PrimitiveType.Capsule,Vector3.zero,new(.125f,.12f,.125f),white);
                Shape(mesh,"Tampa",PrimitiveType.Cylinder,new(0,.12f,0),new(.072f,.025f,.072f),blue);
                Shape(mesh,"Bico",PrimitiveType.Cylinder,new(0,.159f,.035f),new(.015f,.059f,.015f),metal).localRotation=Quaternion.Euler(53,0,0);
                tool.tip=Child(t,"Saída",new(0,.192f,.082f));
            }else{
                bool burette=kind==ToolKind.Burette,probe=kind==ToolKind.Probe;
                Shape(mesh,probe?"Empunhadura":"Câmara graduada",PrimitiveType.Cylinder,Vector3.zero,new(.052f,burette?.16f:.095f,.052f),probe?blue:white);
                Shape(mesh,probe?"Ponta sensível":"Cânula",PrimitiveType.Cylinder,new(0,burette?-.20f:-.129f,0),new(.018f,.047f,.018f),metal);
                Shape(mesh,burette?"Válvula":"Ponteira",PrimitiveType.Sphere,new(0,burette?.16f:.094f,0),new(.078f,.047f,.062f),blue);
                if(!probe)for(int i=-2;i<=2;i++)Shape(mesh,"Graduação",PrimitiveType.Cube,new(.008f,i*.025f,-.026f),new(.02f,.003f,.002f),dark);
                tool.tip=Child(t,"Saída ou eletrodo",new(0,burette?-.246f:-.174f,0));
            }
            var collider=t.gameObject.AddComponent<BoxCollider>();collider.center=spoon?Vector3.forward*.03f:Vector3.zero;
            collider.size=spoon?new(.14f,.07f,.39f):new(.116f,kind==ToolKind.Burette?.49f:.32f,.116f);
            tool.colliders.Add(collider);t.gameObject.AddComponent<XRInteractionMotion>().visualRoot=mesh;
            if(kind!=ToolKind.Probe)tool.doseEffect=Effect(tool.tip,spoon);
            Shape(lab.transform,"Base do instrumento",PrimitiveType.Cylinder,new(p.x,.917f,p.z),new(.19f,.012f,.19f),blue);
            return tool;
        }
        static ParticleSystem Effect(Transform parent,bool solid)
        {
            var t=Child(parent,solid?"Grãos":"Gotas",Vector3.zero);
            var ps=t.gameObject.AddComponent<ParticleSystem>();var m=ps.main;m.playOnAwake=false;m.loop=false;m.simulationSpace=ParticleSystemSimulationSpace.World;
            m.startLifetime=.22f;m.startSpeed=.07f;m.startSize=solid?.008f:.014f;m.gravityModifier=.9f;m.startColor=solid?Color.white:new Color(.6f,.84f,.96f);m.maxParticles=32;
            var e=ps.emission;e.enabled=false;var s=ps.shape;s.shapeType=ParticleSystemShapeType.Sphere;s.radius=.009f;
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=Mat("Particles");return ps;
        }
        static void ProbeStand(SolutionsPHLab lab)
        {
            var sample=lab.mouths[2].parent;
            Shape(sample,"Haste de suporte",PrimitiveType.Cylinder,new(.18f,.08f,.055f),new(.018f,.24f,.018f),metal);
            Shape(sample,"Braço da haste",PrimitiveType.Cube,new(.105f,.30f,.055f),new(.16f,.018f,.018f),blue);
            var fluid=lab.liquids[2];var bounds=fluid.localBounds;
            Vector3 lowMark=fluid.transform.TransformPoint(bounds.center+Vector3.down*(bounds.extents.y*.72f));
            var anchor=Child(sample,"Sonda imersa",sample.InverseTransformPoint(lowMark)+new Vector3(.033f,0,.055f));
            var sock=anchor.gameObject.AddComponent<SolutionDock>();sock.probe=lab.probe;
            sock.attachTransform=Child(anchor,"Pega",new(0,.174f,0));sock.showInteractableHoverMeshes=false;
            var trigger=anchor.gameObject.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.radius=.13f;
            var body=anchor.gameObject.AddComponent<Rigidbody>();body.useGravity=false;body.isKinematic=true;lab.probe.probeStand=sock;
        }
        static RectTransform Row(Transform parent,float height)
        {
            var row=BenchUI.Rect(parent,"Opções");BenchUI.Height(row,height);
            var layout=row.gameObject.AddComponent<HorizontalLayoutGroup>();layout.spacing=10;layout.childControlWidth=layout.childControlHeight=true;layout.childForceExpandWidth=true;
            return row;
        }
        static RectTransform Board(SolutionsPHLab lab,int index,Vector3 pos,Vector2 size)
        {
            var panel=BenchUI.Panel(lab.transform,index==0?"Preparar soluções":index==1?"Medir pH":"Voltar ao Hub",pos,size,.0015f,Quaternion.identity);
            lab.boards[index]=panel.gameObject.AddComponent<CanvasGroup>();return BenchUI.Body(panel,22);
        }
        static void AxisLabel(RectTransform graph,string text,Vector2 anchor,Vector2 offset)
        {
            var label=BenchUI.Text(graph,text,22,18).rectTransform;
            label.anchorMin=label.anchorMax=anchor;label.anchoredPosition=offset;label.sizeDelta=new(50,23);
        }
        static void Boards(SolutionsPHLab lab)
        {
            BenchUI.Caption(lab.transform,"Soluções e pH",new(0,2.85f,1.27f),new(1400,100),56);
            var a=Board(lab,0,new(-1.5f,1.95f,.95f),new(1530,570));
            BenchUI.Text(a,"Preparar soluções",52,40,true);
            lab.solutionReadout=BenchUI.Text(a,"",140,29);
            lab.solutionStatus=BenchUI.Text(a,"Pegue um dosador, posicione a ponta sobre A ou B e aperte o gatilho.",60,24);
            lab.lens=BenchUI.Text(a,"Vista de partículas",45,24);
            var row=Row(a,62);lab.temperature=BenchUI.Button(row,"20 °C",62);lab.marks=BenchUI.Button(row,"Marcas",62);lab.particleView=BenchUI.Button(row,"Lupa",62);
            row=Row(a,62);lab.guide=BenchUI.Button(row,"Orientação",62);lab.clearA=BenchUI.Button(row,"Esvaziar A",62);lab.clearB=BenchUI.Button(row,"Esvaziar B",62);
            BenchUI.Text(a,"C = massa dissolvida / volume · volume final aproximado pelo da água",42,21);
            var b=Board(lab,1,new(1.5f,1.95f,.95f),new(1530,620));
            BenchUI.Text(b,"Medir pH",46,39,true);
            lab.phReadout=BenchUI.Text(b,"",123,25);lab.phStatus=BenchUI.Text(b,"Mergulhe a ponta da sonda e dose sobre a amostra.",44,22);
            var graph=BenchUI.Rect(b,"Curva de titulação");BenchUI.Height(graph,122);lab.plot=graph.gameObject.AddComponent<TitrationPlot>();lab.plot.raycastTarget=false;lab.plot.color=new Color(.27f,.22f,.62f);
            for(int tick=0;tick<=4;tick++){float u=tick/4f;AxisLabel(graph,(tick*10).ToString(),new(u,0),new(Mathf.Lerp(42,-28,u),10));}
            for(int tick=0;tick<=2;tick++){float v=tick/2f;AxisLabel(graph,(tick*7).ToString(),new(0,v),new(15,Mathf.Lerp(22,-10,v)));}
            BenchUI.Text(b,"pH medido × volume de titulante adicionado (mL)",33,21);
            row=Row(b,57);lab.indicator=BenchUI.Button(row,"Trocar indicador",57);lab.ions=BenchUI.Button(row,"Íons",57);lab.pause=BenchUI.Button(row,"Pausar",57);
            row=Row(b,57);lab.sample=BenchUI.Button(row,"Inverter ácido/base",57);lab.reset=BenchUI.Button(row,"Reiniciar amostra",57);
            var exit=Board(lab,2,new(0,1.21f,-.48f),new(350,105));lab.back=BenchUI.Button(exit,"Voltar ao Hub",60);
            var modal=BenchUI.Panel(lab.transform,"Confirmação",Vector3.zero,new(950,285),.0015f,Quaternion.identity);var body=BenchUI.Body(modal);
            lab.question=BenchUI.Text(body,"Confirmar alteração?",90,32,true);row=Row(body,72);lab.cancel=BenchUI.Button(row,"Cancelar",72);lab.confirm=BenchUI.Button(row,"Confirmar",72);lab.modal=modal.gameObject;lab.modal.SetActive(false);
        }
        static void ReaderTypography(SolutionsPHLab lab)
        {
            void Format(TMP_Text t,float height,float size,bool strong)
            {
                BenchUI.Height(t.rectTransform,height);t.fontSize=size;
                if(strong)t.fontStyle|=FontStyles.Bold;
                t.color=new Color32(16,39,74,255);
            }
            foreach(var board in lab.boards.Take(2)){
                var rect=(RectTransform)board.transform;
                rect.sizeDelta=new(rect.sizeDelta.x,board==lab.boards[0]?640:720);
            }
            Format(lab.solutionReadout,170,31,true);Format(lab.phReadout,154,29,true);
            Format(lab.solutionStatus,62,27,true);Format(lab.phStatus,52,27,true);
            foreach(var t in lab.boards[1].GetComponentsInChildren<TMP_Text>(true)){
                if(t.text=="Medir pH")Format(t,62,40,true);
                if(t.transform.parent==lab.plot.transform){
                    // TMP's line box is taller than the glyphs; ellipsis in a 23 px rectangle hides every number.
                    var rect=t.rectTransform;
                    bool xAxis=rect.anchorMin.y==0 && rect.anchoredPosition.x!=15;
                    Format(t,42,24,true);
                    t.textWrappingMode=TextWrappingModes.NoWrap;t.overflowMode=TextOverflowModes.Overflow;
                    rect.sizeDelta=new(58,42);
                    rect.anchoredPosition=xAxis?new(Mathf.Lerp(42,-28,rect.anchorMin.x),15):new(15,Mathf.Lerp(38,-17,rect.anchorMin.y));
                    EditorUtility.SetDirty(rect);EditorUtility.SetDirty(t);
                }
            }
            BenchUI.Height((RectTransform)lab.plot.transform,163);
            if(!lab.plot.GetComponent<CanvasRenderer>())lab.plot.gameObject.AddComponent<CanvasRenderer>();
            foreach(var tool in lab.GetComponentsInChildren<SolutionTool>(true)){
                if(tool.kind==ToolKind.A||tool.kind==ToolKind.B)continue;
                var label=lab.transform.Cast<Transform>().OfType<RectTransform>().Single(t=>
                    t.name==tool.name && t.GetComponentInChildren<TMP_Text>(true));
                var position=label.anchoredPosition3D;position.x=tool.home.localPosition.x;
                label.anchoredPosition3D=position;EditorUtility.SetDirty(label);
            }
        }
        // Patch the authored room in place, including the station's dock, base and fixed caption.
        public static void RefineExistingRoom()
        {
            var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
            if(!scene.isLoaded||Application.isPlaying)throw new InvalidOperationException("Abra Soluções e pH em Edit Mode.");
            var lab=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SolutionsPHLab>()).Single();
            var tools=lab.GetComponentsInChildren<SolutionTool>();
            void Move(ToolKind kind,Vector3 oldPos,Vector3 next)
            {
                var tool=tools.Single(t=>t.kind==kind);
                if((tool.home.localPosition-oldPos).sqrMagnitude>.0001f)return;
                var plinth=lab.transform.Cast<Transform>().Single(t=>t.name=="Base do instrumento" && Mathf.Abs(t.localPosition.x-oldPos.x)<.001f);
                plinth.localPosition+=Vector3.right*(next.x-oldPos.x);
                tool.home.localPosition=next;tool.transform.position=tool.home.position;
            }
            Move(ToolKind.Burette,new(1.52f,1.18f,-.33f),new(1.99f,1.18f,-.33f));
            Move(ToolKind.Probe,new(2.27f,1.17f,-.33f),new(2.54f,1.103f,-.33f));
            ReaderTypography(lab);Canvas.ForceUpdateCanvases();EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Falha ao salvar o ajuste de Soluções e pH.");
        }
    }
}
