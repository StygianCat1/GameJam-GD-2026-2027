using Unity.VisualScripting;

namespace Script.OtherThing
{
    public interface I_Interact
    {
        public string InteractMessage { get; }
        public void Interact();
    }

}