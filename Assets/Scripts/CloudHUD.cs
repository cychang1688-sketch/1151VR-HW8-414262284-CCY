using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class CloudHUD : MonoBehaviour
{
    [SerializeField] PlayerController player;
    GUIStyle title,label,small,button;
    public void Configure(PlayerController target) => player=target;
    void OnGUI()
    {
        if(title==null)
        {
            title=Style(35,FontStyle.Bold);
            label=Style(19,FontStyle.Bold);
            small=Style(16,FontStyle.Normal);
            button=new GUIStyle(GUI.skin.button){fontSize=23,fontStyle=FontStyle.Bold};
        }
        Matrix4x4 original=GUI.matrix;
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2),Quaternion.identity,Vector3.one*scale);
        Panel(new Rect(28,24,288,96));
        Text(new Rect(48,31,250,25),"HW8 / PHYSICS & ANIMATION",small);
        Text(new Rect(46,58,266,48),"Cloudstep",title);
        Panel(new Rect(1014,24,238,86));
        Text(new Rect(1034,31,210,26),"CLOUD ASCENT",small);
        Text(new Rect(1033,60,210,36),$"{Mathf.Max(0,player.transform.position.y-.46f):F1} m  /  9.9 m",label);
        Panel(new Rect(28,648,1224,45));
        Text(new Rect(47,651,610,37),"ARROWS / A D  MOVE     SPACE  JUMP     R  RESTART",small);
        Text(new Rect(1020,651,216,37),$"JUMPS   {player.Jumps}",label);

        if(!player.Demo)
        {
            float direction=0;
            if(GUI.RepeatButton(new Rect(30,562,66,60),"‹",button))direction=-1;
            if(GUI.RepeatButton(new Rect(105,562,66,60),"›",button))direction=1;
            player.SetTouch(direction);
            if(GUI.Button(new Rect(1115,562,132,60),"JUMP",button))player.RequestJump();
        }
        GUI.matrix=original;
    }
    public static GUIStyle Style(int size,FontStyle weight)
    {
        var s=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=weight,alignment=TextAnchor.MiddleLeft};
        s.normal.textColor=new Color(.22f,.34f,.36f);
        return s;
    }
    public static void Panel(Rect r)
    {
        GUI.color=new Color(1,.985f,.91f,.94f);
        GUI.DrawTexture(r,Texture2D.whiteTexture);
        GUI.color=Color.white;
    }
    public static void Text(Rect r,string text,GUIStyle style)=>GUI.Label(r,text,style);
}
