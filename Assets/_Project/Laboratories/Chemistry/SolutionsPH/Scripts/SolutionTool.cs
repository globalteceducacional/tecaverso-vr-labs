using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Tecaverso.Labs.Chemistry.Solutions
{
    public enum ToolKind { Water, NaCl, KCl, A, B, Pipette, Burette, Probe }

    public sealed class SolutionTool : XRGrabInteractable
    {
        public ToolKind kind;
        public SolutionsPHLab lab;
        public Transform tip, home;
        public ParticleSystem doseEffect;
        public SolutionDock probeStand;
        bool returnPending;
        protected override void OnActivated(ActivateEventArgs args)
        {
            base.OnActivated(args);
            if (lab && !lab.Modal && lab.Use(this) && doseEffect && !Tecaverso.Interaction.MotionPreferences.Reduced)
                doseEffect.Emit(12);
        }
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            returnPending = false;
        }
        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            if (!(args.interactorObject is XRSocketInteractor)) returnPending = true;
        }
        void LateUpdate()
        {
            if (!returnPending || isSelected) return;
            returnPending = false;
            bool dockProbe = probeStand && Vector3.Distance(tip.position, probeStand.transform.position) < .28f;
            var anchor = dockProbe ? probeStand.attachTransform : home;
            transform.SetPositionAndRotation(anchor.position,anchor.rotation);
            var body = GetComponent<Rigidbody>();
            body.position = anchor.position;
            body.rotation = anchor.rotation;
        }
    }
}
