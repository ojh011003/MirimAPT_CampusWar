using UnityEngine;
using UnityEngine.SceneManagement;

internal sealed class MachineRoomFixtures
{
    readonly Transform door;
    readonly Quaternion closedRotation;
    readonly Light roomLight;

    public MachineRoomFixtures(Scene scene, Transform door, Vector3 inside)
    {
        this.door = door;
        if(door) closedRotation=door.rotation;
        float nearest=float.PositiveInfinity;
        foreach(var lamp in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            float gap=(lamp.transform.position-inside).sqrMagnitude;
            if(lamp.type!=LightType.Point || lamp.gameObject.scene!=scene || gap>=nearest) continue;
            roomLight=lamp;
            nearest=gap;
        }
    }

    public void Open()
    {
        if (door) door.rotation = Quaternion.AngleAxis(90, Vector3.up) * closedRotation;
    }

    public void Close()
    {
        if (door) door.rotation = closedRotation;
    }

    public System.Collections.IEnumerator FlickerRoom()
    {
        if (!roomLight) yield break;
        float initial=roomLight.intensity;
        for(int i=0;i<2;i++)
        {
            roomLight.intensity=initial*.08f;
            yield return new WaitForSecondsRealtime(.12f);
            roomLight.intensity=initial;
            yield return new WaitForSecondsRealtime(.2f);
        }
    }
}
