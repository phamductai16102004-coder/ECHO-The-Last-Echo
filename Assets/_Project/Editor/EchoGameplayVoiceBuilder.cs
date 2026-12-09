using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class EchoGameplayVoiceBuilder {
    static T One<T>() where T:MonoBehaviour {var a=Object.FindObjectsByType<T>(FindObjectsInactive.Include,FindObjectsSortMode.None);return a.Length==1?a[0]:null;}
    [MenuItem("ECHO Tools/Voice Recognition/Preview Gameplay Integration")]
    static void Build(){
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount!=1 || scene.name!="Stage01_TheLastEcho" || scene.isDirty){Debug.LogError("Open only saved Stage01_TheLastEcho in Edit Mode.");return;}
        var a=One<PlayerAttack>();var b=One<PlayerBreath>();var c=One<PlayerClap>();var e=One<PlayerEcho>();var m=One<PlayerMovement>();var h=One<PlayerHealth>();var p=One<EchoSafePauseController>();var mic=One<MicrophoneInput>();var sound=One<SoundDetector>();var old=One<EchoVoiceDetector>();
        if(!a||!b||!c||!e||!m||!h||!p||!p.victoryPanel||!mic||!sound||!old||!m.groundCheck||!m.GetComponent<Rigidbody2D>()||!b.spriteRenderer||b.pushableLayer.value==0||One<EchoGameplayVoiceController>()||Object.FindObjectsByType<EchoGameplayRecognizer>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length>0||GameObject.Find("EchoGameplayVoiceRoot")){Debug.LogError("Validation failed: missing/duplicate components or references. No changes made.");return;}
        if(!EditorUtility.DisplayDialog("ECHO Gameplay Preview","Create EchoGameplayVoiceRoot with filter, recognizer and controller. Disable old MicrophoneInput, SoundDetector and EchoVoiceDetector in this scene only. No files overwritten; no scene saved. Undo supported.","Apply","Cancel"))return;
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("ECHO V5.2.3");
        try{
            var root=new GameObject("EchoGameplayVoiceRoot");Undo.RegisterCreatedObjectUndo(root,"Create voice root");
            Undo.AddComponent<EchoVoiceCommandFilter>(root);var r=Undo.AddComponent<EchoGameplayRecognizer>(root);r.enabled=false;
            var v=Undo.AddComponent<EchoGameplayVoiceController>(root);v.recognizer=r;v.attack=a;v.breath=b;v.help=c;v.open=e;v.movement=m;v.health=h;v.victoryPanel=p.victoryPanel;
            foreach(var x in new MonoBehaviour[]{mic,sound,old}){Undo.RecordObject(x,"Disable legacy voice");x.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(x);}
            EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);Selection.activeGameObject=root;Debug.Log("[ECHO] Integration applied. Review and save manually.");
        }catch(System.Exception ex){Undo.RevertAllDownToGroup(group);Debug.LogException(ex);}
    }
}
