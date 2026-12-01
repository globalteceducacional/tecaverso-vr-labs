using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Tecaverso.Labs.Chemistry.Electrochemistry
{
    public sealed class ElectrochemicalSocket : XRSocketInteractor
    {
        public Dock role;
        public ElectrochemistryLab lab;
        ElectrochemicalPiece seating;
        public ElectrochemicalPiece Occupant { get; set; }

        public override bool CanHover(IXRHoverInteractable item) =>
            item is ElectrochemicalPiece p && p.lab == lab && lab.Accepts(this,p) && base.CanHover(item);
        public override bool CanSelect(IXRSelectInteractable item) =>
            seating != null && ReferenceEquals(item,seating) && base.CanSelect(item);
        public void Seat(ElectrochemicalPiece p)
        {
            if (!interactionManager) return;
            seating = p;
            try {
                interactionManager.SelectEnter((IXRSelectInteractor)this, (IXRSelectInteractable)p);
                interactionManager.SelectExit((IXRSelectInteractor)this, (IXRSelectInteractable)p);
            } finally { seating=null; }
        }
    }
}
