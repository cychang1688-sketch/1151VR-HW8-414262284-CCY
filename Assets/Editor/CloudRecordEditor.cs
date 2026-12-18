using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

public static class CloudRecordEditor
{
    const string DirectoryKey="HW8.RecordingDirectory";
    const string CloseKey="HW8.CloseEditor";

    [InitializeOnLoadMethod]
    static void Install()=>EditorApplication.playModeStateChanged+=Changed;

    [MenuItem("HW8/Record Complete Gameplay")]
    static void RecordMenu()=>Begin(false);
    public static void RecordAndExit()=>Begin(true);

    static void Begin(bool close)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Stop Play Mode first.");
        if(!File.Exists("Assets/Scenes/GameScene.unity"))
            CloudSceneBuilder.Create();
        else if(!close&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        string qa=Path.GetFullPath("../HW8-QA");
        Directory.CreateDirectory(qa);
        string output=Path.Combine(qa,"frames-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
        File.WriteAllText(Path.Combine(qa,"last-frames.txt"),output);
        SessionState.SetString(DirectoryKey,output);
        SessionState.SetBool(CloseKey,close);
        ShowGame();
        EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true;
    }
    static void ShowGame()
    {
        Type type=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if(type!=null)EditorWindow.GetWindow(type,false,"Game",true);
        else EditorApplication.ExecuteMenuItem("Window/General/Game");
    }
    static void Changed(PlayModeStateChange state)
    {
        string output=SessionState.GetString(DirectoryKey,"");
        if(string.IsNullOrEmpty(output))return;
        if(state==PlayModeStateChange.EnteredPlayMode)
        {
            ShowGame();
            new GameObject("Gameplay Recorder").AddComponent<CloudRecording>().Begin(output);
            EditorApplication.update+=Check;
        }
        else if(state==PlayModeStateChange.EnteredEditMode)
        {
            EditorApplication.update-=Check;
            SessionState.EraseString(DirectoryKey);
            ClearScreen.Demo=false;
            if(SessionState.GetBool(CloseKey,false))
                EditorApplication.Exit(File.Exists(Path.Combine(output,"capture-complete.txt"))?0:2);
        }
    }
    static void Check()
    {
        string output=SessionState.GetString(DirectoryKey,"");
        if(File.Exists(Path.Combine(output,"capture-complete.txt")))
        {
            EditorApplication.update-=Check;
            EditorApplication.isPlaying=false;
        }
    }
}
