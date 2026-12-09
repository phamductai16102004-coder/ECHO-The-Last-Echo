using UnityEngine;
using UnityEngine.SceneManagement;
[DefaultExecutionOrder(1000)]
public sealed class EchoVoiceSetupNavigation : MonoBehaviour {
 public EchoVoiceSetupUI ui;
 void Start(){
  ui.start.onClick.RemoveAllListeners(); ui.back.onClick.RemoveAllListeners();
  ui.start.onClick.AddListener(Play); ui.back.onClick.AddListener(Back);
 }
 void Play(){if(!Application.CanStreamedLevelBeLoaded("Stage01_TheLastEcho")){Debug.LogError("Gameplay missing from Build Profiles");return;} if(ui.core.SaveDevice()) Load("Stage01_TheLastEcho");}
 void Back(){Load("00_MainMenu");}
 void Load(string scene){if(!Application.CanStreamedLevelBeLoaded(scene)){Debug.LogError("Scene missing: "+scene);return;}ui.core.StopListening();Time.timeScale=1;AudioListener.pause=false;SceneManager.LoadScene(scene);}
}
