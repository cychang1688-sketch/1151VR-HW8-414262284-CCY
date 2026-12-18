using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ClearScreen : MonoBehaviour
{
    public static bool Demo { get; set; }
    GUIStyle title,subtitle;
    void Update()
    {
        if(!Demo && (Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.Space)
            ||(Input.touchCount>0&&Input.GetTouch(0).phase==TouchPhase.Began)))
            ReturnToGame();
    }
    public void ReturnToGame()=>SceneManager.LoadScene("GameScene");
    void OnGUI()
    {
        if(title==null){title=CloudHUD.Style(57,FontStyle.Bold);subtitle=CloudHUD.Style(22,FontStyle.Normal);}
        Matrix4x4 original=GUI.matrix;
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2),Quaternion.identity,Vector3.one*scale);
        CloudHUD.Panel(new Rect(326,237,628,253));
        CloudHUD.Text(new Rect(377,264,540,80),"Summit reached!",title);
        CloudHUD.Text(new Rect(380,355,535,43),"All six cloud platforms cleared.",subtitle);
        CloudHUD.Text(new Rect(380,420,535,43),"CLICK / TAP TO PLAY AGAIN",subtitle);
        GUI.matrix=original;
    }
}
