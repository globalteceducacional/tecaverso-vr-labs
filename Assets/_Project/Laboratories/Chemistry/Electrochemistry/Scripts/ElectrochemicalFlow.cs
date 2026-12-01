using Tecaverso.Interaction;
using UnityEngine;

namespace Tecaverso.Labs.Chemistry.Electrochemistry
{
    public sealed class ElectrochemicalFlow : MonoBehaviour
    {
        public Transform start, end;
        public LineRenderer cable, overlay;
        public Color ink = Color.cyan;
        public bool flexible;
        MaterialPropertyBlock block;
        ElectrochemicalPiece startPlug,endPlug;
        bool visible;
        int direction;
        float phase;
        const int Samples=17;
        readonly Vector3[] path=new Vector3[Samples];
        public void SetFlow(bool on, int sign)
        {
            visible=on;
            direction=sign;
            overlay.enabled=on;
            if (!on) phase=0;
            if (flexible) UpdateCable();
            RenderStroke();
        }
        void LateUpdate()
        {
            if (flexible) UpdateCable();
            if (visible)
            {
                if (!MotionPreferences.Reduced) phase=Mathf.Repeat(phase+Time.deltaTime*.65f,1f);
                RenderStroke();
            }
        }
        void UpdateCable()
        {
            if(!startPlug)startPlug=start.GetComponent<ElectrochemicalPiece>();
            if(!endPlug)endPlug=end.GetComponent<ElectrochemicalPiece>();
            var a=start.position;var b=end.position;
            Dock? from=startPlug.Docked?startPlug.Docked.role:(Dock?)null;
            Dock? to=endPlug.Docked?endPlug.Docked.role:(Dock?)null;
            if(GalvanicCell.TryRoute(from,to,out _,out bool atB))
            {
                // Take the lead outside the glass, above the rim, then descend to its binding post.
                bool startsAtCup=from==Dock.TerminalA||from==Dock.TerminalB;
                Vector3 cup=startsAtCup?a:b, post=startsAtCup?b:a;
                float side=atB?1:-1;
                Vector3 high=cup+new Vector3(side*.53f,.23f,.025f);
                Vector3 bend=new Vector3(cup.x+side*.48f,post.y+.10f,post.z+.04f);
                for(int i=0;i<Samples;i++){
                    float t=i/(float)(Samples-1);if(!startsAtCup)t=1-t;
                    float u=1-t;
                    path[i]=u*u*u*cup+3*u*u*t*high+3*u*t*t*bend+t*t*t*post;
                }
            }
            else{
                float sag=Mathf.Min(.14f,Vector3.Distance(a,b)*.14f);
                for(int i=0;i<Samples;i++){
                    float t=i/(float)(Samples-1);
                    path[i]=Vector3.Lerp(a,b,t)-Vector3.up*(4*t*(1-t)*sag);
                }
            }
            cable.SetPositions(path);overlay.SetPositions(path);
        }
        void RenderStroke()
        {
            block??=new MaterialPropertyBlock();
            block.SetFloat("_Direction",direction);
            block.SetFloat("_Phase",MotionPreferences.Reduced?0:phase);
            block.SetColor("_BaseColor",ink);
            overlay.SetPropertyBlock(block);
        }
        void OnDisable()
        {
            if(overlay) overlay.enabled=false;
            phase=0;
        }
    }
}
