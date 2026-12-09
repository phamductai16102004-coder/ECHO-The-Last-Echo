using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class EchoVoiceLabBuilder {
    [MenuItem("ECHO Tools/Voice Recognition/Preview and Create Lab")]
    static void Create(){
        if(EditorApplication.isPlayingOrWillChangePlaymode) return;
        for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty){ EditorUtility.DisplayDialog("ECHO","Save existing scene changes manually first.","OK"); return; }
        if(!EditorUtility.DisplayDialog("ECHO Voice Lab Preview","Create an empty additive unsaved scene with a camera and three new voice lab components. No existing scene or asset is edited. Save the new scene manually as EchoVoiceLab.unity.","Create","Cancel")) return;
        Scene previous=SceneManager.GetActiveScene(); Scene lab=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.SetActiveScene(lab); Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("Create ECHO Voice Lab");
        try { var root=new GameObject("EchoVoiceLabRoot"); Undo.RegisterCreatedObjectUndo(root,"Create lab root"); Undo.AddComponent<EchoVoiceCommandFilter>(root); Undo.AddComponent<EchoVoiceRecognizer>(root); Undo.AddComponent<EchoVoiceLabMonitor>(root); var cam=new GameObject("Lab Camera"); Undo.RegisterCreatedObjectUndo(cam,"Create lab camera"); var camera=Undo.AddComponent<Camera>(cam); camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.06f,.11f,.15f); cam.transform.position=new Vector3(0,0,-10); Undo.CollapseUndoOperations(group); EditorSceneManager.MarkSceneDirty(lab); Debug.Log("[ECHO] Lab created. Save as EchoVoiceLab.unity, then open that scene alone before Play."); }
        catch(System.Exception e){ Undo.RevertAllDownToGroup(group); SceneManager.SetActiveScene(previous); EditorSceneManager.CloseScene(lab,true); Debug.LogException(e); }
    }
}
