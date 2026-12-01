using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Tecaverso.Labs.Chemistry.MixtureSeparation
{
    public sealed class SeparationSocket : XRSocketInteractor
    {
        public MixtureSeparationLab lab;
        bool seating;

        public override bool CanHover(IXRHoverInteractable item) =>
            item is SeparationTool tool && tool.lab == lab && lab.CanGrab(tool) && base.CanHover(item);
        public override bool CanSelect(IXRSelectInteractable item) =>
            seating && item is SeparationTool tool && tool.lab == lab && base.CanSelect(item);

        public void Seat(SeparationTool item)
        {
            if (!interactionManager || item.isSelected) return;
            seating = true;
            try
            {
                interactionManager.SelectEnter((IXRSelectInteractor)this, (IXRSelectInteractable)item);
                interactionManager.SelectExit((IXRSelectInteractor)this, (IXRSelectInteractable)item);
            }
            finally { seating = false; }
        }
    }
}