using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Tecaverso.Labs.Chemistry.MixtureSeparation;
using static Tecaverso.Editor.MixtureSeparationArt;

namespace Tecaverso.Editor
{
    public static class MixtureSeparationSightLines
    {
        public static string Apply()
        {
            if (Application.isPlaying) throw new System.InvalidOperationException("Aplicar em Edit Mode.");
            string path=MixtureSeparationAuthoring.ScenePath;
            Scene scene=SceneManager.GetSceneByPath(path);
            bool opened=!scene.isLoaded;
            if (opened) scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try
            {
                var lab=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<MixtureSeparationLab>(true)).Single();
                Init();
                Arrange(lab);
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new System.IO.IOException(path);
                AssetDatabase.SaveAssets();
            }
            finally { if (opened) EditorSceneManager.CloseScene(scene,true); }
            return "Coletor livre, alavanca junto à garra, berços e rótulos reposicionados, ficha compacta.";
        }

        internal static void Arrange(MixtureSeparationLab lab)
        {
            // Leave the approach to the socket open down the centre of the bench.
            float[] rackX={-1.02f,-.66f,.51f,.90f};
            for(int i=0;i<lab.tools.Length;i++)
            {
                var tool=lab.tools[i];
                var home=tool.home;
                home.localPosition=new Vector3(rackX[i],.974f,-.328f);
                tool.transform.SetPositionAndRotation(home.position,home.rotation);
                RailLabel(home.GetComponentInChildren<Canvas>(true),.33f);
            }
            lab.lever.transform.localPosition=new Vector3(.20f,.955f,-.31f);
            var leverCaption=(RectTransform)lab.leverCaption.transform.parent;
            leverCaption.anchoredPosition3D=new Vector3(.20f,1.012f,-.506f);
            RailLabel(lab.leverCaption.GetComponentInParent<Canvas>(),.277f);
            for(int i=0;i<lab.samples.Length;i++)
            {
                var stand=lab.samples[i].transform.parent;
                if (i>=2)
                {
                    var position=stand.localPosition;
                    position.y=.30f;
                    stand.localPosition=position;
                    var riser=stand.Find("Degrau");
                    riser.localPosition=new Vector3(0,-.155f,0);
                    riser.localScale=new Vector3(.34f,.29f,.28f);
                }
                var caption=stand.GetComponentInChildren<Canvas>(true);
                RailLabel(caption,.345f);
            }
            var root=lab.transform;
            var clampLabel=(RectTransform)root.Find("Encaixe");
            clampLabel.anchoredPosition3D=new Vector3(.054f,1.342f,.26f);
            RailLabel(clampLabel.GetComponent<Canvas>(),.16f);
            if (!root.Find("Colar de engate"))
                Turn(root,"Colar de engate","Colar de engate",Blue,new Vector3(-.14f,1.285f,.31f),
                    new Vector2(.043f,0),new Vector2(.067f,0),new Vector2(.068f,.012f),new Vector2(.044f,.014f),new Vector2(.043f,0));
            // The residue tray sits to the left of the jar, away from the four parked modules.
            var tray=root.Find("Bandeja de resíduo");tray.localPosition=new Vector3(-.42f,.966f,.37f);
            lab.retained.localPosition=new Vector3(-.42f,.993f,.37f);
            var residue=(RectTransform)root.Find("Resíduo");residue.anchoredPosition3D=new Vector3(-.42f,.997f,.249f);
            RailLabel(residue.GetComponent<Canvas>(),.19f);
            RailLabel(root.Find("Coletor").GetComponent<Canvas>(),.196f);

            var panel=(RectTransform)lab.operating.transform.parent;
            panel.anchoredPosition3D=new Vector3(1.98f,1.38f,.28f);
            panel.localScale=Vector3.one*.00175f;
            panel.sizeDelta=new Vector2(panel.sizeDelta.x,455);
            lab.title.fontSize=30;lab.state.fontSize=26;lab.balances.fontSize=25;lab.comparison.fontSize=22;
            BiologyWorldUI.Height(lab.state.rectTransform,68);
            BiologyWorldUI.Height(lab.balances.rectTransform,124);
            lab.balances.overflowMode=TextOverflowModes.Overflow;
            foreach(var row in panel.GetComponentsInChildren<HorizontalLayoutGroup>(true))
            {
                var item=row.GetComponent<LayoutElement>();
                item.layoutPriority=2;
                item.flexibleHeight=0;
            }
            lab.spot.transform.parent.gameObject.SetActive(false);
            lab.hypotheses[0].transform.parent.gameObject.SetActive(false);
        }

        public static string CheckLabels()
        {
            var lab=Object.FindFirstObjectByType<MixtureSeparationLab>();
            if (!lab) throw new System.InvalidOperationException("Abra MixtureSeparation.");
            var root=lab.transform;
            Canvas.ForceUpdateCanvases();
            bool Near(Transform text,Transform target,Vector3 offset) =>
                Vector3.Distance(text.position,target.position+offset)<.025f;
            if (!Near(lab.leverCaption.transform.parent,lab.lever.transform,new Vector3(0,.057f,-.196f)) ||
                !Near(root.Find("Resíduo"),root.Find("Bandeja de resíduo"),new Vector3(0,.031f,-.121f)) ||
                !Near(root.Find("Encaixe"),root.Find("Colar de engate"),new Vector3(.194f,.057f,-.05f)))
                throw new System.InvalidOperationException("A placa deve acompanhar o instrumento correspondente.");
            var text=lab.balances;
            var bounds=text.rectTransform.rect;
            float full=text.GetPreferredValues("Entrada   100 g água  +  5 g sal\nColetor   0 g água  +  0 g sal\nAreia   0 g retida  ·  10 g na mistura",bounds.width,Mathf.Infinity).y;
            if (bounds.height+1<full) throw new System.InvalidOperationException("Altura insuficiente para o balanço.");
            return $"3 placas verificadas em espaço mundial; balanço de três linhas requer {full:F0} e dispõe de {bounds.height:F0} unidades.";
        }

        static void RailLabel(Canvas canvas,float width)
        {
            // A short physical nameplate behind the lettering remains legible against glass or the pale worktop.
            var anchor=canvas.transform;
            var plate=anchor.Find("Placa do rótulo");
            if (!plate)
                plate=Shape(anchor,"Placa do rótulo",PrimitiveType.Cube,Vector3.zero,Vector3.one,Graphite);
            float scale=Mathf.Abs(anchor.lossyScale.x);
            plate.localPosition=new Vector3(0,0,.008f/scale);
            plate.localScale=new Vector3(width,.047f,.009f)/scale;
            var text=canvas.GetComponentInChildren<TMP_Text>(true);
            text.fontSize=Mathf.Min(text.fontSize,22);
        }
    }
}
