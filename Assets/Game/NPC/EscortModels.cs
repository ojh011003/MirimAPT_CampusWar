using UnityEngine;

public sealed class EscortModels : ScriptableObject
{
    public GameObject grandmother;
    public GameObject disguised;
    public GameObject revealed;
    public GameObject guard;
    public GameObject carKey;

    public GameObject Get(Mission mission, bool showRevealed)
    {
        if (mission == Mission.Parcel) return grandmother;
        return showRevealed ? revealed : disguised;
    }
}
