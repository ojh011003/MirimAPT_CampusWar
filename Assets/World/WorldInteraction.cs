using UnityEngine;

namespace MirimAPT.World
{
    [DisallowMultipleComponent]
    public sealed class WorldInteraction : MonoBehaviour
    {
        public ActionId action;

        public string Prompt(bool korean)
        {
            switch (action)
            {
                case ActionId.Intercom: return korean ? "E  인터폰" : "E  Intercom";
                case ActionId.PickupParcel: return korean ? "E  택배 수령" : "E  Pick up parcel";
                case ActionId.Deliver: return korean ? "E  택배 전달" : "E  Deliver parcel";
                case ActionId.Shop: return korean ? "E  상점" : "E  Shop";
                case ActionId.CheckDoor: return korean ? "E  분리수거장 확인" : "E  Check recycling door";
                default: return "E";
            }
        }
    }
}
