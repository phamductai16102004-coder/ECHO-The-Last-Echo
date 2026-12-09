using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;
public static class EchoRecalibrateBuilder {
 const string Source="Assets/_Project/Scenes/EchoVoiceSetup.unity";
 [MenuItem("ECHO Tools/Voice Recognition/Preview Recalibrate Integration")]
 static void Build(){
 var scene=SceneManager.GetActiveScene();
 if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||scene.name!="Stage01_TheLastEcho"||scene.isDirty){EditorUtility.DisplayDialog("ECHO","Open only saved Stage01_TheLastEcho in Edit Mode.","OK");return;}
 var pause=Object.FindFirstObjectByType<EchoSafePauseController>();var gameplay=Object.FindFirstObjectByType<EchoGameplayVoiceController>();
 if(!pause||!gameplay||!gameplay.recognizer||!pause.recalibrateButton||!pause.recalibrateButton.GetComponent<Button>()||pause.recalibrateButton.GetComponent<Button>().onClick.GetPersistentEventCount()!=0||Object.FindFirstObjectByType<EchoRecalibrateOverlay>(FindObjectsInactive.Include)||!AssetDatabase.LoadAssetAtPath<SceneAsset>(Source)){EditorUtility.DisplayDialog("ECHO","Missing references, existing integration or Recalibrate button already wired.","OK");return;}
 if(!EditorUtility.DisplayDialog("Preview Recalibrate","Copy Voice Setup UI and core into an inactive gameplay overlay. Wire Recalibrate at runtime. No source scene edits, deletion or automatic saving.","Apply","Cancel"))return;
 Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("ECHO Recalibrate");Scene source=default;
 try{
 source=EditorSceneManager.OpenScene(Source,OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);
 EchoVoiceSetupUI original=null;foreach(var root in source.GetRootGameObjects()){var u=root.GetComponentInChildren<EchoVoiceSetupUI>(true);if(u)original=u;}
 if(!original||!original.core||!original.core.recognizer||!original.start||!original.back||!original.reset||!original.devices||!original.meter||!original.status||!original.progress||!original.transcript||original.results==null||original.results.Length!=5)throw new System.Exception("Invalid source UI");
 if(original.start.onClick.GetPersistentEventCount()!=0||original.back.onClick.GetPersistentEventCount()!=0||original.reset.onClick.GetPersistentEventCount()!=0||original.devices.onValueChanged.GetPersistentEventCount()!=0)throw new System.Exception("Source UI has persistent callbacks");
 var holder=new GameObject("EchoRecalibrateRoot");Undo.RegisterCreatedObjectUndo(holder,"Recalibrate root");
 var overlay=new GameObject("RecalibrateOverlay");overlay.transform.SetParent(holder.transform,false);overlay.SetActive(false);
 var core=Object.Instantiate(original.core.gameObject,overlay.transform);core.name="RecalibrateCore";
 var c=core.GetComponent<EchoVoiceSetupCore>();if(!c||!c.recognizer||c.recognizer.gameObject!=core)throw new System.Exception("Unexpected core structure");
 c.recognizer.enabled=false;c.recognizer.fastRecognition=false;
 var preview=core.GetComponent<EchoVoiceSetupPreview>();if(preview)preview.enabled=false;
 var canvas=Object.Instantiate(original.gameObject,overlay.transform);canvas.name="RecalibrateCanvas";
 var ui=canvas.GetComponent<EchoVoiceSetupUI>();ui.enabled=false;ui.core=c;
 var nav=canvas.GetComponent<EchoVoiceSetupNavigation>();if(nav)nav.enabled=false;
 canvas.GetComponent<Canvas>().sortingOrder=100;
 ui.start.GetComponentInChildren<TMP_Text>(true).text="APPLY SETTINGS";ui.back.GetComponentInChildren<TMP_Text>(true).text="CANCEL";
 var title=canvas.transform.Find("Card/Title");if(title)title.GetComponent<TMP_Text>().text="E C H O / RECALIBRATE";
 var bridge=holder.AddComponent<EchoRecalibrateOverlay>();bridge.pause=pause;bridge.gameplay=gameplay;bridge.ui=ui;bridge.overlay=overlay;
 EditorSceneManager.CloseScene(source,true);SceneManager.SetActiveScene(scene);EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);Selection.activeGameObject=holder;
 }catch(System.Exception e){if(source.IsValid()&&source.isLoaded)EditorSceneManager.CloseScene(source,true);Undo.RevertAllDownToGroup(group);Debug.LogException(e);}
 }
}
