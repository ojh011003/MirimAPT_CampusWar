using UnityEngine;

namespace Mirim
{
    public partial class NightVFX
    {
        void DrawDeath()
        {
            GUI.color=new Color(0,0,0,Mathf.Clamp01(Age*1.6f));
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
    }
}
