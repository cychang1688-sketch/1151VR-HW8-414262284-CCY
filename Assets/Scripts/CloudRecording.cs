using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class CloudRecording : MonoBehaviour
{
    string output;
    readonly List<int> jumpFrames=new();
    public static readonly Vector2[] Route={
        new(0,0),new(1.5f,1.65f),new(-.2f,3.30f),new(-1.8f,4.95f),
        new(.1f,6.60f),new(1.7f,8.25f),new(0,9.90f)
    };
    public void Begin(string directory)
    {
        output=directory;
        DontDestroyOnLoad(gameObject);
        StartCoroutine(Record());
    }

    IEnumerator Record()
    {
        Directory.CreateDirectory(output);
        Time.captureFramerate=30;
        Time.timeScale=1;
        ClearScreen.Demo=true;
        int target=1;
        int clearFrames=0;
        int replayFrames=0;
        int lastJumps=0;
        int firstClear=-1;
        int firstReplay=-1;
        bool returning=false;
        bool sawClear=false;
        bool sawWalk=false;
        bool facedLeft=false;
        bool facedRight=false;
        float lastGround=-1;
        int frame=0;
        PlayerController player=FindAnyObjectByType<PlayerController>();
        player.Demo=true;
        for(;frame<1800;frame++)
        {
            if(SceneManager.GetActiveScene().name=="ClearScene")
            {
                if(firstClear<0)firstClear=frame;
                sawClear=true;
                clearFrames++;
                if(clearFrames==75)
                {
                    returning=true;
                    FindAnyObjectByType<ClearScreen>().ReturnToGame();
                }
            }
            else
            {
                player=FindAnyObjectByType<PlayerController>();
                player.Demo=true;
                if(returning)
                {
                    if(firstReplay<0)firstReplay=frame;
                    replayFrames++;
                    player.SetDemoInput(0,false);
                }
                else
                {
                    float x=player.transform.position.x;
                    float y=player.transform.position.y;
                    facedLeft|=player.transform.localScale.x<0;
                    facedRight|=player.transform.localScale.x>0;
                    sawWalk|=player.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Walk");
                    if(player.Grounded && y>lastGround+.8f)
                    {
                        lastGround=y;
                        Debug.Log($"HW8_LANDED: height={y:F2}");
                    }
                    if(target<Route.Length)
                    {
                        // Land before advancing to the next cloud. Movement and jumping
                        // use the same Rigidbody2D path as keyboard input.
                        if(player.Grounded && y>Route[target].y+.25f)
                            target++;
                    }
                    if(target<Route.Length)
                    {
                        float dx=Route[target].x-x;
                        float horizontal=Mathf.Abs(dx)<.07f?0:Mathf.Sign(dx);
                        if(frame<80)
                            horizontal=frame>=10&&frame<17?1:frame>=24&&frame<38?-1:frame>=46&&frame<53?1:0;
                        bool jump=frame>=80 && player.Grounded && y<Route[target].y+.15f;
                        player.SetDemoInput(horizontal,jump);
                    }
                    if(player.Jumps!=lastJumps)
                    {
                        jumpFrames.Add(frame);
                        lastJumps=player.Jumps;
                    }
                    if(y<-1.5f)throw new InvalidOperationException("The demo fell below the start platform.");
                }
            }

            yield return new WaitForEndOfFrame();
            Texture2D shot=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(output,$"frame{frame:D4}.jpg"),shot.EncodeToJPG(91));
            Destroy(shot);
            if(replayFrames>=55)break;
        }
        if(!sawClear||!returning||replayFrames<55||target<6||jumpFrames.Count<6||!sawWalk||!facedLeft||!facedRight)
            throw new InvalidOperationException("HW8 recording did not verify the complete route and replay.");
        Debug.Log("HW8_ANIMATION_OK: Walk played; the cat faced both left and right.");
        File.WriteAllText(Path.Combine(output,"jump-frames.txt"),string.Join("\n",jumpFrames));
        File.WriteAllText(Path.Combine(output,"capture-complete.txt"),(frame+1).ToString());
        File.WriteAllLines(Path.Combine(output,"record-info.txt"),new[]{
            (frame+1).ToString(),firstClear.ToString(),firstReplay.ToString()
        });
        Debug.Log($"HW8_RECORD_OK: {frame+1} frames; {jumpFrames.Count} physics jumps; ClearScene and return verified.");
        ClearScreen.Demo=false;
    }
}
