using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Tecaverso.Liquids;

namespace Tecaverso.Editor
{
    internal static class MixtureSeparationArt
    {
        internal const string Folder = "Assets/_Project/Laboratories/Chemistry/MixtureSeparation";
        const string Shared = "Assets/_Project/Laboratories/Chemistry/Reactions/Materials/";
        internal static Material Glass, Metal, Blue, Graphite, Paper, Sand, Water, Ink, Yellow, Hot, Pale;
        internal static void Init()
        {
            CellsAssets.Ensure(Folder + "/Art");
            Glass = Existing("Vidraria neutra"); Metal = Existing("Metal"); Blue = Existing("Azul");
            Graphite = Existing("Grafite"); Paper = Mat("Papel de filtro",new Color32(232,224,200,255));
            Sand = Mat("Areia",new Color32(204,157,94,255)); Water = Mat("Azul de leitura",new Color32(118,201,220,255));
            Ink = Mat("Pigmento azul",new Color32(47,98,177,255)); Yellow = Mat("Pigmento amarelo",new Color32(255,182,49,255));
            Hot = Mat("Indicador de aquecimento",new Color32(249,112,62,255)); Pale = Mat("Tampo mineral",new Color32(154,173,192,255));
        }
        static Material Existing(string key) => AssetDatabase.LoadAssetAtPath<Material>(Shared + key + ".mat");
        static Material Mat(string title,Color color)
        {
            string path = Folder + "/Art/" + title + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat) return mat;
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = title, color = color };
            AssetDatabase.CreateAsset(mat,path);
            return mat;
        }
        internal static Transform At(Transform parent,string name,Vector3 position)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent,false); t.localPosition = position;
            return t;
        }
        internal static Transform Shape(Transform parent,string name,PrimitiveType type,Vector3 position,Vector3 size,Material mat,bool collision=false)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name; obj.transform.SetParent(parent,false); obj.transform.localPosition = position; obj.transform.localScale = size;
            obj.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collision) Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj.transform;
        }
        internal static Transform Tube(Transform p,string name,Vector3 a,Vector3 b,float radius,Material mat)
        {
            var t = Shape(p,name,PrimitiveType.Cylinder,(a+b)/2,new Vector3(radius*2,(a-b).magnitude/2,radius*2),mat);
            t.localRotation = Quaternion.FromToRotation(Vector3.up,b-a); return t;
        }
        // Ordered outside profile goes from bottom to lip, then down the interior.
        internal static Transform Turn(Transform p,string title,string key,Material mat,Vector3 position,params Vector2[] profile)
        {
            string path = Folder + "/Art/" + key + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh)
            {
                var vertices = new List<Vector3>(); var tri = new List<int>();
                const int segments=48;
                foreach (var point in profile)
                    for (int i=0;i<segments;i++)
                    {
                        float a=i*Mathf.PI*2/segments;
                        vertices.Add(new Vector3(Mathf.Cos(a)*point.x,point.y,Mathf.Sin(a)*point.x));
                    }
                for (int j=0;j<profile.Length-1;j++)
                    for (int i=0;i<segments;i++)
                    {
                        int a=j*segments+i,b=j*segments+(i+1)%segments,c=a+segments,d=b+segments;
                        tri.AddRange(new[]{a,c,b,b,c,d});
                    }
                mesh = new Mesh { name=key };
                mesh.SetVertices(vertices);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);
            }
            var t = At(p,title,position);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat; return t;
        }
        internal static Transform Vessel(Transform p,string name,Vector3 at)
        {
            return Turn(p,name,"Béquer graduado",Glass,at,new Vector2(.001f,0),new Vector2(.108f,0),new Vector2(.119f,.018f),new Vector2(.124f,.26f),new Vector2(.132f,.266f),new Vector2(.132f,.272f),new Vector2(.119f,.27f),new Vector2(.113f,.023f),new Vector2(.001f,.023f));
        }
        internal static LiquidPresentation Liquid(Transform vessel,float fill)
        {
            var t = Shape(vessel,"Líquido",PrimitiveType.Cylinder,new Vector3(0,.139f,0),new Vector3(.22f,.118f,.22f),Existing("Liquid"));
            var liquid = t.gameObject.AddComponent<LiquidPresentation>();
            liquid.surface = t.GetComponent<Renderer>(); liquid.localBounds=t.GetComponent<MeshFilter>().sharedMesh.bounds;
            var points = new Vector3[65];
            for (int i=0;i<points.Length;i++) points[i]=new Vector3(.26f*Mathf.Cos(i*2.4f),-1+i/32f,.26f*Mathf.Sin(i*2.4f));
            liquid.volumeSamples=points;liquid.fill=fill;liquid.tint=new Color(.66f,.85f,.92f);
            return liquid;
        }
        internal static Renderer InstrumentArt(Transform root,int index)
        {
            if (index == 0)
            {
                var body = Turn(root,"Funil com tubo","Funil",Glass,Vector3.zero,new Vector2(.018f,0),new Vector2(.02f,.11f),new Vector2(.15f,.257f),new Vector2(.153f,.27f),new Vector2(.145f,.269f),new Vector2(.014f,.113f),new Vector2(.012f,0));
                Turn(root,"Cone de papel","Cone de papel",Paper,Vector3.zero,new Vector2(.009f,.126f),new Vector2(.135f,.267f),new Vector2(.14f,.282f),new Vector2(.135f,.28f),new Vector2(.004f,.126f));
                return body.GetComponent<Renderer>();
            }
            if (index == 1)
            {
                var body=Turn(root,"Câmara de sedimentação","Câmara",Glass,Vector3.zero,new Vector2(.024f,0),new Vector2(.026f,.05f),new Vector2(.092f,.095f),new Vector2(.108f,.22f),new Vector2(.086f,.29f),new Vector2(.091f,.298f),new Vector2(.079f,.293f),new Vector2(.098f,.218f),new Vector2(.083f,.101f),new Vector2(.019f,.054f));
                Tube(root,"Torneira",new Vector3(-.055f,.055f,0),new Vector3(.055f,.055f,0),.013f,Blue);
                return body.GetComponent<Renderer>();
            }
            if (index == 2)
            {
                var a=new Vector3(-.15f,.27f,0); var b=new Vector3(.096f,.13f,0);
                var jacket=Tube(root,"Camisa do condensador",a,b,.043f,Glass);
                Tube(root,"Tubo de vapor e destilado",a+new Vector3(-.045f,.025f,0),b+new Vector3(.025f,-.015f,0),.011f,Metal);
                Tube(root,"Saída do destilado",b+new Vector3(.025f,-.015f,0),new Vector3(0,.025f,0),.011f,Metal);
                foreach(var e in new[]{a,b}) Tube(root,"Conexão da camisa",e,e+new Vector3(0,.057f,.006f),.014f,Blue);
                return jacket.GetComponent<Renderer>();
            }
            var sheet=Shape(root,"Papel cromatográfico",PrimitiveType.Cube,new Vector3(0,.206f,0),new Vector3(.113f,.354f,.009f),Paper);
            Tube(root,"Haste de sustentação",new Vector3(.087f,0,.023f),new Vector3(.087f,.40f,.023f),.012f,Metal);
            Shape(root,"Pinça",PrimitiveType.Cube,new Vector3(.035f,.385f,0),new Vector3(.121f,.027f,.033f),Blue);
            Shape(root,"Origem",PrimitiveType.Cube,new Vector3(0,.09f,-.006f),new Vector3(.108f,.0024f,.003f),Graphite);
            return sheet.GetComponent<Renderer>();
        }
    }
}