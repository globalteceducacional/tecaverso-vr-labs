using DG.Tweening;
using Tecaverso.Interaction;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Tecaverso.Labs.Chemistry.Electrochemistry
{
    public sealed class ElectrochemicalPiece : XRGrabInteractable
    {
        public ElectrochemistryLab lab;
        public PieceKind kind;
        public Metal metal;
        public Transform home, visual;
        public ElectrochemicalSocket Docked { get; set; }
        bool released, inHand;
        ElectrochemicalSocket nearest;
        Tween settling;
        public override bool IsSelectableBy(IXRSelectInteractor hand) =>
            lab && !lab.Modal && base.IsSelectableBy(hand);
        protected override void OnSelectEntered(SelectEnterEventArgs e)
        {
            base.OnSelectEntered(e);
            if (e.interactorObject is XRSocketInteractor) return;
            settling?.Kill();
            visual.localPosition=Vector3.zero;
            released=false;inHand=true;nearest=null;
            lab.Remove(this);
            lab.Guide(this,null);
        }
        protected override void OnSelectExited(SelectExitEventArgs e)
        {
            base.OnSelectExited(e);
            if (!(e.interactorObject is XRSocketInteractor)){inHand=false;nearest=null;released=true;}
        }
        void LateUpdate()
        {
            if(inHand && !lab.Modal){
                var next=lab.Nearest(transform.position);
                if(next!=nearest){nearest=next;lab.Guide(this,next);}
            }
            if (!released) return;
            released=inHand=false;nearest=null;
            lab.Release(this);
        }
        public void Anchor(Transform target, bool animate)
        {
            released=inHand=false;nearest=null;
            settling?.Kill();
            var start=visual.position;
            transform.SetPositionAndRotation(target.position,target.rotation);
            var body=GetComponent<Rigidbody>();
            body.position=target.position; body.rotation=target.rotation;
            visual.localPosition=Vector3.zero;
            if (animate && !MotionPreferences.Reduced && Vector3.Distance(start,target.position)<.45f)
            {
                visual.position=start;
                settling=visual.DOLocalMove(Vector3.zero,.14f).SetUpdate(true).SetEase(Ease.OutQuad);
            }
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            settling?.Kill();
            if (visual) visual.localPosition=Vector3.zero;
            released=inHand=false;nearest=null;
        }
    }
}
