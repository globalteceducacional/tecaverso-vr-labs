using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Tecaverso.Labs.Chemistry.MixtureSeparation
{
    public sealed class SeparationTool : XRGrabInteractable
    {
        public MixtureSeparationLab lab;
        public Transform home;
        public Instrument kind;
        bool released;

        public override bool IsSelectableBy(IXRSelectInteractor interactor) =>
            lab && lab.CanGrab(this) && base.IsSelectableBy(interactor);
        public override bool IsHoverableBy(IXRHoverInteractor interactor) =>
            lab && lab.CanGrab(this) && base.IsHoverableBy(interactor);

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            released = false;
            if (args.interactorObject is not XRSocketInteractor) lab.Take(this);
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            if (args.interactorObject is not XRSocketInteractor) released = true;
        }

        void LateUpdate()
        {
            if (!released || isSelected) return;
            released = false;
            lab.Release(this);
        }

        public void Place(Transform anchor)
        {
            released = false;
            var body = GetComponent<Rigidbody>();
            body.position = anchor.position;
            body.rotation = anchor.rotation;
            transform.SetPositionAndRotation(anchor.position, anchor.rotation);
        }
    }
}