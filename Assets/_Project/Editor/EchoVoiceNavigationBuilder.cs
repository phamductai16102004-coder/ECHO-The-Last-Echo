using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;
public static class EchoVoiceNavigationBuilder {
 [MenuItem("ECHO Tools/Voice Recognition/Preview Main Menu Integration")]
 static void Apply(){
 var s=SceneManager.GetActiveScene();
 if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||s.isDirty||string.IsNullOrEmpty(s.path)){EditorUtility.DisplayDialog("ECHO","Open one saved scene in Edit Mode.","OK");return;}
 var menu=Object.FindFirstObjectByType<MainMenuManager>();var ui=Object.FindFirstObjectByType<EchoVoiceSetupUI>();var rec=Object.FindFirstObjectByType<EchoGameplayRecognizer>(FindObjectsInactive.Include);
 string plan=null;TMP_Text label=null;
 if(s.name=="00_MainMenu"&&menu)plan="Set calibration scene to EchoVoiceSetup and enable required calibration.";
 if(s.name=="EchoVoiceSetup"&&ui&&ui.core&&ui.start&&ui.back&&!ui.GetComponent<EchoVoiceSetupNavigation>()&&ui.start.onClick.GetPersistentEventCount()==0&&ui.back.onClick.GetPersistentEventCount()==0){label=ui.start.GetComponentInChildren<TMP_Text>(true);if(label)plan="Add navigation and rename SAVE DEVICE to START GAME.";}
 if(s.name=="Stage01_TheLastEcho"&&rec&&!rec.enabled&&!rec.GetComponent<EchoSavedMicrophone>())plan="Add saved microphone selector before gameplay recognition starts.";
 if(plan==null){EditorUtility.DisplayDialog("ECHO","Scene or references invalid, already integrated, or recognizer not disabled.","OK");return;}
 if(!EditorUtility.DisplayDialog("Preview Main Menu Integration",plan+"\nNo deletion or automatic saving.","Apply","Cancel"))return;
 Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("ECHO V533");
 try{if(s.name=="00_MainMenu"){Undo.RecordObject(menu,"Voice setup route");menu.calibrationScene="EchoVoiceSetup";menu.requireVoiceCalibration=true;}
 else if(s.name=="EchoVoiceSetup"){var nav=Undo.AddComponent<EchoVoiceSetupNavigation>(ui.gameObject);nav.ui=ui;Undo.RecordObject(label,"Start label");label.text="START GAME";}
 else {var mic=Undo.AddComponent<EchoSavedMicrophone>(rec.gameObject);mic.recognizer=rec;}
 EditorSceneManager.MarkSceneDirty(s);Undo.CollapseUndoOperations(group);Debug.Log("[ECHO] V533 applied. Review and save manually.");}catch(System.Exception e){Undo.RevertAllDownToGroup(group);Debug.LogException(e);}
 }
}
