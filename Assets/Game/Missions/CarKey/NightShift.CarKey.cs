using System;
using UnityEngine;

public sealed partial class NightShift
{
    CaseLine[] script;
    Action afterScript;
    bool caseWalking, headingToDoor;
    readonly CarKeyDialogue dialogue = new CarKeyDialogue();
    int doorPrompt;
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
            yield return new WaitForSeconds(2.5f);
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

    void UpdateCase()
    {
        if(State.Stage!=ShiftStage.FindCarKey || page!=Page.Field || !caseWalking) return;
        if(continued) return;
        dialogue.Tick(escort.WaitingForPlayer || (escort.ManWalking && escort.GuardStopped), Time.deltaTime);
    }

    void TalkOnRoute()
    {
        if(continued && escort.ReadyInside) { Speak(RevealGhost,CaseLine.Inside,CaseLine.Latch,CaseLine.Stare); return; }
        if(continued) { Speak(ReturnToField,CaseLine.Hurry); return; }
        if(escort.PlayerAtDoor) { Speak(OpenDoorChoice,CaseLine.Door); return; }
        if (dialogue.ObserveShadow(escort.FlashlightOn))
        {
            ShowCaption(CaseLine.Shadow);
            return;
        }
        if(escort.InParking)
        {
            if (dialogue.FirstVisitToCar()) { Speak(ReturnToField,CaseLine.Car); return; }
            if(State.HasSeenKey) Speak(LeadToDoor,CaseLine.Deny,CaseLine.Lead);
            else Speak(LeadToDoor,CaseLine.Lead);
            return;
        }
        Speak(ReturnToField, dialogue.Next(escort, headingToDoor));
    }

    void LeadToDoor()
    {
        headingToDoor=true;
        Show(Page.Field);
        GameSignals.Play(Cue.LeadToDoor,Mission.CarKey);
    }
}
