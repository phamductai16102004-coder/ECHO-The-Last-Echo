using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class EchoGameplayHUDBuilder
{
    static readonly Color32 Panel = new Color32(11,20,28,235), Gold = new Color32(232,205,150,255), Cyan = new Color32(114,223,245,255);
    [MenuItem("ECHO Tools/Voice Recognition/Preview Gameplay HUD")]
    static void Build()
    {
        var scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount != 1 || scene.name != "Stage01_TheLastEcho" || scene.isDirty || string.IsNullOrEmpty(scene.path)) { EditorUtility.DisplayDialog("ECHO HUD", "Open only saved Stage01_TheLastEcho in Edit Mode.", "OK"); return; }
        var roots = scene.GetRootGameObjects();
        var canvas = roots.SelectMany(x=>x.GetComponentsInChildren<Canvas>(true)).Where(x=>x.name=="GameplayCanvas").ToArray();
        var controllers = roots.SelectMany(x=>x.GetComponentsInChildren<EchoGameplayVoiceController>(true)).ToArray();
        var pauses = roots.SelectMany(x=>x.GetComponentsInChildren<EchoSafePauseController>(true)).ToArray();
        if (canvas.Length!=1 || controllers.Length!=1 || pauses.Length!=1 || !controllers[0].recognizer || !pauses[0].pausePanel || !pauses[0].helpPanel || !pauses[0].victoryPanel || roots.Any(x=>x.GetComponentsInChildren<EchoGameplayHUD>(true).Length>0) || canvas[0].transform.Find("EchoGameplayHUD") || !TMP_Settings.defaultFontAsset) { EditorUtility.DisplayDialog("ECHO HUD", "Missing/duplicate references, HUD already exists, or TMP default font missing. No changes made.", "OK"); return; }
        if (!EditorUtility.DisplayDialog("Preview Gameplay HUD", "Create one HUD under GameplayCanvas. Read existing voice and pause references. No deletion, script replacement or automatic save. Old OnGUI remains until manually hidden.", "Apply", "Cancel")) return;
        Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("Create ECHO Gameplay HUD");
        try {
            var root=Rect("EchoGameplayHUD",canvas[0].transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero); root.SetAsFirstSibling();
            var hud=Undo.AddComponent<EchoGameplayHUD>(root.gameObject);
            hud.controller=controllers[0]; hud.recognizer=controllers[0].recognizer; hud.pause=pauses[0];
            var content=Rect("Content",root,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero); hud.content=content.gameObject;
            var mode=Rect("ModePanel",content,Vector2.one,Vector2.one,new Vector2(-24,-24),new Vector2(480,190)); mode.pivot=Vector2.one; mode.anchoredPosition=new Vector2(-24,-24); Background(mode,Panel); hud.modePanel=mode;
            hud.modeText=Text("ModeText",mode,"VOICE MODE",new Vector2(0,-30),new Vector2(440,45),30,Cyan);
            var voice=Rect("VoicePanel",mode,new Vector2(.5f,1),new Vector2(.5f,1),Vector2.zero,Vector2.zero); hud.voicePanel=voice.gameObject;
            hud.statusText=Text("MicrophoneStatus",voice,"IDLE",new Vector2(0,-77),new Vector2(440,35),24,Gold);
            var track=Rect("VolumeTrack",voice,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-111),new Vector2(430,12)); Background(track,new Color32(52,70,80,255));
            var fill=Rect("VolumeMeter",track,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero); hud.meter=Background(fill,Cyan); hud.meter.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"); hud.meter.type=Image.Type.Filled; hud.meter.fillMethod=Image.FillMethod.Horizontal; hud.meter.fillAmount=0;
            hud.lastText=Text("LastCommandText",voice,"LAST COMMAND: —",new Vector2(0,-151),new Vector2(440,40),25,Gold);
            var push=Rect("PushModePanel",content,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-52),new Vector2(420,58)); Background(push,Panel); Text("PushModeText",push,"PUSH MODE ACTIVE",new Vector2(0,-29),new Vector2(400,50),28,Cyan); hud.pushPanel=push.gameObject; push.gameObject.SetActive(false);
            var guide=Rect("ControlGuidePanel",content,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,35),new Vector2(1500,50)); Background(guide,Panel); hud.guideText=Text("ControlGuideText",guide,"A/D: MOVE   SPACE: JUMP   ESC: PAUSE",new Vector2(0,-25),new Vector2(1460,46),24,Gold);
            EditorUtility.SetDirty(hud); EditorSceneManager.MarkSceneDirty(scene); Undo.CollapseUndoOperations(group); Selection.activeGameObject=root.gameObject;
        } catch(System.Exception e) { Undo.RevertAllDownToGroup(group); Debug.LogException(e); }
    }
    static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 pos, Vector2 size) {
        var go=new GameObject(name,typeof(RectTransform)); Undo.RegisterCreatedObjectUndo(go,"Create "+name); var r=(RectTransform)go.transform; r.SetParent(parent,false); r.anchorMin=min; r.anchorMax=max; r.sizeDelta=size; r.anchoredPosition=pos; return r;
    }
    static Image Background(RectTransform r,Color c) { var i=Undo.AddComponent<Image>(r.gameObject); i.color=c; i.raycastTarget=false; return i; }
    static TMP_Text Text(string name,Transform parent,string value,Vector2 pos,Vector2 size,float font,Color color) { var r=Rect(name,parent,new Vector2(.5f,1),new Vector2(.5f,1),pos,size); var t=Undo.AddComponent<TextMeshProUGUI>(r.gameObject); t.font=TMP_Settings.defaultFontAsset; t.text=value; t.fontSize=font; t.enableAutoSizing=true; t.fontSizeMin=16; t.fontSizeMax=font; t.alignment=TextAlignmentOptions.Center; t.color=color; t.raycastTarget=false; return t; }
}
