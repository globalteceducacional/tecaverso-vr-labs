using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Tecaverso.Labs.Chemistry.Solutions
{
    public sealed class SolutionDock : XRSocketInteractor
    {
        public SolutionTool probe;
        public override bool CanHover(IXRHoverInteractable target) => ReferenceEquals(target,probe) && base.CanHover(target);
        public override bool CanSelect(IXRSelectInteractable target) =>
            ReferenceEquals(target,probe) && !probe.lab.Modal && (!probe.isSelected || IsSelecting(probe)) && base.CanSelect(target);
    }
}
