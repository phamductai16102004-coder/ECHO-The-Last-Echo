using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using System.Text;
public sealed class EchoSafeBuilderV4 : EditorWindow {
    AudioMixerGroup music, sfx;
    AudioClip bgm, ambience, hover, click;
    string report=""; Vector2 scroll;
    [MenuItem("ECHO Tools/Safe Builder/V4 - Audio")]
    static void Open() { GetWindow<EchoSafeBuilderV4>("ECHO Audio V4"); }
    GameObject[] Objects() => SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Select(t=>t.gameObject).ToArray();
    void OnGUI() {
        EditorGUILayout.HelpBox("Open one saved scene. Existing audio sources are never changed. Review all sources before adding music.",MessageType.Info);
        music=(AudioMixerGroup)EditorGUILayout.ObjectField("Music group",music,typeof(AudioMixerGroup),false);
        sfx=(AudioMixerGroup)EditorGUILayout.ObjectField("SFX group",sfx,typeof(AudioMixerGroup),false);
        bgm=(AudioClip)EditorGUILayout.ObjectField("BGM (optional)",bgm,typeof(AudioClip),false);
        ambience=(AudioClip)EditorGUILayout.ObjectField("Ambience (optional)",ambience,typeof(AudioClip),false);
        hover=(AudioClip)EditorGUILayout.ObjectField("Hover (optional)",hover,typeof(AudioClip),false);
        click=(AudioClip)EditorGUILayout.ObjectField("Click (optional)",click,typeof(AudioClip),false);
        if(GUILayout.Button("1. VALIDATE / PREVIEW")) Validate();
        if(GUILayout.Button("2. APPLY V4")) Apply();
        scroll=EditorGUILayout.BeginScrollView(scroll); EditorGUILayout.SelectableLabel(report,EditorStyles.wordWrappedLabel,GUILayout.MinHeight(450)); EditorGUILayout.EndScrollView();
    }
    bool Validate() {
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount!=1 || scene.isDirty || (scene.path!="Assets/_Project/Scenes/00_MainMenu.unity" && scene.path!="Assets/_Project/Scenes/Stage01_TheLastEcho.unity")) {report="BLOCKED: Open one correct saved scene in Edit Mode.";return false;}
        var objects=Objects(); var b=new StringBuilder(); bool ok=true;
        if(objects.Any(o=>o.name=="EchoV4AudioRoot" || o.GetComponent<EchoV4ButtonSound>())) {b.AppendLine("BLOCKED: V4 already exists.");ok=false;}
        if(!bgm && !ambience && !hover && !click) {b.AppendLine("BLOCKED: Select at least one clip.");ok=false;}
        if((bgm || ambience) && (!music || music.name!="Music")) {b.AppendLine("BLOCKED: Select Music mixer group.");ok=false;}
        if((hover || click) && (!sfx || sfx.name!="SFX")) {b.AppendLine("BLOCKED: Select SFX mixer group.");ok=false;}
        foreach(var a in objects.SelectMany(o=>o.GetComponents<AudioSource>())) {
            b.AppendLine(a.gameObject.name+" | "+(a.clip?a.clip.name:"no clip")+" | "+(a.outputAudioMixerGroup?a.outputAudioMixerGroup.name:"NO MIXER")+" | loop="+a.loop+" | autoplay="+a.playOnAwake);
            if((bgm || ambience) && a.clip && a.loop) {b.AppendLine("BLOCKED: Existing looping source; inspect before adding music.");ok=false;}
        }
        b.AppendLine("New root + selected audio sources; button components: "+((hover||click)?objects.Count(o=>o.GetComponent<Button>()):0));
        report=(ok?"PASS":"BLOCKED")+"\n"+b; return ok;
    }
    void Apply() {
        if(!Validate() || !EditorUtility.DisplayDialog("ECHO V4", "Add selected audio sources and button sound components? No automatic save.","Apply","Cancel")) return;
        var objects=Objects(); Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("ECHO V4 Audio");
        try {
            var root=new GameObject("EchoV4AudioRoot"); Undo.RegisterCreatedObjectUndo(root,"Audio root");
            if(bgm) AddSource(root,"BGM",bgm,music,.55f,true);
            if(ambience) AddSource(root,"Ambience",ambience,music,.25f,true);
            if(hover || click) {
                var source=AddSource(root,"UI SFX",null,sfx,.65f,false);
                foreach(var o in objects.Where(o=>o.GetComponent<Button>())) {var sound=Undo.AddComponent<EchoV4ButtonSound>(o); Undo.RecordObject(sound,"Configure UI sound"); sound.source=source;sound.hover=hover;sound.click=click; EditorUtility.SetDirty(sound); PrefabUtility.RecordPrefabInstancePropertyModifications(sound);}
            }
            Undo.CollapseUndoOperations(group); EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene()); report="CREATED. Scene not saved. Test before saving.";
        } catch(System.Exception ex) {Undo.RevertAllDownToGroup(group);report="FAILED; attempted Undo: "+ex.Message;}
    }
    AudioSource AddSource(GameObject root,string label,AudioClip clip,AudioMixerGroup mixer,float volume,bool loop) {
        var o=new GameObject(label); Undo.RegisterCreatedObjectUndo(o,label); Undo.SetTransformParent(o.transform,root.transform,label);
        var a=Undo.AddComponent<AudioSource>(o); a.clip=clip;a.outputAudioMixerGroup=mixer;a.volume=volume;a.loop=loop;a.playOnAwake=loop;a.spatialBlend=0;a.ignoreListenerPause=true;return a;
    }
}
