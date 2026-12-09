using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public sealed class EchoSafeBuilderV3 : EditorWindow
{
    const string Menu="Assets/_Project/Scenes/00_MainMenu.unity", Game="Assets/_Project/Scenes/Stage01_TheLastEcho.unity";
    string report="Open both scenes additively, save existing work, then Preview.";
    bool ready;
    [MenuItem("ECHO Tools/Safe Builder/V3 - Menu Integration")]
    static void Open()=>GetWindow<EchoSafeBuilderV3>("ECHO V3");
    void OnGUI(){
        EditorGUILayout.HelpBox("Adds copies of UI and a bridge. Changes only V2 UI and empty MainMenuManager help reference. No asset writes or scene save.",MessageType.Info);
        if(GUILayout.Button("1. VALIDATE / PREVIEW")){try{Check();ready=true;report="PASS\nCopy SettingsPanel into V2 help container; copy HelpCard into MainMenuCanvas; wire new Back buttons; enable V2 Settings button; compact V2 card; assign empty howToPlayPanel. No original settings changes.";}catch(Exception e){ready=false;report="BLOCKED: "+e.Message;}}
        using(new EditorGUI.DisabledScope(!ready)) if(GUILayout.Button("2. APPLY V3")) Apply();
        EditorGUILayout.TextArea(report,GUILayout.ExpandHeight(true));
    }
    static void Need(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    static GameObject[] Objects(Scene s)=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Select(t=>t.gameObject).ToArray();
    static GameObject One(GameObject[] a,string n){var x=a.Where(g=>g.name==n).ToArray();Need(x.Length==1,"Expected one "+n+", found "+x.Length);return x[0];}
    static T Comp<T>(GameObject g) where T:Component {var c=g.GetComponent<T>();Need(c!=null,"Missing "+typeof(T).Name+" on "+g.name);return c;}
    static GameObject Child(GameObject g,string n)=>One(g.GetComponentsInChildren<Transform>(true).Select(t=>t.gameObject).ToArray(),n);
    static readonly string[] Names={"Button_Resume","Button_Settings","Button_HowToPlay","Button_Recalibrate","Button_Restart","Button_MainMenu"};
    Scene ms,gs; GameObject settings,mainCanvas,helpCard,card; EchoSafePauseController ctrl; MainMenuManager manager; Button settingButton;
    void Check(){
        Need(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&PrefabStageUtility.GetCurrentPrefabStage()==null,"Edit Mode only.");
        ms=SceneManager.GetSceneByPath(Menu);gs=SceneManager.GetSceneByPath(Game);
        Need(SceneManager.sceneCount==2&&ms.IsValid()&&gs.IsValid()&&ms.isLoaded&&gs.isLoaded,"Open exactly the two required scenes additively.");
        Need(!ms.isDirty&&!gs.isDirty,"Save existing changes manually first.");
        var m=Objects(ms);var g=Objects(gs);
        Need(!m.Concat(g).Any(x=>x.name=="EchoV3SettingsPanel"||x.name=="EchoV3MainHelpPanel"||x.GetComponent<EchoMenuBridgeV3>()),"V3 already exists; no overwrite.");
        mainCanvas=One(m,"MainMenuCanvas"); settings=One(m,"SettingsPanel");
        manager=Comp<MainMenuManager>(One(m,"MainMenuManager"));
        Need(manager.howToPlayPanel==null,"Main menu help reference already assigned.");
        ctrl=Comp<EchoSafePauseController>(One(g,"EchoSafePauseRoot"));
        Need(ctrl.pausePanel&&ctrl.helpPanel&&ctrl.victoryPanel,"V2 references missing.");
        card=Child(ctrl.pausePanel,"PauseCard");helpCard=Child(ctrl.helpPanel,"HelpCard");
        foreach(var n in Names)Comp<Button>(Child(card,n));
        settingButton=Comp<Button>(Child(card,"Button_Settings"));
        Need(settingButton.onClick.GetPersistentEventCount()==0&&!settingButton.interactable,"V2 Settings already modified.");
        Comp<Button>(Child(settings,"Button_Back"));Comp<Button>(Child(helpCard,"Button_Back"));
        Need(settings.GetComponent<SettingsUI>()!=null,"SettingsUI missing.");
        Need(!PrefabUtility.IsPartOfImmutablePrefab(mainCanvas)&&!PrefabUtility.IsPartOfImmutablePrefab(card),"Immutable prefab.");
    }
    static GameObject Copy(GameObject source,Transform parent,string name){
        var copy=UnityEngine.Object.Instantiate(source);Undo.RegisterCreatedObjectUndo(copy,"Copy UI");
        SceneManager.MoveGameObjectToScene(copy,parent.gameObject.scene);Undo.SetTransformParent(copy.transform,parent,"Parent UI");
        copy.name=name;var r=(RectTransform)copy.transform;var s=(RectTransform)source.transform;
        r.localScale=s.localScale;r.localRotation=s.localRotation;r.anchorMin=s.anchorMin;r.anchorMax=s.anchorMax;r.pivot=s.pivot;r.sizeDelta=s.sizeDelta;r.anchoredPosition3D=s.anchoredPosition3D;return copy;
    }
    static void Wire(Button b,UnityEngine.Events.UnityAction action){Undo.RecordObject(b,"Wire button");b.onClick=new Button.ButtonClickedEvent();UnityEventTools.AddPersistentListener(b.onClick,action);b.interactable=true;}
    static void Place(GameObject g,float y,float h){var r=Comp<RectTransform>(g);Undo.RecordObject(r,"Layout");r.anchoredPosition=new Vector2(0,y);r.sizeDelta=new Vector2(r.sizeDelta.x,h);}
    void Apply(){ready=false;try{Check();}catch(Exception e){report="BLOCKED: "+e.Message;return;}
        if(!EditorUtility.DisplayDialog("ECHO V3","Apply the preview to both open scenes? No automatic save.","Apply","Cancel"))return;
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("ECHO V3 integration");
        try{
            var mainHelp=Copy(ctrl.helpPanel,mainCanvas.transform,"EchoV3MainHelpPanel");
            var bridge=Undo.AddComponent<EchoMenuBridgeV3>(ctrl.gameObject);
            var copy=Copy(settings,ctrl.helpPanel.transform,"EchoV3SettingsPanel");copy.SetActive(false);
            bridge.controller=ctrl;bridge.settingsPanel=copy;bridge.helpCard=helpCard;bridge.pauseCard=Comp<RectTransform>(card);bridge.settingsButton=settingButton;
            bridge.menuButtons=Names.Select(n=>Comp<RectTransform>(Child(card,n))).ToArray();
            Wire(Comp<Button>(Child(copy,"Button_Back")),bridge.Back);
            Wire(settingButton,bridge.OpenSettings);
            var label=settingButton.GetComponentInChildren<TMP_Text>(true);Undo.RecordObject(label,"Settings label");label.text="SETTINGS";
            Place(card,0,880);Place(Child(card,"Title"),350,80);Place(Child(card,"Subtitle"),280,50);Place(Child(card,"Footer"),-380,45);
            for(int i=0;i<bridge.menuButtons.Length;i++)Place(bridge.menuButtons[i].gameObject,180-i*86,72);
            Wire(Comp<Button>(Child(Child(mainHelp,"HelpCard"),"Button_Back")),manager.ShowMainPanel);
            mainHelp.SetActive(false);
            Undo.RecordObject(manager,"Assign help panel");manager.howToPlayPanel=mainHelp;
            EditorUtility.SetDirty(manager);EditorUtility.SetDirty(bridge);
            EditorSceneManager.MarkSceneDirty(ms);EditorSceneManager.MarkSceneDirty(gs);Undo.CollapseUndoOperations(group);
            report="CREATED. Both scenes unsaved. Inspect and test separately after saving. Ctrl+Z before other edits to undo.";
        }catch(Exception e){Undo.RevertAllDownToGroup(group);report="FAILED; attempted Undo rollback. Inspect both scenes.\n"+e;}
    }
}
