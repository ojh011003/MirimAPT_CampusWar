// One instance per shift. Reading a hint must not consume it.
internal sealed class CarKeyDialogue
{
    bool hallSpoken, basementSpoken, carSpoken, shadowObserved, silenceObserved;
    float waitingTime;
    int waitCall;

    public void Tick(bool waiting, float seconds)
    {
        if (waiting) waitingTime += seconds;
        else waitingTime=0;
        if(waitingTime>=6) waitCall=2;
        else if(waitingTime>=1 && waitCall==0) waitCall=1;
    }

    CaseLine? RouteLine(ShiftEscort escort)
    {
        if(waitCall>0) return waitCall==2 ? CaseLine.LostGuard : CaseLine.Wait;
        if(escort.FlashlightOn && !shadowObserved) return CaseLine.Shadow;
        if(!hallSpoken && escort.OnCarRoute && !escort.NearGarage) return CaseLine.Hall;
        if(!basementSpoken && escort.NearGarage) return CaseLine.Basement;
        if(!silenceObserved && escort.ManWalking) return CaseLine.Silent;
        return null;
    }

    public bool ObserveShadow(bool flashlightOn)
    {
        if (!flashlightOn || shadowObserved) return false;
        shadowObserved = true;
        return true;
    }

    public bool FirstVisitToCar()
    {
        if (carSpoken) return false;
        carSpoken = true;
        return true;
    }

    public CaseLine Next(ShiftEscort escort, bool headingToDoor)
    {
        var id = RouteLine(escort);
        if (!id.HasValue) return headingToDoor ? CaseLine.Hurry : CaseLine.Silent;
        switch(id.Value)
        {
            case CaseLine.Hall: hallSpoken=true; break;
            case CaseLine.Basement: basementSpoken=true; break;
            case CaseLine.Silent: silenceObserved=true; break;
            default: waitCall=0; waitingTime=0; break;
        }
        return id.Value;
    }
}
