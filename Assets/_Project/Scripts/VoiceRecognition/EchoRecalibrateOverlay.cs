using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public sealed class EchoRecalibrateOverlay : MonoBehaviour {
 public EchoSafePauseController pause;
 public EchoGameplayVoiceController gameplay;
 public EchoVoiceSetupUI ui;
 public GameObject overlay;
 string[] devices; bool opened, previousGameplay; string oldDevice;
 void Start(){pause.recalibrateButton.GetComponent<Button>().onClick.AddListener(Open);}
 public void Open(){
  if(opened || !GameModeManager.IsVoiceMode || Time.timeScale!=0 || !pause.pausePanel.activeInHierarchy)return;
  oldDevice=gameplay.recognizer.microphoneDevice; previousGameplay=gameplay.enabled;
  gameplay.enabled=false; gameplay.recognizer.enabled=false;
  pause.enabled=false; pause.pausePanel.SetActive(false); opened=true;
  overlay.SetActive(true);
  devices=ui.core.Devices; ui.devices.ClearOptions(); ui.devices.AddOptions(new System.Collections.Generic.List<string>(devices));
  ui.devices.interactable=devices.Length>0; ui.start.interactable=false;
  ui.devices.onValueChanged.RemoveListener(Select);ui.devices.onValueChanged.AddListener(Select);
  ui.start.onClick.RemoveListener(Apply);ui.start.onClick.AddListener(Apply);
  ui.back.onClick.RemoveListener(Cancel);ui.back.onClick.AddListener(Cancel);
  ui.reset.onClick.RemoveListener(ResetTest);ui.reset.onClick.AddListener(ResetTest);
  if(devices.Length>0){int i=Array.IndexOf(devices,oldDevice);if(i<0)i=0;ui.devices.SetValueWithoutNotify(i);Select(i);}
 }
 void Select(int i){if(i>=0&&i<devices.Length)ui.core.SelectDevice(devices[i]);}
 void ResetTest(){if(devices.Length>0)Select(ui.devices.value);}
 void Apply(){if(opened&&ui.core.SaveDevice()){gameplay.recognizer.microphoneDevice=ui.core.SelectedDevice;Close();}}
 void Cancel(){if(opened){gameplay.recognizer.microphoneDevice=oldDevice;Close();}}
 void Close(){ui.core.StopListening();overlay.SetActive(false);opened=false;gameplay.enabled=previousGameplay;pause.enabled=true;pause.Back();}
 void Update(){if(!opened)return; if(Input.GetKeyDown(KeyCode.Escape)){Cancel();return;}
  ui.status.text=ui.core.recognizer.enabled?ui.core.recognizer.Status:ui.core.Message;
  ui.meter.value=ui.core.recognizer.Volume;ui.progress.text=ui.core.Count+" / 5";
  ui.transcript.text="Last recognized: "+ui.core.recognizer.LastTranscript;
  for(int i=0;i<ui.results.Length;i++){bool ok=ui.core.Passed(EchoVoiceSetupCore.Words[i]);ui.results[i].text=ok?"PASSED":"WAITING";ui.results[i].color=ok?new Color32(128,216,165,255):new Color32(170,187,196,255);}
  ui.start.interactable=devices.Length>0&&ui.core.Complete;
 }
 void OnDestroy(){if(ui&&ui.core)ui.core.StopListening();}
}
