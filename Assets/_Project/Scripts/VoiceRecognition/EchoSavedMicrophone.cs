using UnityEngine;
[DefaultExecutionOrder(-900)]
public sealed class EchoSavedMicrophone : MonoBehaviour {
 public EchoGameplayRecognizer recognizer;
 void Awake(){string saved=PlayerPrefs.GetString(EchoVoiceSetupCore.DeviceKey,"");if(System.Array.IndexOf(Microphone.devices,saved)>=0)recognizer.microphoneDevice=saved;else recognizer.microphoneDevice="";}
}
