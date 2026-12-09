using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
public static class EchoVoiceSetupCoreBuilder {
    [MenuItem("ECHO Tools/Voice Recognition/Preview Voice Setup Core")]
    static void Build() {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty) { EditorUtility.DisplayDialog("ECHO","Use Edit Mode with one saved, clean scene.","OK"); return; }
        if(!Directory.Exists(Path.Combine(Application.streamingAssetsPath,"VoskModels","vosk-model-small-en-us-0.15"))) { EditorUtility.DisplayDialog("ECHO","Vosk model missing.","OK"); return; }
        if(!EditorUtility.DisplayDialog("Preview Voice Setup Core","Create a NEW unsaved additive scene with a test root, recognizer (disabled), filter, setup core and temporary test UI. No existing scene or asset will be modified. Save manually under a new name.","Create","Cancel")) return;
        var old=SceneManager.GetActiveScene(); var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive); SceneManager.SetActiveScene(scene);
        try {
            var root=new GameObject("EchoVoiceSetupCoreRoot"); Undo.RegisterCreatedObjectUndo(root,"Create Voice Setup Core"); root.SetActive(false);
            var filter=Undo.AddComponent<EchoVoiceCommandFilter>(root); filter.minimumConfidence=.65f; filter.cooldown=.8f;
            var rec=Undo.AddComponent<EchoGameplayRecognizer>(root); rec.enabled=false;
            var core=Undo.AddComponent<EchoVoiceSetupCore>(root); core.recognizer=rec;
            var ui=Undo.AddComponent<EchoVoiceSetupPreview>(root); ui.core=core; root.SetActive(true);
            var camera=new GameObject("Voice Setup Camera"); Undo.RegisterCreatedObjectUndo(camera,"Create Setup Camera"); var cam=Undo.AddComponent<Camera>(camera); cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=new Color(.05f,.09f,.13f); cam.cullingMask=0;
            EditorSceneManager.MarkSceneDirty(scene); Selection.activeGameObject=root;
        } catch(System.Exception e) { EditorSceneManager.CloseScene(scene,true); SceneManager.SetActiveScene(old); Debug.LogException(e); }
    }
}
