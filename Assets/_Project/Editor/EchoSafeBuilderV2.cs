using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public sealed class EchoSafeBuilderV2 : EditorWindow
{
    const string Target="Assets/_Project/Scenes/Stage01_TheLastEcho.unity";
    const string Menu="Assets/_Project/Scenes/00_MainMenu.unity";
    string report="Press VALIDATE first.";
    bool previewed;
    Vector2 scroll;
    static readonly Color Gold=new Color32(232,205,150,255), Dark=new Color32(25,45,57,255);
    [MenuItem("ECHO Tools/Safe Builder/V2 - Pause Menu")]
    static void Open()=>GetWindow<EchoSafeBuilderV2>("ECHO Safe Builder V2");
    void OnGUI(){
        EditorGUILayout.LabelField("ECHO SAFE BUILDER V2",EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("No deletion, asset overwrite, prefab apply or automatic scene save. Open the official gameplay scene in Edit Mode.",MessageType.Info);
        if(GUILayout.Button("1. VALIDATE")){previewed=false; Validate(out _,out _,out _,out report);}
        if(GUILayout.Button("2. PREVIEW CHANGES")){
            previewed=Validate(out _,out _,out _,out report);
            if(previewed) report+="\n\nADD under GameplayCanvas: EchoSafePauseRoot (controller), PausePanel, EchoPauseHelpPanel, text and buttons.\nRead references to Player and VictoryPanel.\nSettings and Recalibrate disabled pending integration.\nNo existing objects or assets overwritten. Scene remains unsaved.";
        }
        using(new EditorGUI.DisabledScope(!previewed)) if(GUILayout.Button("3. CREATE PAUSE MENU")) Build();
        if(GUILayout.Button("COPY REPORT")) EditorGUIUtility.systemCopyBuffer=report;
        scroll=EditorGUILayout.BeginScrollView(scroll); EditorGUILayout.TextArea(report,GUILayout.ExpandHeight(true)); EditorGUILayout.EndScrollView();
    }
    bool Validate(out Canvas canvas,out GameObject victory,out MonoBehaviour[] inputs,out string result){
        canvas=null; victory=null; inputs=null;
        var errors=new List<string>(); var notes=new List<string>();
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) errors.Add("Exit Play Mode / wait for compile.");
        if(scene.path!=Target || SceneManager.sceneCount!=1 || PrefabStageUtility.GetCurrentPrefabStage()!=null) errors.Add("Open only the official gameplay scene, outside Prefab Mode.");
        if(scene.isDirty) errors.Add("Scene has unsaved changes. Review and save manually first.");
        var objects=scene.IsValid() && scene.isLoaded ? scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).Select(x=>x.gameObject).ToArray() : Array.Empty<GameObject>();
        GameObject Unique(string name){var a=objects.Where(x=>x.name==name).ToArray(); if(a.Length!=1){errors.Add(name+": expected exactly one, found "+a.Length);return null;}return a[0];}
        var c=Unique("GameplayCanvas"); if(c) canvas=c.GetComponent<Canvas>();
        if(!canvas || !canvas.isActiveAndEnabled || canvas.renderMode!=RenderMode.ScreenSpaceOverlay) errors.Add("Expected active overlay GameplayCanvas.");
        if(c && PrefabUtility.IsPartOfImmutablePrefab(c)) errors.Add("Canvas is immutable.");
        victory=Unique("VictoryPanel"); if(victory && (!c || !victory.transform.IsChildOf(c.transform))) errors.Add("VictoryPanel must belong to GameplayCanvas.");
        var p=Unique("Player"); var list=new List<MonoBehaviour>();
        foreach(var n in new[]{"PlayerMovement","PlayerAttack","PlayerBreath","PlayerClap","PlayerEcho"}){
            var matches=p ? p.GetComponents<MonoBehaviour>().Where(x=>x && x.GetType().Name==n).ToArray():Array.Empty<MonoBehaviour>();
            if(matches.Length!=1) errors.Add("Player: expected one "+n); else list.Add(matches[0]);
        }
        inputs=list.ToArray();
        if(objects.Any(x=>new[]{"PausePanel","EchoSafePauseRoot","EchoPauseHelpPanel","PauseManager"}.Contains(x.name) || x.GetComponent<EchoSafePauseController>() || x.GetComponents<MonoBehaviour>().Any(m=>m && m.GetType().Name=="PauseManager"))) errors.Add("Existing pause system detected; no overwrite.");
        int missing=objects.Sum(x=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(x)); if(missing>0) errors.Add("Missing scripts: "+missing);
        if(objects.Count(x=>x.activeInHierarchy && x.GetComponent<EventSystem>())!=1) errors.Add("Expected one active EventSystem.");
        if(!TMP_Settings.defaultFontAsset) errors.Add("TMP default font missing.");
        foreach(var path in new[]{Target,Menu}) if(!EditorBuildSettings.scenes.Any(s=>s.enabled && s.path==path)) errors.Add("Not enabled in Editor Build Settings: "+path);
        notes.Add("Scene: "+scene.path+"\nObjects: "+objects.Length+"\nMissing scripts: "+missing+"\nInput references: "+inputs.Length+"/5");
        notes.Add("Active Build Profile overrides, runtime behavior and optional references require manual verification.");
        result=(errors.Count==0?"PASS - structural preflight":"BLOCKED\n"+string.Join("\n",errors))+"\n"+string.Join("\n",notes); return errors.Count==0;
    }
    void Build(){
        previewed=false;
        if(!Validate(out var canvas,out var victory,out var inputs,out report)) return;
        if(!EditorUtility.DisplayDialog("Confirm additive changes","Create new pause UI under GameplayCanvas? Existing assets are not overwritten. Scene will not be saved.","Create","Cancel"))return;
        Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("ECHO Create Pause Menu");
        try{
            var root=Rect("EchoSafePauseRoot",canvas.transform); Stretch(root);
            var controller=Undo.AddComponent<EchoSafePauseController>(root.gameObject);
            var panel=Rect("PausePanel",root); Stretch(panel); Image(panel,new Color32(7,16,25,210));
            var card=Rect("PauseCard",panel); Place(card,0,0,760,960); Image(card,Dark);
            Label("Title",card,"PAUSED",0,390,700,90,64);
            Label("Subtitle",card,"ECHO - THE LAST ECHO",0,315,700,50,28);
            Button("Button_Resume",card,"RESUME",220,controller.Resume);
            Button("Button_Settings",card,"SETTINGS (COMING SOON)",110,null);
            Button("Button_HowToPlay",card,"HOW TO PLAY",0,controller.Help);
            var mic=Button("Button_Recalibrate",card,"RECALIBRATE MIC (COMING SOON)",-110,null);
            Button("Button_Restart",card,"RESTART LEVEL",-220,controller.Restart);
            Button("Button_MainMenu",card,"MAIN MENU",-330,controller.MainMenu);
            Label("Footer",card,"Press ESC to resume",0,-430,700,45,25);
            var help=Rect("EchoPauseHelpPanel",root); Stretch(help); Image(help,new Color32(7,16,25,240));
            var hc=Rect("HelpCard",help); Place(hc,0,0,1300,920); Image(hc,Dark);
            Label("Title",hc,"HOW TO PLAY",0,350,1200,100,60);
            Label("Common",hc,"A / D or arrows: Move    SPACE: Jump    ESC: Pause",0,245,1200,80,32);
            Label("Voice",hc,"VOICE MODE\n\nShout - Attack\nLong breath - Push\nSay ECHO - Activate\nClap - Reveal hints",-310,-15,580,420,36);
            Label("Keyboard",hc,"KEYBOARD MODE\n\nF - Attack\nG (hold) - Push\nJ - Activate\nH - Reveal hints",310,-15,580,420,36);
            Button("Button_Back",hc,"BACK",-360,controller.Back);
            controller.pausePanel=panel.gameObject; controller.helpPanel=help.gameObject; controller.victoryPanel=victory; controller.inputScripts=inputs; controller.recalibrateButton=mic.gameObject;
            panel.gameObject.SetActive(false); help.gameObject.SetActive(false);
            EditorUtility.SetDirty(controller); EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
            Undo.CollapseUndoOperations(group); report="CREATED - Pause UI and controller. Scene NOT saved. Test before saving. Ctrl+Z can undo the creation.";
        }catch(Exception ex){Undo.RevertAllDownToGroup(group); report="FAILED - attempted Undo rollback. Inspect scene before saving.\n"+ex;}
    }
    static RectTransform Rect(string name,Transform parent){var g=new GameObject(name,typeof(RectTransform)); Undo.RegisterCreatedObjectUndo(g,"Create "+name); Undo.SetTransformParent(g.transform,parent,"Parent "+name); var r=(RectTransform)g.transform;r.localScale=Vector3.one;r.localRotation=Quaternion.identity;return r;}
    static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;}
    static void Place(RectTransform r,float x,float y,float w,float h){r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x,y);}
    static Image Image(RectTransform r,Color color){var im=Undo.AddComponent<Image>(r.gameObject);im.color=color;return im;}
    static void Label(string name,Transform parent,string text,float x,float y,float w,float h,float size){var r=Rect(name,parent);Place(r,x,y,w,h);var t=Undo.AddComponent<TextMeshProUGUI>(r.gameObject);t.font=TMP_Settings.defaultFontAsset;t.text=text;t.fontSize=size;t.color=Gold;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;}
    static Button Button(string name,Transform parent,string text,float y,UnityAction action){var r=Rect(name,parent);Place(r,0,y,620,85);var im=Image(r,new Color32(41,64,77,255));var b=Undo.AddComponent<Button>(r.gameObject);b.targetGraphic=im;b.interactable=action!=null;if(action!=null)UnityEventTools.AddPersistentListener(b.onClick,action);Label("Label",r,text,0,0,600,80,30);return b;}
}
