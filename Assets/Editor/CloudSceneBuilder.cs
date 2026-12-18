using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

public static class CloudSceneBuilder
{
    public static readonly Vector2[] Platforms={
        new(0,0),new(1.5f,1.65f),new(-.2f,3.30f),new(-1.8f,4.95f),
        new(.1f,6.60f),new(1.7f,8.25f),new(0,9.90f)
    };
    const string Generated="Assets/Cloudstep/";

    [MenuItem("HW8/Create Cloudstep Scenes")]
    public static void Create()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory(Generated);
        EditorSettings.defaultBehaviorMode=EditorBehaviorMode.Mode2D;
        AssetDatabase.Refresh();
        foreach(string file in Directory.GetFiles("Assets/Art","*.png"))
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(file);
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=180;
            importer.alphaIsTransparency=true;
            importer.mipmapEnabled=false;
            importer.filterMode=FilterMode.Bilinear;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        var controller=AnimationController();
        var game=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Camera camera=CameraAt();
        Backdrop(camera.transform);
        foreach(Vector2 location in Platforms)Cloud(location);
        var player=new GameObject("Cat");
        player.transform.position=new Vector3(0,.52f,0);
        var renderer=player.AddComponent<SpriteRenderer>();
        renderer.sprite=Sprite("cat_walk1");
        renderer.sortingOrder=5;
        var physics=player.AddComponent<Rigidbody2D>();
        physics.gravityScale=3;
        physics.freezeRotation=true;
        physics.interpolation=RigidbodyInterpolation2D.Interpolate;
        physics.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        var collider=player.AddComponent<CircleCollider2D>();
        collider.radius=.38f;
        collider.offset=new Vector2(0,-.09f);
        var physicsMaterial=new PhysicsMaterial2D("Cat Friction"){friction=0,bounciness=0};
        string materialPath=Generated+"Cat Friction.physicsMaterial2D";
        if(!AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(materialPath))
            AssetDatabase.CreateAsset(physicsMaterial,materialPath);
        collider.sharedMaterial=AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(materialPath);
        player.AddComponent<Animator>().runtimeAnimatorController=controller;
        var audio=player.AddComponent<AudioSource>();
        audio.playOnAwake=false;
        var playerScript=player.AddComponent<PlayerController>();
        var settings=new SerializedObject(playerScript);
        settings.FindProperty("sound").objectReferenceValue=audio;
        settings.ApplyModifiedPropertiesWithoutUndo();
        camera.gameObject.AddComponent<CloudCamera>().Configure(player.transform);
        var hud=new GameObject("Game HUD").AddComponent<CloudHUD>();
        hud.Configure(playerScript);
        Vector2 summit=Platforms[Platforms.Length-1];
        var flag=Draw("Summit Flag","flag",new Vector3(summit.x,summit.y+.88f,0),Vector3.one*1.1f,3);
        flag.tag="Finish";
        var goal=flag.AddComponent<BoxCollider2D>();
        goal.isTrigger=true;
        goal.size=new Vector2(.78f,1.25f);
        goal.offset=new Vector2(.06f,0);
        PlayerSettings.productName="Cloudstep";
        PlayerSettings.companyName="Unity HW8";
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.runInBackground=true;
        QualitySettings.antiAliasing=4;
        EditorSceneManager.SaveScene(game,"Assets/Scenes/GameScene.unity");

