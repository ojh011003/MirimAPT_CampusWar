using System;
using UnityEngine;

public sealed partial class NightShift
{
    CaseLine[] script;
    Action afterScript;
    bool caseWalking, headingToDoor;
    bool hallSpoken, basementSpoken, carSpoken, shadowObserved, silenceObserved;
    bool halfSpoken, fleeSpoken, attemptedRetreat;
    float waitingTime;
    int waitCall, doorPrompt;
    Vector3 retreatOrigin;
    string choiceKo, choiceEn;

    void ShowCaption(CaseLine id)
    {
        var text=CaseSpeech.Get(id);
        if(text.EnglishSpeaker=="Guard")
        {
            ui.GuardCaption(text.Korean,text.English);
            return;
        }
        ui.AddGhostCaption(text.Korean,text.English);
    }

    System.Collections.IEnumerator EndWithCaptions(params CaseLine[] lines)
    {
        ReturnToField();
        foreach(var id in lines)
        {
            ShowCaption(id);
            yield return new WaitForSecondsRealtime(2.5f);
        }

        Finish();
    }

    void Speak(Action next, params CaseLine[] lines)
    {
        script=lines;
        afterScript=next;
        Show(Page.Script);
    }

    void DrawScriptLine()
    {
        var id=script[line];
        if(id==CaseLine.Latch) escort.CloseRoom();
        if(id==CaseLine.Stare) escort.LookAtGuard();
        var text=CaseSpeech.Get(id);
        ui.Page(text.Speaker,text.EnglishSpeaker,text.Korean,text.English,("다음 · E","Next / E"));
    }

    void AdvanceScript()
    {
        transitionFrame=Time.frameCount;
        if(++line<script.Length) { DrawScriptLine(); return; }
        var next=afterScript;
        afterScript=null;
        next();
    }

    void BeginRequest()
    {
        Speak(()=>Show(Page.RequestChoice),CaseLine.Intro,CaseLine.Lost,CaseLine.Ask);
    }

    void StartCaseWalk()
    {
        caseWalking=true;
        Show(Page.Field);
        GameSignals.Play(Cue.Follow,Mission.CarKey);
    }

    void OpenDoorChoice()
    {
        choiceKo="주민을 따라 기계실로 들어갈까요?";
        choiceEn="Follow the man inside?";
        doorPrompt=0;
        Show(Page.Choice);
    }

    void ReturnToField() => Show(Page.Field);

    void RevealGhost()
    {
        ReturnToField();
        GameSignals.Play(Cue.Reveal,Mission.CarKey);
    }

    void ClearTimer()
    {
        deadline=-1;
        ui.Timer("");
    }

    void UpdateCase()
    {
        if(State.Stage!=ShiftStage.FindCarKey || page!=Page.Field || !caseWalking) return;
        if(deadline>=0)
        {
            attemptedRetreat |= escort.Retreating(retreatOrigin);
            if(!halfSpoken && deadline-Time.unscaledTimeAsDouble<=4)
            {
                halfSpoken=true;
                ShowCaption(CaseLine.Half);
            }
            if(!fleeSpoken && attemptedRetreat)
            {
                fleeSpoken=true;
                ShowCaption(CaseLine.Flee);
            }
            return;
        }
        if(continued) return;
        if(escort.WaitingForPlayer || (escort.ManWalking && escort.GuardStopped)) waitingTime+=Time.deltaTime;
        else waitingTime=0;
        if(waitingTime>=6) waitCall=2;
        else if(waitingTime>=1 && waitCall==0) waitCall=1;
    }

    CaseLine? RouteLine()
    {
        if(waitCall>0) return waitCall==2 ? CaseLine.LostGuard : CaseLine.Wait;
        if(escort.FlashlightOn && !shadowObserved) return CaseLine.Shadow;
        if(!hallSpoken && escort.OnCarRoute && !escort.NearGarage) return CaseLine.Hall;
        if(!basementSpoken && escort.NearGarage) return CaseLine.Basement;
        if(!silenceObserved && escort.ManWalking) return CaseLine.Silent;
        return null;
    }

    void TalkOnRoute()
    {
        if(continued && escort.ReadyInside) { Speak(RevealGhost,CaseLine.Inside,CaseLine.Latch,CaseLine.Stare); return; }
        if(continued) { Speak(ReturnToField,CaseLine.Hurry); return; }
        if(escort.PlayerAtDoor) { Speak(OpenDoorChoice,CaseLine.Door); return; }
        if(escort.FlashlightOn && !shadowObserved)
        {
            shadowObserved=true;
            ShowCaption(CaseLine.Shadow);
            return;
        }
        if(escort.InParking)
        {
            if(!carSpoken) { carSpoken=true; Speak(ReturnToField,CaseLine.Car); return; }
            if(State.HasSeenKey) Speak(LeadToDoor,CaseLine.Deny,CaseLine.Lead);
            else Speak(LeadToDoor,CaseLine.Lead);
            return;
        }
        var id=RouteLine();
        if(!id.HasValue) { Speak(ReturnToField,headingToDoor ? CaseLine.Hurry : CaseLine.Silent); return; }
        switch(id.Value)
        {
            case CaseLine.Hall: hallSpoken=true; break;
            case CaseLine.Basement: basementSpoken=true; break;
            case CaseLine.Silent: silenceObserved=true; break;
            default: waitCall=0; waitingTime=0; break;
        }
        Speak(ReturnToField,id.Value);
    }

    void LeadToDoor()
    {
        headingToDoor=true;
        Show(Page.Field);
        GameSignals.Play(Cue.LeadToDoor,Mission.CarKey);
    }
}
