using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public sealed class EchoVoiceSetupUI : MonoBehaviour {
 public EchoVoiceSetupCore core;
 public TMP_Dropdown devices;
 public TMP_Text status, progress, transcript;
 public TMP_Text[] results;
 public Slider meter;
 public Button start, reset, back;
 string[] names;
 void Start(){
  names=core.Devices; devices.ClearOptions(); devices.AddOptions(new System.Collections.Generic.List<string>(names));
  devices.interactable=names.Length>0;
  devices.onValueChanged.AddListener(Select);
  reset.onClick.AddListener(()=>core.ResetTest());
  start.onClick.AddListener(()=>{if(core.SaveDevice()) status.text="DEVICE SAVED";});
  back.onClick.AddListener(()=>{core.StopListening(); gameObject.SetActive(false);});
  int index=Array.IndexOf(names,PlayerPrefs.GetString(EchoVoiceSetupCore.DeviceKey,""));
  if(names.Length>0){index=Mathf.Max(0,index); devices.SetValueWithoutNotify(index); Select(index);}
 }
 void Select(int i){if(i>=0&&i<names.Length)core.SelectDevice(names[i]);}
 void Update(){
  status.text=core.recognizer.enabled?core.recognizer.Status:core.Message;
  meter.value=core.recognizer.Volume; progress.text=core.Count+" / 5";
  transcript.text="Last recognized: "+core.recognizer.LastTranscript;
  for(int i=0;i<results.Length;i++){bool ok=core.Passed(EchoVoiceSetupCore.Words[i]);results[i].text=ok?"PASSED":"WAITING";results[i].color=ok?new Color32(128,216,165,255):new Color32(170,187,196,255);}
  start.interactable=core.Complete;
 }
 void OnDisable(){if(core)core.StopListening();}
}
