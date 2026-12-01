using System;
using System.Collections.Generic;
using System.Linq;
using Tecaverso.Interaction;
using Tecaverso.Labs.Chemistry.Electrochemistry;
using Tecaverso.Liquids;
using Tecaverso.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Content.Interaction;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object=UnityEngine.Object;

namespace Tecaverso.Editor
{
    public static class ElectrochemistryAuthoring
    {
        public const string Folder="Assets/_Project/Laboratories/Chemistry/Electrochemistry";
        public const string ScenePath=Folder+"/Scenes/Electrochemistry.unity";
        const string Reactions="Assets/_Project/Laboratories/Chemistry/Reactions/Materials/";
        const string Physics="Assets/_Project/Laboratories/Physics/ResistorCircuits/Materials/";
        const string Sample="Assets/ThirdParty/UnityLiquidSample/TankCylinder.fbx";
        static Material steel, zinc, iron, copper, black, red, graphite, glass, liquid, ink, blue, ivory;
        static readonly Vector3 Unit=Vector3.one;

        [MenuItem("Tecaverso/Química/Criar sala de Eletroquímica")]
        public static void Create()
        {
            PrepareMaterials();
            var vessels=AssetDatabase.LoadAllAssetsAtPath(Sample).OfType<Mesh>().ToArray();
            var glassMesh=vessels.Single(m=>m.name=="Tank_Cylinder");
            var liquidMesh=vessels.Single(m=>m.name=="Tank_CylinderLiquid");
            var scene=BiologyRoomAuthoring.Begin(ScenePath);
            var root=new GameObject("Eletroquímica · montar e medir");
            root.SetActive(false);
            var lab=root.AddComponent<ElectrochemistryLab>();var t=root.transform;
            Caption(t,"ELETROQUÍMICA",new Vector3(0,2.65f,1.55f),42,1800);
            Caption(t,"Monte duas semicélulas e meça a diferença de potencial.",new Vector3(0,2.50f,1.55f),23,1800);
            Bench(t,"Estação",new Vector3(.02f,.84f,.09f),new Vector3(2.32f,.09f,1.15f));
            Bench(t,"Estante em degraus",new Vector3(-1.86f,.76f,.10f),new Vector3(1.35f,.09f,1.14f));
            lab.sockets=new ElectrochemicalSocket[9];lab.rims=new XRSimpleInteractable[2];
            for(int i=0;i<2;i++)
            {
                float x=i==0?-.37f:.37f; int side=i*2;string name=i==0?"A":"B";
                var cup=Child(t,"Semicélula "+name,new Vector3(x,.91f,.12f));
                var visual=MeshPart(cup,"Recipiente de vidro",glassMesh,glass);
                var bounds=glassMesh.bounds;
                var vesselScale=new Vector3(.44f/bounds.size.x,.385f/bounds.size.y,.44f/bounds.size.z);
                var offset=-Vector3.Scale(new Vector3(bounds.center.x,bounds.min.y,bounds.center.z),vesselScale);
                visual.localScale=vesselScale;visual.localPosition=offset;
                var v=MeshPart(cup,"Eletrólito",liquidMesh,liquid);v.localScale=vesselScale;v.localPosition=offset;
                var l=v.gameObject.AddComponent<LiquidPresentation>();l.surface=v.GetComponent<Renderer>();l.localBounds=liquidMesh.bounds;
                // The vessel is fixed upright and cylindrical. Equal height slices represent equal volume.
                l.volumeSamples=Enumerable.Range(0,40).Select(n=>liquidMesh.bounds.center+Vector3.up*((n+.5f)/40f-.5f)*liquidMesh.bounds.size.y).ToArray();
                l.fill=0;l.surface.enabled=false;
                if(i==0)lab.liquidA=l;else lab.liquidB=l;
                var rim=Child(cup,"Borda de consulta",new Vector3(0,.025f,-.20f));
                var tab=Box(rim,"Plaqueta do recipiente",Vector3.zero,new Vector3(.26f,.08f,.027f),blue);
                var target=rim.gameObject.AddComponent<XRSimpleInteractable>();var hit=rim.gameObject.AddComponent<BoxCollider>();hit.size=new Vector3(.27f,.095f,.035f);target.colliders.Clear();target.colliders.Add(hit);
                SetFocus(target,tab);lab.rims[i]=target;
                Caption(rim,"Semicélula "+name,new Vector3(0,0,-.018f),18,175);
                var plate=new Vector3(x,1.185f,.19f);var cart=new Vector3(i==0?-.83f:.83f,1.01f,.15f);
                Socket(t,lab,(Dock)side,plate,"Placa "+name); Socket(t,lab,(Dock)(side+1),cart,"Solução "+name);
                Cylinder(t,"Colar do cartucho "+name,new Vector3(cart.x,.901f,cart.z),new Vector3(.19f,.015f,.19f),blue);
                Caption(t,"Cartucho "+name,new Vector3(cart.x,.866f,-.498f),19,230);
                // A terminal is mounted to each fixed electrode contact behind the liquid.
                var terminal=new Vector3(x,1.35f,.31f);Socket(t,lab,i==0?Dock.TerminalA:Dock.TerminalB,terminal,"Terminal "+name);
                Cylinder(t,"Contato "+name,terminal-Vector3.up*.05f,new Vector3(.085f,.045f,.085f),steel);
            }
            var center=new Vector3(0,1.39f,.08f);
            Socket(t,lab,Dock.Bridge,center,"Berço da ponte");
            foreach(int side in new[]{-1,1})
            {
                Box(t,"Poste do berço",new Vector3(side*.22f,1.142f,.12f),new Vector3(.026f,.46f,.028f),steel);
                Box(t,"Apoio para o tubo",new Vector3(side*.22f,1.372f,.082f),new Vector3(.06f,.021f,.12f),blue);
            }
            var blackPos=new Vector3(-.33f,1.04f,-.34f);var redPos=new Vector3(.33f,1.04f,-.34f);
            foreach(var pair in new[]{(Dock.Black,blackPos,black,"−"),(Dock.Red,redPos,red,"+")}){
                Socket(t,lab,pair.Item1,pair.Item2,"Borne "+pair.Item4);
                Cylinder(t,"Anel do borne "+pair.Item4,pair.Item2-Vector3.up*.05f,new Vector3(.115f,.05f,.115f),pair.Item3);
                Caption(t,pair.Item4,pair.Item2+new Vector3(0,-.085f,-.065f),27,100);
            }
            var stock=new List<ElectrochemicalPiece>();
            for(int row=0;row<4;row++)
            {
                float z=-.30f+row*.245f;float top=.86f+row*.09f;
                Box(t,"Prateleira "+(row+1),new Vector3(-1.86f,top-.03f,z),new Vector3(1.31f,.06f,.22f),graphite);
                for(int column=0;column<3;column++){
                    Metal m=(Metal)(column+1);bool cartridge=row>=2;
                    var home=new Vector3(-2.24f+column*.38f,top+(cartridge?.11f:.163f),z);
                    var piece=Piece(t,lab,cartridge?PieceKind.Cartridge:PieceKind.Electrode,m,home,
                        cartridge?new Vector3(.128f,.22f,.128f):new Vector3(.118f,.326f,.061f));
                    var material=m==Metal.Zn?zinc:m==Metal.Fe?iron:copper;
                    if(cartridge){
                        Cylinder(piece.visual,"Cartucho cerâmico",Vector3.zero,new Vector3(.127f,.09f,.127f),ivory);
                        Cylinder(piece.visual,"Tampa",Vector3.up*.10f,new Vector3(.135f,.012f,.135f),material);
                        Caption(piece.visual,m+"SO₄",new Vector3(0,0,-.067f),17,104).color=BiologyWorldUI.Ink;
                    } else {
                        Box(piece.visual,"Lâmina de "+m,Vector3.down*.028f,new Vector3(.115f,.27f,.028f),material);
                        Box(piece.visual,"Empunhadura isolante",Vector3.up*.109f,new Vector3(.12f,.105f,.055f),graphite);
                        Caption(piece.visual,m.ToString(),new Vector3(0,.11f,-.031f),22,92);
                    }
                    SetFocus(piece,piece.visual);stock.Add(piece);
                }
            }
            Caption(t,"PLACAS E CARTUCHOS",new Vector3(-1.86f,1.62f,.65f),26,820);
            Caption(t,"ZnSO₄    ·    FeSO₄    ·    CuSO₄      |      1 mol/L",new Vector3(-1.86f,1.52f,.65f),18,820);
            var bridge=Piece(t,lab,PieceKind.Bridge,Metal.None,new Vector3(.03f,1.58f,.68f),new Vector3(.72f,.14f,.095f));
            var curve=BridgePath(0);
            Line(bridge.visual,"Ponte de KNO₃",curve,.052f,ivory,false);
            var grip=Box(bridge.visual,"Empunhadura da ponte",Vector3.up*.018f,new Vector3(.18f,.08f,.079f),blue);
            Caption(bridge.visual,"KNO₃",new Vector3(0,.018f,-.043f),19,135);
            SetFocus(bridge,grip);stock.Add(bridge);
            Box(t,"Suporte da ponte",bridge.home.position-Vector3.up*.19f,new Vector3(.85f,.045f,.14f),graphite);
            lab.ions=new ElectrochemicalFlow[2];
            for(int i=0;i<2;i++){
                var f=Child(bridge.visual,i==0?"Migração de K+":"Migração de NO3−",Vector3.zero).gameObject.AddComponent<ElectrochemicalFlow>();
                f.ink=i==0?new Color(.30f,.92f,.88f):new Color(1f,.54f,.18f);
                f.overlay=Line(f.transform,"Traços iônicos",BridgePath(i==0?-.023f:-.038f),i==0?.019f:.012f,ink,false);f.overlay.enabled=false;
                lab.ions[i]=f;
            }
            lab.wires=new ElectrochemicalFlow[2];lab.plugs=new ElectrochemicalPiece[4];
            for(int i=0;i<2;i++){
                float x=i==0?-.83f:.83f;
                for(int j=0;j<2;j++){
                    var p=Piece(t,lab,PieceKind.Plug,Metal.None,new Vector3(x+(j==0?-.105f:.105f),.97f,-.30f),new Vector3(.085f,.15f,.085f));
                    Cylinder(p.visual,"Empunhadura canelada",Vector3.up*.012f,new Vector3(.081f,.052f,.081f),i==0?black:red);
                    Cylinder(p.visual,"Pino metálico",Vector3.down*.061f,new Vector3(.034f,.025f,.034f),steel);
                    SetFocus(p,p.visual);lab.plugs[2*i+j]=p;stock.Add(p);
                }
                var f=Child(t,"Cabo flexível "+(i+1),Vector3.zero).gameObject.AddComponent<ElectrochemicalFlow>();
                f.start=lab.plugs[2*i].transform;f.end=lab.plugs[2*i+1].transform;f.flexible=true;
                var rest=new Vector3[17];
                for(int n=0;n<17;n++){float u=n/16f;rest[n]=Vector3.Lerp(f.start.position,f.end.position,u)-Vector3.up*(.10f*u*(1-u));}
                f.cable=Line(f.transform,"Isolante",rest,.026f,i==0?black:red,true);
                f.overlay=Line(f.transform,"Elétrons no fio",rest,.035f,ink,true);f.overlay.enabled=false;lab.wires[i]=f;
            }
            lab.pieces=stock.ToArray();
            Instruments(t,lab);Panel(t,lab);
            RefinePresentation(lab);
            root.SetActive(true);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Falha ao salvar Eletroquímica.");
            AssetDatabase.SaveAssets();
        }
        // Apply the same targeted ergonomic changes to an already authored bench.
        public static string RefineLoaded()
        {
            if(Application.isPlaying)throw new InvalidOperationException("Ajuste a bancada em Edit Mode.");
            var scene=SceneManager.GetSceneByPath(ScenePath);
            if(!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
            var lab=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<ElectrochemistryLab>(true)).Single();
            RefinePresentation(lab);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("A bancada não foi salva.");
            return "Voltímetro acima da ponte; placas e controles desobstruídos; suporte da ponte sobre a estante.";
        }
        static void RefinePresentation(ElectrochemistryLab lab)
        {
            var t=lab.transform;
            t.Find("Voltímetro").localPosition=new Vector3(0,1.60f,.61f);
            var mast=t.Find("Suporte do medidor");
            mast.localPosition=new Vector3(0,1.18f,.62f);mast.localScale=new Vector3(.085f,.60f,.074f);
            var bridge=lab.pieces.Single(p=>p.kind==PieceKind.Bridge);
            bridge.home.localPosition=new Vector3(-1.02f,1.58f,.64f);
            bridge.transform.position=bridge.home.position;
            t.Find("Suporte da ponte").position=bridge.home.position-Vector3.up*.19f;
            for(int i=0;i<2;i++)
                lab.rims[i].transform.localPosition=new Vector3(i==0?-.15f:.15f,.043f,-.208f);
            // All captions sit in front of the fascia, including when viewed from above while standing.
            var caps=new[]{lab.loadLabel,lab.redLabel,lab.flowLabel};
            float[] xs={-.55f,0,.57f};
            for(int i=0;i<caps.Length;i++)
                caps[i].rectTransform.parent.localPosition=new Vector3(xs[i],.850f,-.515f);
            foreach(var name in new[]{"Cartucho A","Cartucho B","Reiniciar"})
            {
                var caption=t.Find(name);
                if(!caption)continue;
                var position=caption.localPosition;position.y=.850f;position.z=-.515f;caption.localPosition=position;
            }
        }
        static Transform Child(Transform parent,string name,Vector3 pos)
        {var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=pos;return t;}
        static Transform Shape(Transform parent,string name,PrimitiveType type,Vector3 p,Vector3 size,Material mat)
        {
            var go=GameObject.CreatePrimitive(type);go.name=name;var t=go.transform;t.SetParent(parent,false);t.localPosition=p;t.localScale=size;
            Object.DestroyImmediate(go.GetComponent<Collider>());go.GetComponent<Renderer>().sharedMaterial=mat;return t;
        }
        static Transform Box(Transform p,string n,Vector3 v,Vector3 s,Material m)=>Shape(p,n,PrimitiveType.Cube,v,s,m);
        static Transform Cylinder(Transform p,string n,Vector3 v,Vector3 s,Material m)=>Shape(p,n,PrimitiveType.Cylinder,v,s,m);
        static TMP_Text Caption(Transform p,string name,Vector3 pos,float font,float width)
            => BiologyWorldUI.Caption(p,name,pos,new Vector2(width,60),font);
        static void Bench(Transform t,string name,Vector3 p,Vector3 scale)
        {
            Box(t,name,p,scale,graphite);
            Box(t,"Friso azul",p-new Vector3(0,.032f,.005f),scale+new Vector3(.008f,-.055f,.008f),blue);
            foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})
                Box(t,"Pé",new Vector3(p.x+x*(scale.x*.5f-.10f),p.y*.5f,p.z+z*(scale.z*.5f-.10f)),
                    new Vector3(.073f,p.y,.073f),steel);
        }
        static Transform MeshPart(Transform parent,string name,Mesh mesh,Material mat)
        {
            var t=Child(parent,name,Vector3.zero);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;return t;
        }
        static void SetFocus(XRBaseInteractable x,Transform target)
        {
            var motion=x.gameObject.AddComponent<XRInteractionMotion>();
            motion.visualTargets=target.GetComponentsInChildren<MeshRenderer>(true).Where(r=>!r.GetComponent<TMP_Text>()).Cast<Renderer>().ToArray();
        }
        static ElectrochemicalPiece Piece(Transform t,ElectrochemistryLab lab,PieceKind kind,Metal m,Vector3 pos,Vector3 box)
        {
            string name=kind==PieceKind.Electrode?"Placa "+m:kind==PieceKind.Cartridge?"Cartucho "+m+"SO₄":kind==PieceKind.Bridge?"Ponte salina":"Ponteira";
            var home=Child(t,"Suporte · "+name,pos);var item=Child(t,name,pos);
            var body=item.gameObject.AddComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;
            var c=item.gameObject.AddComponent<BoxCollider>();c.size=box;
            var p=item.gameObject.AddComponent<ElectrochemicalPiece>();
            p.kind=kind;p.metal=m;p.lab=lab;p.home=home;p.visual=Child(item,"Modelo",Vector3.zero);
            p.throwOnDetach=false;p.movementType=XRBaseInteractable.MovementType.Kinematic;
            p.colliders.Clear();p.colliders.Add(c);return p;
        }
        static void Socket(Transform t,ElectrochemistryLab lab,Dock role,Vector3 point,string name)
        {
            var go=Child(t,name,point).gameObject;
            var c=go.AddComponent<SphereCollider>();c.isTrigger=true;c.radius=.09f;
            var s=go.AddComponent<ElectrochemicalSocket>();s.lab=lab;s.role=role;s.attachTransform=go.transform;
            s.showInteractableHoverMeshes=false;lab.sockets[(int)role]=s;
        }
        static LineRenderer Line(Transform p,string name,Vector3[] points,float thickness,Material mat,bool world)
        {
            var l=Child(p,name,Vector3.zero).gameObject.AddComponent<LineRenderer>();l.sharedMaterial=mat;
            l.useWorldSpace=world;l.widthMultiplier=thickness;l.numCapVertices=4;l.numCornerVertices=4;
            l.positionCount=points.Length;l.SetPositions(points);return l;
        }
        static Vector3[] BridgePath(float offset)
        {
            return new[]{new Vector3(-.29f,-.245f,offset),new Vector3(-.29f,-.055f,offset),
                new Vector3(-.276f,-.015f,offset),new Vector3(-.245f,.012f,offset),new Vector3(-.20f,.021f,offset),
                new Vector3(.20f,.021f,offset),new Vector3(.245f,.012f,offset),new Vector3(.276f,-.015f,offset),
                new Vector3(.29f,-.055f,offset),new Vector3(.29f,-.245f,offset)};
        }
        static void PrepareMaterials()
        {
            CellsAssets.Ensure(Folder+"/Materials");
            graphite=Existing(Reactions,"Grafite");steel=Existing(Physics,"Brushed metal");blue=Existing(Reactions,"Azul");
            black=Existing(Physics,"Soft rubber");red=Existing(Physics,"Indicator red");glass=Existing(Reactions,"Vidraria neutra");
            liquid=Existing(Reactions,"Liquid");ink=Existing(Physics,"Current blue");ivory=ColorMat("Cerâmica marfim",new Color32(217,224,224,255));
            zinc=ColorMat("Zinco acetinado",new Color32(160,181,192,255),.64f);
            iron=ColorMat("Ferro",new Color32(104,115,126,255),.68f);
            copper=ColorMat("Cobre",new Color32(201,119,76,255),.72f);
        }
        static Material Existing(string folder,string name)
        {
            var m=AssetDatabase.LoadAssetAtPath<Material>(folder+name+".mat");return m?m:throw new InvalidOperationException("Falta material "+folder+name);
        }
        static Material ColorMat(string name,Color color,float metallic=0)
        {
            string path=Folder+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
            m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",.47f);
            AssetDatabase.CreateAsset(m,path);return m;
        }
        static XRLever Lever(Transform parent,string label,Vector3 pos,out TMP_Text caption)
        {
            var t=Child(parent,label,pos);var lever=t.gameObject.AddComponent<XRLever>();
            Unity3DControlVisuals.Lever(lever,.72f);
            SetFocus(lever,lever.handle);
            caption=Caption(parent,label,pos+new Vector3(0,-.05f,-.085f),18,200);
            return lever;
        }
        static void Instruments(Transform t,ElectrochemistryLab lab)
        {
            // Set back from the rim so lever movement, glass and electrode contact points stay visible.
            var display=Child(t,"Voltímetro",new Vector3(0,1.19f,.64f));
            Box(t,"Suporte do medidor",new Vector3(0,1f,.62f),new Vector3(.12f,.24f,.074f),steel);
            Box(display,"Carcaça",Vector3.zero,new Vector3(.40f,.22f,.115f),blue);
            Box(display,"Mostrador",new Vector3(0,0,-.066f),new Vector3(.36f,.17f,.019f),graphite);
            lab.reading=Caption(display,"— V",new Vector3(0,0,-.084f),40,255);
            Caption(display,"VOLTÍMETRO · V",new Vector3(0,.16f,-.061f),18,260);
            lab.load=Lever(t,"Carga · aberta",new Vector3(-.55f,.93f,-.32f),out lab.loadLabel);
            lab.reverse=Lever(t,"Leitura · direta",new Vector3(0,.93f,-.32f),out lab.redLabel);
            lab.flowKey=Key(t,"Exibir fluxo",new Vector3(.57f,.91f,-.35f),blue);
            lab.flowLabel=Caption(t,"Fluxo · oculto",new Vector3(.57f,.866f,-.50f),18,166);
            lab.resetKey=Key(t,"Reiniciar montagem",new Vector3(1.04f,.91f,-.32f),graphite);
            Caption(t,"Reiniciar",new Vector3(1.04f,.866f,-.50f),18,160);
            var lamp=Child(t,"Indicador de carga",new Vector3(.79f,.91f,.54f));
            Cylinder(lamp,"Base do soquete",Vector3.up*.028f,new Vector3(.21f,.028f,.21f),graphite);
            for(int i=0;i<4;i++)Cylinder(lamp,"Rosca",Vector3.up*(.075f+i*.017f),new Vector3(.115f+i*.004f,.009f,.115f+i*.004f),steel);
            Cylinder(lamp,"Colo de vidro",Vector3.up*.153f,new Vector3(.108f,.040f,.108f),ivory);
            lab.unlitBulb=ColorMat("Lâmpada desligada",new Color32(159,172,179,255));
            lab.litBulb=ColorMat("Lâmpada acesa",new Color32(255,227,157,255));
            lab.litBulb.EnableKeyword("_EMISSION");lab.litBulb.SetColor("_EmissionColor",new Color(2.3f,1.55f,.42f));EditorUtility.SetDirty(lab.litBulb);
            lab.bulb=Shape(lamp,"Ampola",PrimitiveType.Sphere,Vector3.up*.234f,new Vector3(.203f,.226f,.203f),lab.unlitBulb).GetComponent<Renderer>();
            lab.glow=Child(lamp,"Luz da lâmpada",Vector3.up*.26f).gameObject.AddComponent<Light>();lab.glow.type=LightType.Point;
            lab.glow.intensity=.85f;lab.glow.range=1.45f;lab.glow.color=new Color(1,.79f,.44f);lab.glow.shadows=LightShadows.None;lab.glow.enabled=false;
        }
        static XRSimpleInteractable Key(Transform parent,string name,Vector3 position,Material cap)
        {
            const string path="Assets/Samples/XR Interaction Toolkit/3.5.1/Starter Assets/DemoAssets/Prefabs/Interactables/Push Button.prefab";
            var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path),parent);
            go.name=name;go.transform.localPosition=position;go.transform.localScale=Unit*.84f;
            var button=go.GetComponent<XRSimpleInteractable>();
            var meshes=go.GetComponentsInChildren<MeshRenderer>();
            foreach(var mesh in meshes){
                mesh.sharedMaterials=mesh.sharedMaterials.Select((_,i)=>mesh.name=="EmergencyStop"&&i==0?cap:steel).ToArray();
                PrefabUtility.RecordPrefabInstancePropertyModifications(mesh);
            }
            SetFocus(button,meshes.Single(r=>r.name=="EmergencyStop").transform);return button;
        }
        static void Panel(Transform t,ElectrochemistryLab lab)
        {
            var pos=new Vector3(1.64f,1.38f,.32f);var size=new Vector2(615,570);var turn=Quaternion.Euler(0,19,0);
            RectTransform Plaque(string name)=>BiologyWorldUI.Panel(t,name,pos,size,.00125f,turn);
            var board=Plaque("Placa de medição");lab.operatingPanel=board.gameObject;var body=BiologyWorldUI.Body(board);
            BiologyWorldUI.Text(body,"PILHA GALVÂNICA",58,30,true);
            lab.status=BiologyWorldUI.Text(body,"Encaixe um eletrodo e seu cartucho de sulfato em cada semicélula.",124,24);
            lab.roles=BiologyWorldUI.Text(body,"Ânodo / cátodo   —",52,25,true);
            lab.consult=BiologyWorldUI.Button(body,"Consultar semirreações",65);lab.consult.interactable=false;
            BiologyWorldUI.Text(body,"25 °C   ·   1 mol/L\nVoltímetro ideal em paralelo",80,21);
            var exit=BiologyWorldUI.Panel(t,"Saída para o Hub",new Vector3(1.66f,.93f,.32f),new Vector2(615,95),.00125f,turn);
            lab.back=BiologyWorldUI.Button(BiologyWorldUI.Body(exit,13),"Voltar ao Hub",65);
            var detail=Plaque("Consulta à pilha");lab.detailsPanel=detail.gameObject;body=BiologyWorldUI.Body(detail);
            BiologyWorldUI.Text(body,"SEMIRREAÇÕES",66,30,true);lab.chemistry=BiologyWorldUI.Text(body,"",305,24);
            lab.close=BiologyWorldUI.Button(body,"Fechar consulta",65);
            var reset=Plaque("Confirmação");lab.resetPanel=reset.gameObject;body=BiologyWorldUI.Body(reset);
            BiologyWorldUI.Text(body,"Reiniciar a montagem?",82,31,true);BiologyWorldUI.Text(body,"As peças voltam aos suportes e a leitura é apagada.",119,24);
            lab.cancel=BiologyWorldUI.Button(body,"Cancelar",65);lab.confirm=BiologyWorldUI.Button(body,"Reiniciar",65);
            UIVisibility.Set(detail.gameObject,false);UIVisibility.Set(reset.gameObject,false);
        }
    }
}
