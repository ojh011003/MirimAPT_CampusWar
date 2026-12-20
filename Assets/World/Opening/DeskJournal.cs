using UnityEngine;
using UnityEngine.InputSystem;

namespace Mirim.World
{
    public sealed partial class Patrol
    {
        bool readingJournal, journalTarget;
        int spread, turn;
        float openedAt, turnedAt;
        const float TurnSeconds = .54f;
        readonly Texture2D[] sheets = new Texture2D[4];
        Collider deskJournal;

        void PrepareJournal()
        {
            if (!feeds) return;
            var target = new GameObject("전직자의 일지");
            target.transform.SetParent(feeds.transform, false);
            // Centre and dimensions of the teal ledger in Station.fbx.
            target.transform.position = new Vector3(-7.246f, .855f, -22.389f);
            target.transform.rotation = Quaternion.Euler(0,-1.43f,0);
            var box = target.AddComponent<BoxCollider>();
            box.size = new Vector3(.524f,.020f,.355f);
            deskJournal = box;
        }

        void OpenJournal()
        {
            for (int i=0; i<sheets.Length; i++)
            {
                if (!sheets[i]) sheets[i]=Resources.Load<Texture2D>("DeskJournal"+(i+1));
                if (!sheets[i]) { Debug.LogError("Missing journal page "+(i+1)); return; }
            }
            readingJournal=true;
            spread=turn=0;
            openedAt=Time.unscaledTime;
            shift.SetOpening(true);
            UpdateCursor();
        }

        void CloseJournal()
        {
            if (!readingJournal) return;
            readingJournal=journalTarget=false;
            turn=0;
            shift.SetOpening(false);
            UpdateCursor();
        }

        Rect JournalRect()
        {
            float scale=Mathf.Min(Screen.width/1220f, Screen.height/814f);
            float zoom=Mathf.SmoothStep(.72f,1,(Time.unscaledTime-openedAt)/.24f);
            Vector2 size=new Vector2(1120,710)*(scale*zoom);
            return new Rect((new Vector2(Screen.width,Screen.height)-size)*.5f,size);
        }

        void JournalInput(Keyboard keys, Mouse mouse)
        {
            if (keys!=null && (keys.eKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame))
            { CloseJournal(); return; }
            if (turn!=0)
            {
                if (Time.unscaledTime-turnedAt>=TurnSeconds) { spread+=turn; turn=0; }
                return;
            }
            int step=0;
            if (keys!=null && keys.rightArrowKey.wasPressedThisFrame) step=1;
            if (keys!=null && keys.leftArrowKey.wasPressedThisFrame) step=-1;
            if (mouse!=null && mouse.leftButton.wasPressedThisFrame)
            {
                Vector2 point=mouse.position.ReadValue();
                point.y=Screen.height-point.y;
                var book=JournalRect();
                if (book.Contains(point)) step=point.x<book.center.x ? -1 : 1;
            }
            if (step==0 || spread+step<0 || spread+step>1) return;
            turn=step;
            turnedAt=Time.unscaledTime;
        }

        static void JournalFill(Rect rect,Color tint)
        {
            GUI.color=tint;
            GUI.DrawTexture(rect,Texture2D.whiteTexture);
        }

        void DrawJournal()
        {
            if (Event.current.type!=EventType.Repaint) return;
            Color saved=GUI.color;
            Rect book=JournalRect();
            float half=book.width*.5f, spine=book.center.x, rim=book.height*.014f;
            JournalFill(new Rect(0,0,Screen.width,Screen.height),new Color(.024f,.028f,.025f,.84f));
            JournalFill(new Rect(book.x-rim,book.y-rim,book.width+2*rim,book.height+2.6f*rim),new Color(.12f,.28f,.24f));
            JournalFill(new Rect(book.x,book.y+rim,book.width,book.height),new Color(.62f,.56f,.41f));
            GUI.color=Color.white;
            GUI.DrawTexture(new Rect(book.x,book.y,half,book.height),sheets[2*(turn<0 ? spread-1 : spread)]);
            GUI.DrawTexture(new Rect(spine,book.y,half,book.height),sheets[2*(turn>0 ? spread+1 : spread)+1]);
            if (turn!=0)
            {
                float progress=Mathf.Clamp01((Time.unscaledTime-turnedAt)/TurnSeconds);
                float angle=Mathf.SmoothStep(0,Mathf.PI,progress);
                float extent=Mathf.Cos(angle)*turn, lift=Mathf.Sin(angle);
                int page=progress<.5f ? spread*2+(turn>0 ? 1 : 0) : (spread+turn)*2+(turn<0 ? 1 : 0);
                // Project the curved leaf in strips. Both printed faces meet at the spine.
                const int strips=48;
                for (int i=0;i<strips && Mathf.Abs(extent)>.002f;i++)
                {
                    float u=i/(float)strips,v=(i+1)/(float)strips;
                    float a=spine+half*u*extent,b=spine+half*v*extent;
                    float arch=lift*(Mathf.Sin(u*Mathf.PI*.84f)+u*.28f);
                    var strip=new Rect(Mathf.Min(a,b),book.y-3*rim*arch,Mathf.Abs(b-a)+.6f,book.height+4*rim*arch);
                    float shade=1-lift*(.13f+.15f*u);
                    GUI.color=new Color(shade,shade,shade);
                    GUI.DrawTextureWithTexCoords(strip,sheets[page],new Rect(extent>0 ? u : 1-v,0,v-u,1));
                }
            }
            GUI.color=saved;
            JournalCaption(spread==0 ? "오른쪽 페이지 클릭  ·  →  다음 장       E / Esc  덮기"
                                     : "왼쪽 페이지 클릭  ·  ←  이전 장       E / Esc  덮기",null,.97f,.84f);
        }
    }
}