        var clear=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var clearCamera=CameraAt();
        clearCamera.transform.position=new Vector3(0,2.1f,-10);
        Backdrop(clearCamera.transform);
        Draw("Summit Cloud","cloud",new Vector3(0,.25f,0),new Vector3(1.6f,1.6f,1),1);
        Draw("Summit Cat","cat_walk1",new Vector3(0,1.3f,0),Vector3.one*1.35f,3);
        new GameObject("Clear Screen").AddComponent<ClearScreen>();
        EditorSceneManager.SaveScene(clear,"Assets/Scenes/ClearScene.unity");
        EditorBuildSettings.scenes=new[]{
            new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity",true),
            new EditorBuildSettingsScene("Assets/Scenes/ClearScene.unity",true)
        };
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("HW8_SCENES_OK");
    }

    static Camera CameraAt()
    {
        var camera=new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag="MainCamera";
        camera.orthographic=true;
        camera.orthographicSize=3.8f;
        camera.transform.position=new Vector3(0,2.1f,-10);
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=new Color(.56f,.76f,.76f);
        camera.gameObject.AddComponent<AudioListener>();
        return camera;
    }

    static void Backdrop(Transform camera)
    {
        var background=Draw("Sky","sky",Vector3.zero,new Vector3(7,2,1),-20);
        background.transform.SetParent(camera,false);
        background.transform.localPosition=new Vector3(0,0,15);
        var sun=Draw("Sun","sun",Vector3.zero,Vector3.one*1.05f,-18);
        sun.transform.SetParent(camera,false);
        sun.transform.localPosition=new Vector3(3.9f,2.25f,14);
        for(int i=0;i<5;i++)
        {
            var distant=Draw("Distant Cloud","cloud",Vector3.zero,Vector3.one*(.55f+.10f*(i%2)),-17);
            distant.transform.SetParent(camera,false);
            distant.transform.localPosition=new Vector3(-5.1f+i*2.7f,((i%3)-1)*2.1f+.6f,13);
            distant.GetComponent<SpriteRenderer>().color=new Color(1,1,1,.47f);
        }
        for(int i=0;i<2;i++)
        {
            var bird=Draw("Bird","bird",Vector3.zero,Vector3.one*.5f,-16);
            bird.transform.SetParent(camera,false);
            bird.transform.localPosition=new Vector3(-3.8f+i*1.4f,2.5f-i*.5f,12);
        }
    }

    static void Cloud(Vector2 top)
    {
        var root=new GameObject("Cloud Platform");
        root.layer=8;
        root.transform.position=top;
        var shape=root.AddComponent<BoxCollider2D>();
        shape.size=new Vector2(2.25f,.14f);
        shape.offset=new Vector2(0,-.07f);
        shape.usedByEffector=true;
        var effector=root.AddComponent<PlatformEffector2D>();
        effector.useOneWay=true;
        effector.surfaceArc=150;
        var visual=Draw("Cloud Visual","cloud",Vector3.zero,Vector3.one*.98f,1);
        visual.transform.SetParent(root.transform,false);
        visual.transform.localPosition=new Vector3(0,-.33f,0);
    }

    static Sprite Sprite(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/"+name+".png");

    static GameObject Draw(string name,string sprite,Vector3 position,Vector3 scale,int order)
    {
        var go=new GameObject(name);
        go.transform.position=position;
        go.transform.localScale=scale;
        var renderer=go.AddComponent<SpriteRenderer>();
        renderer.sprite=Sprite(sprite);
        renderer.sortingOrder=order;
        return go;
    }

    static AnimatorController AnimationController()
    {
        const string path=Generated+"Cat.controller";
        var existing=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if(existing!=null)return existing;
        var controller=AnimatorController.CreateAnimatorControllerAtPath(path);
        controller.AddParameter("Moving",AnimatorControllerParameterType.Bool);
        var idle=new AnimationClip{name="Idle"};
        AnimationUtility.SetObjectReferenceCurve(idle,new EditorCurveBinding{
            path="",type=typeof(SpriteRenderer),propertyName="m_Sprite"
        },new[]{new ObjectReferenceKeyframe{time=0,value=Sprite("cat_walk1")}});
        AssetDatabase.CreateAsset(idle,Generated+"Idle.anim");
        var walk=new AnimationClip{name="Walk",frameRate=8};
        var keys=new ObjectReferenceKeyframe[4];
        for(int i=0;i<4;i++)keys[i]=new ObjectReferenceKeyframe{
            time=i/8f,value=Sprite("cat_walk"+(i%3+1))
        };
        AnimationUtility.SetObjectReferenceCurve(walk,new EditorCurveBinding{
            path="",type=typeof(SpriteRenderer),propertyName="m_Sprite"
        },keys);
        var clipSettings=AnimationUtility.GetAnimationClipSettings(walk);
        clipSettings.loopTime=true;
        AnimationUtility.SetAnimationClipSettings(walk,clipSettings);
        AssetDatabase.CreateAsset(walk,Generated+"Walk.anim");
        var machine=controller.layers[0].stateMachine;
        var rest=machine.AddState("Idle");
        rest.motion=idle;
        machine.defaultState=rest;
        var walking=machine.AddState("Walk");
        walking.motion=walk;
        var start=rest.AddTransition(walking);
        start.hasExitTime=false;
        start.duration=0;
        start.AddCondition(AnimatorConditionMode.If,0,"Moving");
        var stop=walking.AddTransition(rest);
        stop.hasExitTime=false;
        stop.duration=0;
        stop.AddCondition(AnimatorConditionMode.IfNot,0,"Moving");
        return controller;
    }
}
