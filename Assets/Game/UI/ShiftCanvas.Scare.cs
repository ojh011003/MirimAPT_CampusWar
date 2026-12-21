using UnityEngine;
using UnityEngine.UI;

public sealed partial class ShiftCanvas
{
    RectTransform challenge, countdown;
    Image blackout;
    Text instruction, remaining;
    readonly Image[] tiles = new Image[8];

    internal void BeginChallenge(bool armed)
    {
        ledger.gameObject.SetActive(false);
        escortReply.gameObject.SetActive(false);
        blackout = Panel(root,"Blackout",Color.black).GetComponent<Image>();
        Stretch(blackout.rectTransform);
        blackout.enabled = false;
        challenge = Panel(root,"Exorcism",new Color(.04f,.027f,.023f,.93f));
        Place(challenge,.5f,0,0,74,560,126,.5f,0);
        instruction = Label(challenge,"Command",23,paper,22,-8,405,40);
        Write(instruction,armed ? "[ R ]   부적 사용" : "남은 부적이 없습니다.",
            armed ? "[ R ]   Use charm" : "No charm left");
        remaining = Label(challenge,"Response time",25,accent,417,-8,121,40);
        remaining.alignment = TextAnchor.MiddleRight;
        countdown = Panel(challenge,"Countdown",new Color(1,.37f,.23f));
        for (int i=0;i<tiles.Length;i++)
        {
            var tile=Panel(challenge,"Direction "+i,ink);
            Place(tile,0,0,22+i*65,17,59,56,0,0);
            tiles[i]=tile.GetComponent<Image>();
            // Draw the arrows independently of OS font coverage.
            var arrow=Rect(tile,"Arrow");
            Place(arrow,.5f,.5f,0,0,30,30,.5f,.5f);
            void Line(float x,float y,float height,float degrees)
            {
                var stroke=Panel(arrow,"Stroke",paper);
                Place(stroke,.5f,.5f,x,y,5,height,.5f,.5f);
                stroke.localRotation=Quaternion.Euler(0,0,degrees);
            }
            Line(0,-1,29,0);
            Line(-6,8,18,-45);
            Line(6,8,18,45);
            tile.gameObject.SetActive(false);
        }
        challenge.gameObject.SetActive(false);
    }

    internal void ShowSequence(int[] directions)
    {
        Write(instruction,"순서대로 입력하세요","Match the arrows in order");
        challenge.sizeDelta=new Vector2(560,126);
        for(int i=0;i<tiles.Length;i++)
        {
            tiles[i].gameObject.SetActive(true);
            tiles[i].transform.GetChild(0).localRotation=Quaternion.Euler(0,0,-90*directions[i]);
        }
    }

    internal void ChallengeTime(float seconds,float limit,int matched)
    {
        if (!challenge.gameObject.activeSelf)
        {
            challenge.sizeDelta=new Vector2(560,56);
            challenge.gameObject.SetActive(true);
        }
        remaining.text=(Mathf.Ceil(seconds*100)/100).ToString("0.00")+" s";
        Place(countdown,0,0,0,0,560*Mathf.Clamp01(seconds/limit),5,0,0);
        for(int i=0;i<tiles.Length;i++)
            tiles[i].color=i<matched ? new Color(.15f,.43f,.32f) :
                i==matched ? new Color(.84f,.23f,.12f) : new Color(.19f,.17f,.16f);
    }

    internal void HideChallenge() => challenge.gameObject.SetActive(false);
    internal void Blackout() => blackout.enabled=true;

    internal void EndChallenge()
    {
        if(challenge) Object.Destroy(challenge.gameObject);
        if(blackout) Object.Destroy(blackout.gameObject);
        if(ledger) ledger.gameObject.SetActive(true);
    }
}
