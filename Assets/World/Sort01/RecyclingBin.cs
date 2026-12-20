using UnityEngine;

namespace Mirim.World
{
    public sealed class RecyclingBin : MonoBehaviour
    {
        public Transform lid;
        public int category;
        static readonly string[] Names={"종이","유리","캔","비닐","플라스틱"};
        static readonly string[] English={"Paper","Glass","Cans","Film","Plastic"};
        bool open;
        float progress;
        public void Toggle() => open=!open;

        void Update()
        {
            float goal=open?1:0;
            if(progress==goal)return;
            progress=Mathf.MoveTowards(progress,goal,Time.deltaTime*(open?1.7f:2.05f));
            lid.localRotation=Quaternion.AngleAxis(-104f*Mathf.SmoothStep(0,1,progress),Vector3.right);
        }

        public void Prompt(Font font)
        {
            bool ko=font && font.HasCharacter('종');
            var style=new GUIStyle(GUI.skin.box){fontSize=18,alignment=TextAnchor.MiddleCenter};
            if(ko)style.font=font;
            var title=ko ? Names[category]+(open?" 수거함 닫기":" 수거함 열기") :
                (open?"Close ":"Open ")+English[category]+" bin";
            GUI.Box(new Rect(Screen.width*.5f-154,Screen.height-85,308,39),"[ E ]   "+title,style);
        }
    }
}