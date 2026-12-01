using UnityEngine;
using UnityEngine.UI;

namespace Tecaverso.Labs.Chemistry.Solutions
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitrationPlot : MaskableGraphic
    {
        public Titration series;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = GetPixelAdjustedRect();
            Vector2 origin = new Vector2(r.xMin+42,r.yMin+38);
            float w=r.width-70,h=r.height-55;
            Color ink=new(.07f,.17f,.32f);
            Stroke(vh,origin,origin+Vector2.up*h,4,ink);
            Stroke(vh,origin,origin+Vector2.right*w,4,ink);
            Stroke(vh,origin+Vector2.up*h*.5f,origin+new Vector2(w,h*.5f),2.5f,new Color(.51f,.55f,.64f));
            for(int tick=0;tick<=4;tick++){
                var at=origin+Vector2.right*(w*tick/4);
                Stroke(vh,at,at+Vector2.down*5,3,ink);
            }
            if (series==null) return;
            Vector2 previous=origin;
            for(int i=0;i<series.Curve.Count;i++){
                var sample=series.Curve[i];
                var p=origin+new Vector2(w*sample.volume/Titration.Limit,h*(float)sample.ph/14);
                if(i>0) Stroke(vh,previous,p,4.5f,color);
                Stroke(vh,p-Vector2.right*4,p+Vector2.right*4,8,color);
                previous=p;
            }
        }
        static void Stroke(VertexHelper vh,Vector2 a,Vector2 b,float width,Color32 shade)
        {
            Vector2 v=(b-a).normalized, n=new Vector2(-v.y,v.x)*width*.5f;
            int i=vh.currentVertCount;
            vh.AddVert(a-n,shade,Vector2.zero); vh.AddVert(a+n,shade,Vector2.zero);
            vh.AddVert(b+n,shade,Vector2.zero); vh.AddVert(b-n,shade,Vector2.zero);
            vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);
        }
    }
}
